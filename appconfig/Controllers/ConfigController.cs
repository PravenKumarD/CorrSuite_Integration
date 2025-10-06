using corr.integration.common.exception;
using corr.integration.intg.entity;
using corr.integration.intg.handler;
using domain.DomainObjects.IntgEntity;
using Microsoft.AspNetCore.Mvc;

namespace corr.integration.config.controller;

[ApiController]
[Route("api/corr/config")]
public class ConfigController : BaseController
{
    private readonly IConfigHandler _confighandler;
    private readonly ITopicMapHandler _topicMapHandler;
    private readonly IEventListenerHandler _eventListenerHandler;
    private readonly ILogger<ConfigController> _logger;
    private readonly ILogHandler _logHandler;
    private readonly IImportEventListenerHandler _importEventListenerHandler;
    public ConfigController(IConfigHandler confighandler,
        ITopicMapHandler topicMapHandler,
        IEventListenerHandler eventListenerHandler,
        ILogHandler logHandler,
        IImportEventListenerHandler importEventListenerHandler,
        ILogger<ConfigController> logger) : base(logger)
    {
        _confighandler = confighandler;
        _topicMapHandler = topicMapHandler;
        _eventListenerHandler = eventListenerHandler;
        _logHandler = logHandler;
        _logger = logger;
        _importEventListenerHandler = importEventListenerHandler;
    }

    [HttpGet("health")]
    public IActionResult HealthCheck()
    {
        return Ok("Service is running");
    }

    [HttpGet("")]
    public async Task<IActionResult> GetConfigurations()
    {
        try
        {
            var resp = await _confighandler.GetConfigItems();
            return Ok(resp);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get configurations");
            return BadRequest(HandleException(ex, ErrorCode.FAILED_TO_GET_CONFIGURATIONS));
        }
    }

    [HttpPost("testconnection")]
    public async Task<IActionResult> TestConnection([FromBody] DbConnectionConfigDto connStrDto)
    {
        try
        {
            var resp = await _confighandler.TestConnection(connStrDto);
            return Ok(resp);
        }
        catch (CorrIntgException ex)
        {
            _logger.LogError(ex, "Failed to test connection");
            return BadRequest(HandleException(ex));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to test connection");
            return BadRequest(HandleException(ex, ErrorCode.FAILED_TO_TEST_CONNECTION));
        }
    }

    [HttpPost("testeflow")]
    public IActionResult TestEflowConnection([FromBody] DbConnectionConfigDto eflowConnDto)
    {
        try
        {
            var resp = _confighandler.TestEFlowConnection(eflowConnDto);
            return Ok(resp);
        }
        catch (CorrIntgException ex)
        {
            _logger.LogError(ex, "Failed to test eflow connection");
            return BadRequest(HandleException(ex));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to test eflow connection");
            return BadRequest(HandleException(ex, ErrorCode.FAILED_TO_TEST_EFLOW_CONNECTION));
        }
    }

    [HttpPost("save")]
    public async Task<IActionResult> SaveConfigurations([FromBody] List<AppConfigDto> configItems)
    {
        try
        {
            var resp = await _confighandler.SaveConfigurations(configItems);
            return Ok(resp);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to configure the application");
            return BadRequest(HandleException(ex, ErrorCode.FAILED_TO_CONFIGURE_INSTANCE));
        }
    }

    [HttpGet("eventlistener")]
    public async Task<IActionResult> GetEventListeners([FromQuery] string? tag)
    {
        try
        {
            var response = await _eventListenerHandler.GetAllEventListenerAsync(tag ?? string.Empty);
            return Ok(response);
        }
        catch (CorrIntgException ex)
        {
            _logger.LogError(ex, "Failed to get event listeners");
            return BadRequest(HandleException(ex));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get event listeners");
            return BadRequest(HandleException(ex, ErrorCode.FAILED_TO_GET_EVENT_LISTENERS));
        }
    }

