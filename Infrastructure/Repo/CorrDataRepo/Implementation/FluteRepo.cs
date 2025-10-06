using AutoMapper;
using corr.ctidb.dbcontext;
using corr.integration.common;
using corr.integration.ctidb.model;
using corr.integration.domain;
using Microsoft.EntityFrameworkCore;

namespace corr.integration.infrastructure.ctidbrepo;

public class FluteRepo: IFluteRepo {
    private readonly CorrDataDbContext _ctiDbContext;
    private readonly IMapper _mapper;
    public FluteRepo(CorrDataDbContext ctiDbContext, IMapper mapper) {
        _ctiDbContext = ctiDbContext;
        _mapper = mapper;
    }

    public async Task<List<FluteDto>> CreateOrUpdateFluteAsync(FluteDto[] fluteDto) {
        var _flutes = new List<FluteDto>();
        int indexValue = 0;
        foreach (var flute in fluteDto) {
            Flute? _flute = await _ctiDbContext.Flutes.FirstOrDefaultAsync(x => x.UniqueID == flute.UniqueID);
            if (_flute != null) {
                _flute.ID = flute.ID;
                _flute.Caliper = flute.Caliper;
                _flute.TakeupFactor = flute.TakeupFactor;
                _flute.Areafactor = flute.Areafactor;
                _flute.Description = flute.Description;
                _flute.SortIndex = flute.SortIndex;
                _flute.IsDeleted = (flute.IsDeleted == true) ? 1 : 0;
                _flute.IsArchieved = (flute.IsArchived == true) ? 1 : 0;
                _flute.SecondaryPaperUploadCode = flute.SecondaryPaperUploadCode;
                _flute.StarchWeight = flute.StarchWeight;
                _flute.AverageWidth = flute.AverageWidth;
                _flute.CostingSpeed = flute.CostingSpeed;
            } else {
                _flute = _mapper.Map<Flute>(flute);
                await _ctiDbContext.Flutes.AddAsync(_flute);
            }
            _flutes.Add(_mapper.Map<FluteDto>(_flute));
            // Insert a record in Config Settings if not exists
            bool exists = await _ctiDbContext.ConfigSettings
                .AnyAsync(x => x.Setting == _flute.ID && x.Item == Constants.CTI_CONFIG_SETTING_ITEM_NAME);
            if (!exists) {
                if (indexValue == 0) {
                    int? lastIndex = await _ctiDbContext.Set<ConfigSetting>()
                        .Where(cs => cs.Item == Constants.CTI_CONFIG_SETTING_ITEM_NAME)
                        .MaxAsync(cs => (int?)cs.ItemIndex);
                    indexValue = lastIndex.HasValue ? lastIndex.Value + 1 : 1;
                } else {
                    indexValue++;
                }
                
                
                ConfigSetting _configSetting = new ConfigSetting {
                    Item = Constants.CTI_CONFIG_SETTING_ITEM_NAME,
                    ApplicationID = 0,
                    NodeLink = 0,
                    UserID = "",
                    ItemIndex = indexValue,
                    Setting = _flute.ID
                };
                await _ctiDbContext.ConfigSettings.AddAsync(_configSetting);
            }
        }
        await _ctiDbContext.SaveChangesAsync();
        return _flutes;
    }
}