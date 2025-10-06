using corr.integration.common;
using corr.integration.daolayer;
using corr.integration.domain;
using corr.integration.infrastructure.ctidbrepo;
using corr.integration.intg.entity;

namespace corr.integration.core.handler;


public interface IPlantExportDataHandler: IExportDataHandler<PlantDto> {}

public class PlantExportDataHandler : IPlantExportDataHandler
{
    private readonly IPlantDao _plantDao;
    private readonly IPlantRepo _plantRepo;

    public PlantExportDataHandler(IPlantDao plantDao, IPlantRepo plantRepo) {
        _plantDao = plantDao;
        _plantRepo = plantRepo;
    }
    public async Task<List<ExportData<PlantDto>>> GetDataForExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, ExportTransactionDto exportTransaction) {
        string _query = eventListener.EventListenerConfig.Data + $" OFFSET 0 ROWS FETCH NEXT {eventListener.BatchSize} ROWS ONLY";
        List<ExportData<PlantDto>> plants = await _plantDao.GetAllPlants(_query);
        return plants;        
    }

    public async Task<bool> ProcessPostExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, List<ExportData<PlantDto>> data) {
        var PlantsDto = data.Select(x => {return x.Data;}).ToList();
        List<PlantDto> _PlantsDto = await _plantRepo.UpdatePlantAsync(PlantsDto);     
        return true;        
    }

    public async Task<List<ExportData<PlantDto>>> GetBulkDataForExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, ExportTransactionDto exportTransaction)
    {
        string _query = eventListener.EventListenerConfig.Data + $" OFFSET {eventListenerStatus.Pointer} ROWS FETCH NEXT {eventListener.BatchSize} ROWS ONLY";
        List<ExportData<PlantDto>> plants = await _plantDao.GetAllPlants(_query);
        return plants;                 
    } 

    public async Task<bool> ProcessBulkPostExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, List<ExportData<PlantDto>> data)
    {
        return true;
    }

}