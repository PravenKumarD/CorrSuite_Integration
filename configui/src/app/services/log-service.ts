import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { Observable } from "rxjs";
import { ApiResponse } from "../model/common.model";
import { LogFileMetadata } from "../model/config.model";
import { API_ENDPOINTS } from "../model/constants";

@Injectable({ providedIn: 'root' })
export class LogService {
    constructor(private client: HttpClient) {
    }

    getLogFiles(): Observable<ApiResponse<LogFileMetadata[]>> {
        return this.client.get<ApiResponse<LogFileMetadata[]>>(API_ENDPOINTS.GET_LOG_FILES());
    }

    downLoadLogFiles(files: string[]): Observable<Blob> {
        const formData = new FormData();
        files.forEach(log => {
            formData.append('logs', log);
        });
        return this.client.post(API_ENDPOINTS.DOWNLOAD_LOG_FILE(), formData, { responseType: 'blob' });
    }

    getFileContent(fileName: string, lines: number) {
        const formData = new FormData();
        formData.append('logs', fileName);
        return this.client.post(API_ENDPOINTS.GET_LOG_FILE_CONTENT(lines), formData, { responseType: 'text' });
    }
}