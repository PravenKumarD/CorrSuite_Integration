import { Injectable } from "@angular/core";
import { EventListenerDto, EventTargetDto, ImportEventListenerDto } from "../model/config.model";

@Injectable({
    providedIn: 'root'
})
export class StyleService {
    getCategoryClassName(listener: EventListenerDto) {
        return this.getCategoryClassStyle(listener.BulkSync);
    }

    getBooleanClassName(listener: ImportEventListenerDto) {
        return this.getCategoryClassStyle(listener.IsAcknowledgement);
    }

    getCategoryClassStyle(val: boolean) {
        switch (val) {
            case false:
                return 'cls-realtime-badge';
            case true:
                return 'cls-bulksync-badge';
            default:
                return 'cls-unknown-badge';
        }
    }

    getCategoryClassNameFilter(bulkSync: boolean) {
        switch (bulkSync) {
            case false:
                return 'cls-realtime-badge';
            case true:
                return 'cls-bulksync-badge';
            default:
                return 'cls-unknown-badge1';
        }
    }

    getLastListenerStatusClass(listener: EventListenerDto) {
        let status = -1;
        if (listener != null && listener.EventScanStatus != null && listener.EventScanStatus.length > 0) {
            status = listener.EventScanStatus[0].Status || status;
        }
        return this.getStatusClassInternal(status);
    }

    getLastImportListenerStatusClass(listener: ImportEventListenerDto) {
        let status = -1;
        if (listener != null && listener.LastScanStatus != null) {
            status = listener.LastScanStatus || status;
        }
        return this.getStatusClassInternal(status);
    }

    getListenerStatusClass(listener: EventListenerDto) {
        let status = listener.Status;
        return this.getStatusClassInternal(status);
    }

    getImportListenerStatusClass(listener: ImportEventListenerDto) {
        let status = listener.LastScanStatus ?? -1;
        return this.getStatusClassInternal(status);
    }

    getStatusClassInternal(status: number) {
        switch (status) {
            case 0:
                return 'cls-notstarted-badge';
            case 1:
                return 'cls-running-badge';
            case 2:
                return 'cls-success-badge';
            case 4:
            case 10:
                return 'cls-bulkcompleted-badge';
            case 5:
            case 6:
                return 'cls-currently-running-badge';
            case 7:
                return 'cls-waiting-badge';
            case 9:
                return 'cls-failed-badge';
            case 11:
                return 'cls-critical-badge';
            case 20:
                return 'cls-archieved-badge';
            default:
                return 'cls-unknown-badge';
        }
    }

    getListenerActiveClass(listener: EventListenerDto) {
        switch (listener.IsActive) {
            case false:
                return 'cls-inactive-badge';
            case true:
                return 'cls-active-badge';
            default:
                return 'cls-inactive-badge';
        }
    }

    getListenerActiveClassFilter(isActive: boolean) {
        switch (isActive) {
            case false:
                return 'cls-inactive-badge';
            case true:
                return 'cls-active-badge';
            default:
                return 'cls-all-badge';
        }
    }

    getLastListenerStatus(listener: EventListenerDto) {
        let status = -1;
        if (listener != null && listener.EventScanStatus != null && listener.EventScanStatus.length > 0) {
            status = listener.EventScanStatus[0].Status || status;
        }
        return this.getListenerStatusInternal(status);
    }

    getLastImportListenerStatus(listener: ImportEventListenerDto) {
        let status = -1;
        if (listener != null && listener.LastScanStatus != null) {
            status = listener.LastScanStatus || status;
        }
        return this.getListenerStatusInternal(status);
    }

    getListenerStatus(listener: EventListenerDto) {
        let status = listener.Status;
        return this.getListenerStatusInternal(status);
    }

    getListenerStatusInternal(status: number) {
        switch (status) {
            case 0:
                return "Not Started";
            case 1:
                return "Running";
            case 2:
                return "Success";
            case 4:
            case 10:
                return "Bulk Success";
            case 5:
            case 6:
                return "Running";
            case 7:
                return 'Waiting';
            case 9:
                return "Failed";
            case 11:
                return "Critical";
            case 20:
                return "Archived";
            default:
                return "Unknown";
        }
    }

    isListenerError(listener: EventListenerDto) {
        let error = false;
        if (listener != null && listener.EventScanStatus != null && listener.EventScanStatus.length > 0) {
            error = listener.EventScanStatus[0].Error != null && listener.EventScanStatus[0].Error.length > 0;
        }
        return error;
    }

    isImportListenerError(listener: ImportEventListenerDto) {
        let error = false;
        if (listener != null && listener.ErrorMsg != null) {
            error = listener.ErrorMsg != null && listener.ErrorMsg.length > 0;
        }
        return error;
    }

    isDetailsExists(listener: EventListenerDto) {
        let details = false;
        if (listener != null && listener.EventScanStatus != null && listener.EventScanStatus.length > 0) {
            if (listener.EventScanStatus[0].Error != null && listener.EventScanStatus[0].Error.length > 0) {
                details = false;
            } else {
                details = true;
            }
        }
        return details;
    }
    
    getErrorMessage(listener: EventListenerDto | undefined) {
        let error = {
            code: "",
            message: ""
        };
        if (listener != null && listener.EventScanStatus != null && listener.EventScanStatus.length > 0) {
            try {
                const _err = JSON.parse(listener.EventScanStatus[0].Error || "{}");
                if (_err != null && _err.ErrorMessage != null) {
                    error.code = _err.Code || "0";
                    error.message = _err.ErrorMessage || "";
                }
            } catch (err) {
                error.message = listener.EventScanStatus[0].Error || "";
                error.code = "1";
            }
        }
        return error;
    }

    getImportErrorMessage(listener: ImportEventListenerDto | undefined) {
        let error = {
            code: "",
            message: ""
        };
        if (listener != null && listener.LastScanStatus != null ) {
            try {
                const _err = JSON.parse(listener.ErrorMsg || "{}");
                if (_err != null && _err.ErrorMessage != null) {
                    error.code = _err.Code || "0";
                    error.message = _err.ErrorMessage || "";
                }
            } catch (err) {
                error.message = listener.ErrorMsg || "";
                error.code = "1";
            }
        }
        return error;
    }

    isArchieved(listener: EventListenerDto) {
        console.log("isArchieved ***** ", listener.Status);
        return listener != null && listener.Status == 20;
    }

    getTargetStatusClass(target: EventTargetDto) {
        switch(target.IsActive) {
            case true:
                return 'cls-active-badge';
            case false:
                return 'cls-inactive-badge';
            default:
                return 'cls-unknown-badge';
        }
    }
}