    [HttpGet("eventlistener/{listenerId}")]
    public async Task<IActionResult> GetEventListenerConfigFor(int listenerId)
    {
        try
        {
            var response = await _eventListenerHandler.GetEventListenerConfigsAsync(listenerId);
            return Ok(response);
        }
        catch (CorrIntgException ex)
        {
            _logger.LogError(ex, "Failed to get event listener config");
            return BadRequest(HandleException(ex));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get event listener config");
            return BadRequest(HandleException(ex, ErrorCode.FAILED_TO_GET_EVENT_LISTENER_CONFIG));
        }
    }

    [HttpGet("eventlistener/bytag/{listenerTag}/targets")]
    public async Task<IActionResult> GetEventTargetsFor(string listenerTag)
    {
        try
        {
            var response = await _eventListenerHandler.GetEventTargetsAsync(listenerTag);
            return Ok(response);
        }
        catch (CorrIntgException ex)
        {
            _logger.LogError(ex, "Failed to get event targets");
            return BadRequest(HandleException(ex));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get event targets");
            return BadRequest(HandleException(ex, ErrorCode.FAILED_TO_GET_EVENT_TARGETS));
        }
    }

    [HttpGet("eventlistener/{listenerId}/targets")]
    public async Task<IActionResult> GetEventTargetsFor(int listenerId)
    {
        try
        {
            var response = await _eventListenerHandler.GetEventTargetsAsync(listenerId);
            return Ok(response);
        }
        catch (CorrIntgException ex)
        {
            _logger.LogError(ex, "Failed to get event targets");
            return BadRequest(HandleException(ex));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get event targets");
            return BadRequest(HandleException(ex, ErrorCode.FAILED_TO_GET_EVENT_TARGETS));
        }
    }

    [HttpPut("eventlistener")]
    public async Task<IActionResult> UpdateEventListener([FromBody] EventListenerDto dto)
    {
        try
        {
            var response = await _eventListenerHandler.UpdateEventListenerAsync(dto);
            return Ok(response);
        }
        catch (CorrIntgException ex)
        {
            _logger.LogError(ex, "Failed to update event listener");
            return BadRequest(HandleException(ex));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update event listener");
            return BadRequest(HandleException(ex, ErrorCode.FAILED_TO_UPDATE_EVENT_LISTENER));
        }
    }

    [HttpPut("eventlistener/config/{listenerid}")]
    public async Task<IActionResult> UpdateEventListenerConfig([FromBody] EventListenerConfigDto listenerConfig)
    {
        try
        {
            var response = await _eventListenerHandler.UpdateListenerConfigAsync(listenerConfig);
            return Ok(response);
        }
        catch (CorrIntgException ex)
        {
            _logger.LogError(ex, "Failed to update event listener config");
            return BadRequest(HandleException(ex));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update event listener config");
            return BadRequest(HandleException(ex, ErrorCode.FAILED_TO_UPDATE_EVENT_LISTENER_CONFIG));
        }
    }
    [HttpPost("eventlistener/target")]
    public async Task<IActionResult> AddOrUpdateEventTarget([FromBody] EventTargetDto target)
    {
        try
        {
            var response = await _eventListenerHandler.AddOrUpdateEventTargetAsync(target);
            return Ok(response);
        }
        catch (CorrIntgException ex)
        {
            _logger.LogError(ex, "Failed to add or update event target");
            return BadRequest(HandleException(ex));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to add or update event target");
            return BadRequest(HandleException(ex, ErrorCode.FAILED_TO_ADD_OR_UPDATE_EVENT_TARGET));
        }
    }

    [HttpGet("eventlistener/targets")]
    public async Task<IActionResult> GetEventTargets()
    {
        try
        {
            var response = await _eventListenerHandler.GetEventTargetsAsync();
            return Ok(response);
        }
        catch (CorrIntgException ex)
        {
            _logger.LogError(ex, "Failed to get event targets");
            return BadRequest(HandleException(ex));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get event targets");
            return BadRequest(HandleException(ex, ErrorCode.FAILED_TO_GET_ALL_EVENT_TARGETS));
        }
    }

