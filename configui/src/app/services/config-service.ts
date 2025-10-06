import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { Observable } from "rxjs";
import { ApiResponse, AppConfigDto } from "../model/common.model";
import { API_ENDPOINTS } from "../model/constants";
import { AppVersionDto, BulkSyncCreatorDto, DbConnectionConfigDto, EventListenerConfigDto, EventListenerCreateDto, EventListenerDto, EventListenerQueryDto, EventTargetDto, ImportEventListenerDto, TopicMap } from "../model/config.model";

@Injectable({ providedIn: 'root' })
export class ConfigService {

    versions: AppVersionDto[] = [];
    constructor(private client: HttpClient) {

    }

    version(): string {
        let vers = this.versions.find(v => v.Module == 'ConfigApp');
        if (vers) {
            return vers.Version || "na";
        } else {
            vers = this.versions.find(v => v.Module == 'DataScanner');
            if (vers) {
                return vers.Version || "na";
            } else {
                vers = this.versions.find(v => v.Module == 'API');
                if (vers) {
                    return vers.Version || "na";
                }
            }
            return "na";
        }
    }

    getConfigurations(): Observable<ApiResponse<AppConfigDto[]>> {
        return this.client.get<ApiResponse<AppConfigDto[]>>(API_ENDPOINTS.GET_CORR_APP_CONFIGURATIONS());
    }

    saveConfigurations(configurations: AppConfigDto[]) {
        return this.client.post<ApiResponse<boolean>>(API_ENDPOINTS.SAVE_CORR_APP_CONFIGURATIONS(), configurations);
    }

    getEventListeners(): Observable<ApiResponse<EventListenerDto[]>> {
        return this.client.get<ApiResponse<EventListenerDto[]>>(API_ENDPOINTS.GET_CORR_EVENT_LISTENERS());
    }

    getEventListenerWithTag(tag: string): Observable<ApiResponse<EventListenerDto[]>> {
        return this.client.get<ApiResponse<EventListenerDto[]>>(API_ENDPOINTS.GET_CORR_EVENT_LISTENERS_WITH_TAG(tag));
    }

    getEventConfigurations(listenerid: number): Observable<ApiResponse<EventListenerConfigDto[]>> {
        return this.client.get<ApiResponse<EventListenerConfigDto[]>>(API_ENDPOINTS.GET_CORR_EVENT_CONFIGS(listenerid));
    }

    updateEventConfiguration(config: EventListenerConfigDto): Observable<ApiResponse<boolean>> {
        return this.client.put<ApiResponse<boolean>>(API_ENDPOINTS.UPDATE_CORR_EVENT_CONFIG(config.Id), config);
    }

    getEventTargets(listenerid: number): Observable<ApiResponse<EventTargetDto[]>> {
        return this.client.get<ApiResponse<EventTargetDto[]>>(API_ENDPOINTS.GET_CORR_EVENT_TARGETS(listenerid));
    }

    getEventTargetsByTag(tag: string): Observable<ApiResponse<EventTargetDto[]>> {
        return this.client.get<ApiResponse<EventTargetDto[]>>(API_ENDPOINTS.GET_CORR_EVENT_TARGETS_BY_TAG(tag));
    }

    updateEventListener(listener: EventListenerDto): Observable<ApiResponse<boolean>> {
        return this.client.put<ApiResponse<boolean>>(API_ENDPOINTS.UPDATE_CORR_EVENT_LISTENER(listener.Id), listener);
    }

    updateEventTarget(target: EventTargetDto): Observable<ApiResponse<boolean>> {
        return this.client.post<ApiResponse<boolean>>(API_ENDPOINTS.UPDATE_CORR_EVENT_TARGET(), target);
    }

    getAllEventTargets(): Observable<ApiResponse<EventTargetDto[]>> {
        return this.client.get<ApiResponse<EventTargetDto[]>>(API_ENDPOINTS.GET_ALL_CORR_EVENT_TARGETS());
    }

    createEventListener(listener: EventListenerCreateDto): Observable<ApiResponse<boolean>> {
        return this.client.post<ApiResponse<boolean>>(API_ENDPOINTS.CREATE_CORR_EVENT_LISTENER(), listener);
    }

