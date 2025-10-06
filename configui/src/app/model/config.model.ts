export interface Configuration {
    id?: number;
    key: string;
    value: string;
    secret?: boolean;
}
export interface Translation {
    id?: number;
    lang: string;
    langStr: string;
    txJson?: string;
    newRec?: boolean;
}

export interface KeyVal {
    key: string;
    value: string;
    dirty?: boolean;
}

export interface EventListenerStatusDto {
    Id?: number;
    EventListenerId?: number;
    LastScanTime?: number;
    LastScanDelta?: number;
    Count?: number;
    Pointer?: number;
    Status?: number;
    Error?: string;
    Retry?: number;
    CDate?: Date;
    lastreadindex?: number;
}

export interface EventListenerDto {
    Id: number;
    EventName: string;
    EntityName: string;
    Destination: string;
    Description: string;
    Frequency: string;
    LastScanTime: number;
    BatchSize: number;
    Status: number;
    IsActive: boolean;
    GroupName: string;
    Sequence: number;
    RunStatus: number;
    NapTime: number;
    BulkSync: boolean;
    Tag: string;
    Color: string;
    cdate?: Date;
    mdate?: Date;
    Selected?: boolean;
    EventScanStatus?: EventListenerStatusDto[];
}

export interface EventListenerConfigDto {
    Id: number;
    EventScanConfigId: number;
    EventType: string;
    Data: string;
    ApiUrl?: string;
    ApiKey?: string;
    ApiSecret?: string;
    OtherAttributes?: string;
    cdate?: Date;
    mdate?: Date;
}

export interface EventTargetDto {
    Id: number;
    EventListenerId: number;
    Destination: string;
    Type: string;
    Format: string;
    Attributes: string;
    EventClass: string;
    IsActive?: boolean;
    CDate: Date;
    MDate: Date;
    Selected?: boolean;
}

export interface EventListenerCreateDto {
    Listener: EventListenerDto;
    EventConfig: EventListenerConfigDto;
    Targets: EventTargetDto[];
}

export interface EventListenerQueryDto {
    Id: number;
    EventListenerId: number;
    Name: string;
    Query: string;
    Description: string;
    CDate?: Date;
    MDate?: Date;
}

export interface BulkSyncCreatorDto
{
    EventListeners: EventListenerDto[];
    EventTargets: EventTargetDto[];
    Tag: string;
    Color: string;
}

export const EventListenerCategory = 
[
    {
        Name: "Real Time Sync",
        Value: "realtimesync"
    },
    {
        Name: "Bulk Sync",
        Value: "bulksync"
    }
];

export interface TopicMap {
    Id?: number;
    TopicName?: string;
    PlantId?: string;
    CDate?: Date;
    MDate?: Date;
}

export interface AppVersionDto {
    Id?: number,
    Module?: string;
    Version?: string;
    Major?: number;
    Minor?: number;
    Patch?: number;
    Active?: boolean;
}

export interface LogFileMetadata {
    FileName?: string;
    Size?: number;
    LastModified?: Date;
    TimeDiffDelta?: number;
    Selected?: boolean;
}

export interface DbConnectionConfigDto {
    ConnectionString?: string;
    eFlowUrl?: string;
}


export interface ImportEventListenerDto {
  Id: number;
  Name: string;
  Description: string;
  TopicName: string;
  ErrorMsg?: string;
  LastScanTime?: number;
  LastScanStatus?: number;
  LastScanDelta?: number;
  IsAcknowledgement: boolean;
  IsActive: boolean;
  Tag: string;
  Color: string;
  CDate: Date;
  Selected?: boolean;
}