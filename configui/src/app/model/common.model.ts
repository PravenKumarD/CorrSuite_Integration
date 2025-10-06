import { SearchOperation } from "./constants";

export interface ApiResponse<T> {
    Data: T;
}

export interface AppConfigDto {
    Id: number;
    Order: number;
    Key: string;
    Value: string;
    Secret: boolean;
    CDate?: Date;
    MDate?: Date;
    CreatedBy?: string;
    ModifiedBy?: string;
}

export interface ConfigurationDto {
    automatorServer?: string;
    automatorPort?: string;
    automatorTimeout?: string;
    automatorApiKey?: string;

    eflowServer?: string;
    eflowPort?: string;
    eflowClientName?: string;
    eflowClientId?: string;

    corrBizDbConnStr?: string;
    corrTxnDbConnStr?: string;
    configDone?: boolean;

    multiPlantEnabled?: boolean;
    CBSAPIURL?:string;
    PrintQueueAPIURL?: string;    
}

export interface PortalError {
    Code: number;
    Message: string;
}

export interface SearchRequest {
    pageNumber?: number;
    pageSize?: number;
    searchCriterias: SearchCriteria[];
    sortCriterias: SortCriteria[];
}

export interface SearchCriteria {
    column?: string;
    op?: string;
    value1?: string;
    value2?: string;
}

export interface SortCriteria {
    column?: string;
    order?: number; // asc or desc
}

export interface PaginatedResponse<T> {
    items: T[];
    pageNumber: number;
    pageSize: number;
    totalPages: number;
    totalRecords: number;
}

export interface StatusResponse {
    status: string;
}

export enum StatusResponses {
    OK = 'OK',
    FAILED = 'FAILED',
    NO_RECORDS = 'NO_RECS'
}

export class TablePageControl {
    constructor(first: number, pageSize: number) {
        this.first = first;
        this.pageSize = pageSize;
    }
    totalRecords: number = 0;
    first: number = 0;
    pageSize: number = 10;

    updatePageNum(first: number) {
        this.first = first;
    }
    getPageNum() {
        return (this.first / this.pageSize) + 1;
    }
}

export interface MatchModeOptions {
    [key: string]: { label: string; value: SearchOperation }[];
}

export interface DefaultSearchOptions {
    [key: string]: SearchOperation
}
