import { APP_INITIALIZER, ApplicationConfig, importProvidersFrom } from '@angular/core';
import { provideRouter, withHashLocation } from '@angular/router';

import { routes } from './app.routes';
import { HttpClient, provideHttpClient, withInterceptors, withInterceptorsFromDi } from '@angular/common/http';
import { provideAnimations } from '@angular/platform-browser/animations';
import { demoInterceptor } from './intg/http.interceptor';
import { KeycloakService } from 'keycloak-angular';
import { MissingTranslationHandler, MissingTranslationHandlerParams, TranslateLoader, TranslateModule } from '@ngx-translate/core';
import { PortalTranslateLoader } from './PortalTranslateLoader';
import { ConfirmationService, MessageService } from 'primeng/api';
import { MissingTxComponent } from './comps/common/missing-tx/missing-tx.component';
import { NgHttpLoaderModule } from 'ng-http-loader';
import { MonacoEditorModule, NgxMonacoEditorConfig } from 'ngx-monaco-editor-v2';

export const monacoConfig: NgxMonacoEditorConfig = {
  baseUrl: window.location.origin + "/assets"
}

export const appConfig: ApplicationConfig = {
  providers: [
    KeycloakService,
    provideRouter(routes, withHashLocation()),
    provideHttpClient(withInterceptors([demoInterceptor])),
    provideHttpClient(withInterceptorsFromDi()),
    provideAnimations(),
    importProvidersFrom(
    TranslateModule.forRoot({
      loader: {
        provide: TranslateLoader,
          useFactory: HttpLoaderFactory,
          deps: [HttpClient]
      },
      missingTranslationHandler: {
        provide: MissingTranslationHandler,
        useClass: MissingTxComponent
      },
    })),
    MessageService,
    ConfirmationService,
    importProvidersFrom(NgHttpLoaderModule.forRoot()),
    importProvidersFrom(MonacoEditorModule.forRoot(monacoConfig))
  ]
};

export function HttpLoaderFactory(http: HttpClient) {
  return new PortalTranslateLoader(http);
}
