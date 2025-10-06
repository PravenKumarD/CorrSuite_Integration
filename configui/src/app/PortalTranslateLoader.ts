import { HttpClient } from "@angular/common/http";
import { TranslateLoader } from "@ngx-translate/core";
import { Observable, of } from "rxjs";


export class PortalTranslateLoader implements  TranslateLoader {
    constructor(private http: HttpClient) {}
    getTranslation(lang: string): Observable<any> {
        return of ({});
    }
}

export class MockTranslationLoader implements TranslateLoader {
    getTranslation(lang: string): Observable<any> {
        return of ({});
    }
}