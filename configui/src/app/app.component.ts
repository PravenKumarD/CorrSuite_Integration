import { AfterViewInit, Component, Host, HostListener } from '@angular/core';
import { Router, RouterOutlet } from '@angular/router';
import { TopbarComponent } from './comps/common/topbar/topbar.component';
import { AppUserData, Branding, Company } from './model/access.model';
import { TranslateService } from '@ngx-translate/core';
import { MenuItem } from 'primeng/api';
import { ErrorDlgComponent } from './comps/common/error-dlg/error-dlg.component';
import { ToastModule } from 'primeng/toast';
import { MissingTxComponent } from './comps/common/missing-tx/missing-tx.component';
import { CommonModule } from '@angular/common';
import { PlatformService } from './services/platform.service';
import { InlineConfirmComponent } from './comps/common/inline-confirm/inline-confirm.component';
import { NgHttpLoaderModule } from 'ng-http-loader';
import { ConfirmDialogModule } from 'primeng/confirmdialog';
import { ConfigService } from './services/config-service';
import { ApiResponse } from './model/common.model';
import { AppVersionDto } from './model/config.model';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [
    RouterOutlet,
    TopbarComponent,
    ErrorDlgComponent,
    ToastModule,
    MissingTxComponent,
    CommonModule,
    InlineConfirmComponent,
    NgHttpLoaderModule,
    ConfirmDialogModule
  ],
  templateUrl: './app.component.html',
  styleUrl: './app.component.scss',
  providers: []
})
export class AppComponent implements AfterViewInit{
  title = 'Corr Intg';
  branding: Branding | undefined;
  company: Company | undefined;
  user: AppUserData | undefined;
  hideHeaders: boolean = false;

  filteredPatterns = ["logdownload"];

  constructor(
    private readonly txservice: TranslateService,
    private readonly configService: ConfigService,
    private readonly router: Router, private ps: PlatformService) {
    
  }

  @HostListener('window:resize', ['$event'])
  onWindowResize(event?: any) {
    console.log("Window Event => ", event);
    this.ps.windowResized();
  }

  ngAfterViewInit(): void {
      this.configService.getVersions().subscribe({
        next: (res: ApiResponse<AppVersionDto[]>) => {
          this.configService.versions = res.Data;
          this.title = `Corr Intg ${this.configService.version()}`;
          document.title = this.title;
        }
      })
  }

  navigate(item: MenuItem) {
    this.router.navigate([item.id]);
  }

  logoutUser() {

  }

  signInUser() {

  }
}