    [HttpPost("eventlistener")]
    public async Task<IActionResult> CreateEventListener([FromBody] EventListenerCreateDto dto)
    {
        try
        {
            var response = await _eventListenerHandler.CreateEventListenerAsync(dto);
            return Ok(response);
        }
        catch (CorrIntgException ex)
        {
            _logger.LogError(ex, "Failed to create event listener");
            return BadRequest(HandleException(ex));
        }
    }

    [HttpGet("eventlistener/{listenerid}/queries")]
    public async Task<IActionResult> GetEventQueries(int listenerid)
    {
        try
        {
            var response = await _eventListenerHandler.GetEventQueriesAsync(listenerid);
            return Ok(response);
        }
        catch (CorrIntgException ex)
        {
            _logger.LogError(ex, "Failed to get event queries");
            return BadRequest(HandleException(ex));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get event queries");
            return BadRequest(HandleException(ex, ErrorCode.FAILED_TO_GET_EVENT_QUERIES));
        }
    }

    [HttpPost("eventlistener/query")]
    public async Task<IActionResult> CreateEventListenerQuery([FromBody] EventListenerQueryDto dto)
    {
        try
        {
            var response = await _eventListenerHandler.CreateEventListenerQueryAsync(dto);
            return Ok(response);
        }
        catch (CorrIntgException ex)
        {
            _logger.LogError(ex, "Failed to create event listener query");
            return BadRequest(HandleException(ex));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create event listener query");
            return BadRequest(HandleException(ex, ErrorCode.FAILED_TO_CREATE_EVENT_LISTENER_QUERY));
        }
    }

    [HttpPut("eventlistener/query")]
    public async Task<IActionResult> UpdateEventListenerQuery([FromBody] EventListenerQueryDto dto)
    {
        try
        {
            var response = await _eventListenerHandler.UpdateEventListenerQueryAsync(dto);
            return Ok(response);
        }
        catch (CorrIntgException ex)
        {
            _logger.LogError(ex, "Failed to update event listener query");
            return BadRequest(HandleException(ex));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update event listener query");
            return BadRequest(HandleException(ex, ErrorCode.FAILED_TO_UPDATE_EVENT_LISTENER_QUERY));
        }
    }

    [HttpPost("eventlistener/bulk")]
    public async Task<IActionResult> CreateBulkSync([FromBody] BulkSyncCreatorDto dto)
    {
        try
        {
            var response = await _eventListenerHandler.CreateBulkSyncAsync(dto);
            return Ok(response);
        }
        catch (CorrIntgException ex)
        {
            _logger.LogError(ex, "Failed to create bulk sync");
            return BadRequest(HandleException(ex));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create bulk sync");
            return BadRequest(HandleException(ex, ErrorCode.FAILED_TO_CREATE_BULK_SYNC));
        }
    }

    [HttpPost("eventlistener/{{tag}}/activate")]
    public async Task<IActionResult> ActivateEventListener(string tag)
    {
        try
        {
            var response = await _eventListenerHandler.ActivateEventListener(tag);
            return Ok(response);
        }
        catch (CorrIntgException ex)
        {
            _logger.LogError(ex, "Failed to activate event listener");
            return BadRequest(HandleException(ex));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to activate event listener");
            return BadRequest(HandleException(ex, ErrorCode.FAILED_TO_ACTIVATE_EVENT_LISTENER));
        }
    }

    [HttpGet("topicmaps")]
    public async Task<IActionResult> GetTopicMaps()
    {
        try
        {
            var response = await _topicMapHandler.GetTopicMapAsync();
            return Ok(response);
        }
        catch (CorrIntgException ex)
        {
            _logger.LogError(ex, "Failed to get topic maps");
            return BadRequest(HandleException(ex));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get topic maps");
            return BadRequest(HandleException(ex, ErrorCode.FAILED_TO_GET_TOPIC_MAPS));
        }
    }

