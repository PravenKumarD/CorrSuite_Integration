import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { Configuration, Translation } from "../model/config.model";
import { API_ENDPOINTS } from "../model/constants";

@Injectable({ providedIn: 'root' })
export class SettingsService {
    constructor(private http: HttpClient) {

    }

    getAppSettings() {
        return this.http.get(API_ENDPOINTS.GET_CORR_APP_CONFIGURATIONS());
    }
}