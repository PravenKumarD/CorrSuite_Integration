public enum IntegrationMessageStatus
{
    New = 0,
    Processing = 1,
    ConvertedToTargetFormat = 3,
    Processed = 4,
    WaitingToDispatch = 5,
    DestinationNotAvailable = 7,
    DestinationNotSupported = 9,
    SuccessfullyProcessed = 10,
    FailedToProcess = 11,
    FailedToDispatch = 13,
    PermanentlyFailed = 15
}

public enum IntegrationMessageAcknowledgeStatus
{
    New = 0,
    Sent = 1,
    Accepted = 2,
    Failed = 3
}

public enum ImportIntegrationMessageStatus
{
    New = 0,
    Processing = 1,
    Processed = 4,
    StagedAwaitingProcessing = 5,
    FailedToProcess = 11,
    PermanentlyFailed = 15
}