    [HttpPost("topicmaps")]
    public async Task<IActionResult> CreateOrUpdateTopicMaps([FromBody] List<TopicMapDto> topicMaps)
    {
        try
        {
            var response = await _topicMapHandler.CreateOrUpdateTopicMaps(topicMaps);
            return Ok(response);
        }
        catch (CorrIntgException ex)
        {
            _logger.LogError(ex, "Failed to create or update topic maps");
            return BadRequest(HandleException(ex));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create or update topic maps");
            return BadRequest(HandleException(ex, ErrorCode.FAILED_TO_CREATE_OR_UPDATE_TOPIC_MAPS));
        }
    }

    [HttpDelete("topicmaps/{topicmapid}")]
    public async Task<IActionResult> DeleteTopicMaps(int topicmapid)
    {
        try
        {
            var response = await _topicMapHandler.DeleteTopicMaps(topicmapid);
            return Ok(response);
        }
        catch (CorrIntgException ex)
        {
            _logger.LogError(ex, "Failed to delete topic maps");
            return BadRequest(HandleException(ex));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete topic maps");
            return BadRequest(HandleException(ex, ErrorCode.FAILED_TO_DELETE_TOPIC_MAPS));
        }
    }

    [HttpPut("eventlistener/reset/{listenerid}")]
    public async Task<IActionResult> ResetEventListener(int listenerId)
    {
        try
        {
            var response = await _eventListenerHandler.ResetEventListener(listenerId);
            return Ok(response);
        }
        catch (CorrIntgException ex)
        {
            _logger.LogError(ex, "Failed to reset event listener");
            return BadRequest(HandleException(ex));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to reset event listener");
            return BadRequest(HandleException(ex, ErrorCode.FAILED_TO_RESET_EVENT_LISTENER));
        }
    }
    [HttpPut("eventlistener/activate/{status}")]
    public async Task<IActionResult> ActivateEventListener([FromBody] int[] listenerIds, bool status)
    {
        try
        {
            var response = await _eventListenerHandler.ActivateEventListener(listenerIds, status);
            return Ok(response);
        }
        catch (CorrIntgException ex)
        {
            _logger.LogError(ex, "Failed to activate event listener");
            return BadRequest(HandleException(ex));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to activate event listener");
            return BadRequest(HandleException(ex, ErrorCode.FAILED_TO_ACTIVATE_EVENT_LISTENER));
        }
    }

    [HttpGet("eventlistener/alltargets")]
    public async Task<IActionResult> GetAllTargets()
    {
        try
        {
            var response = await _eventListenerHandler.GetAllTargets();
            return Ok(response);
        }
        catch (CorrIntgException ex)
        {
            _logger.LogError(ex, "Failed to get all event targets");
            return BadRequest(HandleException(ex));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get all event targets");
            return BadRequest(HandleException(ex, ErrorCode.FAILED_TO_GET_ALL_TARGETS));
        }
    }
    [HttpPut("eventlistener/target/changestatus/{status}")]
    public async Task<IActionResult> EnableDisableDestination([FromBody] int[] destIds, string status)
    {
        try
        {
            bool isActive = status.ToLower() == "true";
            var response = await _eventListenerHandler.EnableDisableDestinations(destIds, isActive);
            return Ok(response);
        }
        catch (CorrIntgException ex)
        {
            _logger.LogError(ex, "Failed to enable/disable destination");
            return BadRequest(HandleException(ex));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to enable/disable destination");
            return BadRequest(HandleException(ex, ErrorCode.FAILED_TO_ENABLE_DISABLE_DESTINATION));
        }
    }

    [HttpGet("appversions")]
    public async Task<IActionResult> GetAppVersions()
    {
        try
        {
            var response = _confighandler.GetAppVersions();
            return Ok(response);
        }
        catch (CorrIntgException ex)
        {
            _logger.LogError(ex, "Failed to get app versions");
            return BadRequest(HandleException(ex));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get app versions");
            return BadRequest(HandleException(ex, ErrorCode.FAILED_TO_GET_APP_VERSIONS));
        }
    }