    createEventTarget(target: EventTargetDto): Observable<ApiResponse<boolean>> {
        return this.client.post<ApiResponse<boolean>>(API_ENDPOINTS.CREATE_CORR_TARGET(), target);
    }

    getEventQueries(listenerid: number): Observable<ApiResponse<EventListenerQueryDto[]>> {
        return this.client.get<ApiResponse<EventListenerQueryDto[]>>(API_ENDPOINTS.GET_CORR_EVENT_QUERIES(listenerid));
    }

    createEventQuery(query: EventListenerQueryDto): Observable<ApiResponse<boolean>> {
        return this.client.post<ApiResponse<boolean>>(API_ENDPOINTS.CREATE_CORR_EVENT_QUERY(), query);
    }

    updateEventQuery(query: EventListenerQueryDto): Observable<ApiResponse<boolean>> {
        return this.client.put<ApiResponse<boolean>>(API_ENDPOINTS.UPDATE_CORR_EVENT_QUERY(), query);
    }
    
    createBulkSync(bulk: BulkSyncCreatorDto): Observable<ApiResponse<boolean>> {
        return this.client.post<ApiResponse<boolean>>(API_ENDPOINTS.CREATE_BULK_SYNC(), bulk);
    }

    addOrUpdateTopicMap(topicMap: TopicMap[]): Observable<ApiResponse<boolean>> {
        return this.client.post<ApiResponse<boolean>>(API_ENDPOINTS.ADD_EDIT_TOPICMAP(), topicMap);
    }

    deleteTopicMap(topicMapId: number): Observable<ApiResponse<boolean>> {
        return this.client.delete<ApiResponse<boolean>>(API_ENDPOINTS.DELETE_TOPICMAPS(topicMapId));
    }
    getTopicMap(): Observable<ApiResponse<TopicMap[]>> {
        return this.client.get<ApiResponse<TopicMap[]>>(API_ENDPOINTS.GET_TOPICMAPS());
    }

    checkDataScannerHealth(): Observable<{Status: string}> {
        return this.client.get<{Status: string}>(API_ENDPOINTS.DATA_SCANNER_HEALTH());
    }

    restartDataScanner(): Observable<{Status: string}> {
        return this.client.get<{Status: string}>(API_ENDPOINTS.DATA_SCANNER_RESTART(), {});
    }

    resetErrorState(listenerId: number): Observable<boolean> {
        return this.client.put<boolean>(API_ENDPOINTS.RESET_ERROR_STATE(listenerId), {});
    }

    activateDeactivateListener(listenerId: number[], activate: boolean): Observable<ApiResponse<boolean>> {
        return this.client.put<ApiResponse<boolean>>(API_ENDPOINTS.ACTIVATE_DEACTIVATE_LISTENER(activate), listenerId);
    }
    
    activateDeactivateTargets(targetIds: number[], activate: boolean): Observable<boolean> {
        return this.client.put<boolean>(API_ENDPOINTS.ACTIVATE_DEACTIVATE_TARGETS(activate), targetIds);
    }

    getVersions(): Observable<ApiResponse<AppVersionDto[]>> {
        return this.client.get<ApiResponse<AppVersionDto[]>>(API_ENDPOINTS.GET_VERSIONS());
    }

    testConnection(connStrDto: DbConnectionConfigDto): Observable<ApiResponse<boolean>> {
        return this.client.post<ApiResponse<boolean>>(API_ENDPOINTS.TEST_CONNECTION(), connStrDto);
    }

    testeFlowConnection(connStrDto: DbConnectionConfigDto): Observable<ApiResponse<boolean>> {
        return this.client.post<ApiResponse<boolean>>(API_ENDPOINTS.TEST_EFLOW_CONNECTION(), connStrDto);
    }

    getImportEventListeners(): Observable<ApiResponse<ImportEventListenerDto[]>> {
        return this.client.get<ApiResponse<ImportEventListenerDto[]>>(API_ENDPOINTS.GET_CORR_IMPORT_EVENT_LISTENERS());
    }

    activateDeactivateImportListener(listenerId: number[], activate: boolean): Observable<ApiResponse<boolean>> {
        return this.client.put<ApiResponse<boolean>>(API_ENDPOINTS.ACTIVATE_DEACTIVATE_IMPORT_LISTENER(activate), listenerId);
    }
}