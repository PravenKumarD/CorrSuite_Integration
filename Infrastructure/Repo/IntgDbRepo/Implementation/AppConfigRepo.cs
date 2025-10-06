using System.Data.SqlClient;
using AutoMapper;
using corr.integration.context;
using corr.integration.infra.model;
using domain.DomainObjects.IntgEntity;
using Microsoft.EntityFrameworkCore;

namespace corr.integration.core.intgrepo;

public class AppConfigRepo : IAppConfigRepo
{
    private IntgDbContext _context;
    IMapper _mapper;
    public AppConfigRepo(IntgDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }
    public async Task<List<AppConfigDto>> GetAppConfig()
    {
        try
        {
            List<DbAppConfig> configs = await _context.AppConfig.ToListAsync();
            return _mapper.Map<List<AppConfigDto>>(configs);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error fetching app config: {ex.Message}");
            throw;
        }
    }

    public async Task<List<AppConfigDto>> SaveAppConfig(List<AppConfigDto> appConfig)
    {
        for (int i = 0; i < appConfig.Count; i++)
        {
            AppConfigDto config = appConfig[i];
            DbAppConfig? _existing = await _context.AppConfig.Where(a => a.Key == config.Key).FirstOrDefaultAsync();
            if (_existing != null)
            {
                _existing.Value = config.Value;
            }
            else
            {
                DbAppConfig _newConfig = _mapper.Map<DbAppConfig>(config);
                _newConfig.CDate = DateTime.UtcNow;
                _context.AppConfig.Add(_newConfig);
            }
        }
        DbAppConfig? _confidDone = await _context.AppConfig.Where(a => a.Key == SetupConstants.CONFIG_DONE).FirstOrDefaultAsync();
        if (_confidDone == null)
        {
            DbAppConfig configDone = new DbAppConfig
            {
                Key = SetupConstants.CONFIG_DONE,
                Value = "true",
                CDate = DateTime.UtcNow
            };
            _context.AppConfig.Add(configDone);
        }
        else
        {
            _confidDone.Value = "true";
        }

        await _context.SaveChangesAsync();
        return appConfig;
    }

    public async Task<bool> TestConnection(DbConnectionConfigDto connStrDto)
    {
        // Open COnnection to DB and run a simple query
        try
        {
            using (SqlConnection connection = new SqlConnection(connStrDto.ConnectionString))
            {
                await connection.OpenAsync();
                using SqlCommand cmd = new SqlCommand("SELECT 1", connection);
                await cmd.ExecuteNonQueryAsync();
                return true; // Connection successful
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error testing connection: {ex.Message}");
            return false; // Connection failed
        }
    }
}