    [HttpGet("listlogfiles")]
    public async Task<IActionResult> ListLogFiles()
    {
        try
        {
            var response = await _logHandler.ListLogFiles();
            return Ok(response);
        }
        catch (CorrIntgException ex)
        {
            _logger.LogError(ex, "Failed to list log files");
            return BadRequest(HandleException(ex));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to list log files");
            return BadRequest(HandleException(ex, ErrorCode.FAILED_TO_LIST_LOG_FILES));
        }
    }
    [HttpPost("logdownload/{lines}")]
    public IActionResult GetLogFileContent([FromForm] List<string> logs, long lines)
    {
        if (logs == null || logs.Count == 0)
        {
            return BadRequest("No log files specified.");
        }
        try
        {
            var resp = _logHandler.GetLogFileContent(logs[0], lines);
            return Ok(resp);
        }
        catch (CorrIntgException ex)
        {
            _logger.LogError(ex, "Failed to get log file content");
            return BadRequest(HandleException(ex));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get log file content");
            return BadRequest(HandleException(ex, ErrorCode.FAILED_TO_GET_LOG_FILE_CONTENT));
        }
    }

    [HttpPost("logdownload/multiple")]
    public IActionResult DownloadMultipleLogs([FromForm] List<string> logs)
    {
        if (logs == null || logs.Count == 0)
        {
            return BadRequest("No log files specified.");
        }

        try
        {
            var tempZipFilePath = Path.Combine(Path.GetTempPath(), $"logs_{Guid.NewGuid()}.zip");

            using (var zipStream = System.IO.File.Create(tempZipFilePath))
            using (var zip = new System.IO.Compression.ZipArchive(zipStream, System.IO.Compression.ZipArchiveMode.Create))
            {
                var zipFilePath = _logHandler.CreateLogZipForMultipleLogs(logs);
                if (string.IsNullOrEmpty(zipFilePath))
                {
                    return NotFound("Log file not found.");
                }

                var fileBytes = System.IO.File.ReadAllBytes(zipFilePath);
                var file = File(fileBytes, "application/zip", Path.GetFileName(zipFilePath));
                //delete the zip file after download
                System.IO.File.Delete(zipFilePath);
                _logger.LogInformation("multiple Log files downloaded successfully");
                return file;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while creating or sending the zip file for multiple logs.");
            return StatusCode(500, "An error occurred while processing the request.");
        }
    }

    [HttpGet("importeventlistener")]
    public async Task<IActionResult> GetImportEventListeners()
    {
        try
        {
            var response = await _importEventListenerHandler.GetAllImportEventListenersAsync();
            return Ok(response);
        }
        catch (CorrIntgException ex)
        {
            _logger.LogError(ex, "Failed to get import event listeners");
            return BadRequest(HandleException(ex));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get import event listeners");
            return BadRequest(HandleException(ex, ErrorCode.FAILED_TO_GET_IMPORT_EVENT_LISTENERS));
        }
    }

    [HttpPost("importeventlistener/{{tag}}/activate")]
    public async Task<IActionResult> ActivateImportEventListener(string tag)
    {
        try
        {
            var response = await _importEventListenerHandler.ActivateImportEventListener(tag);
            return Ok(response);
        }
        catch (CorrIntgException ex)
        {
            _logger.LogError(ex, "Failed to activate event listener");
            return BadRequest(HandleException(ex));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to activate event listener");
            return BadRequest(HandleException(ex, ErrorCode.FAILED_TO_ACTIVATE_EVENT_LISTENER));
        }
    }

    [HttpPut("importeventlistener/activate/{status}")]
    public async Task<IActionResult> ActivateImportEventListener([FromBody] int[] listenerIds, bool status)
    {
        try
        {
            var response = await _importEventListenerHandler.ActivateImportEventListener(listenerIds, status);
            return Ok(response);
        }
        catch (CorrIntgException ex)
        {
            _logger.LogError(ex, "Failed to activate import event listener");
            return BadRequest(HandleException(ex));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to activate import event listener");
            return BadRequest(HandleException(ex, ErrorCode.FAILED_TO_ACTIVATE_IMPORT_EVENT_LISTENER));
        }
    }
}
