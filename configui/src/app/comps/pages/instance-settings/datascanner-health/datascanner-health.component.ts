import { Component, OnDestroy, OnInit } from '@angular/core';
import { ConfigService } from '../../../../services/config-service';
import { MessageDlgService } from '../../../common/error-dlg/msg-dlg.service';
import { ButtonModule } from 'primeng/button';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-datascanner-health',
  standalone: true,
  imports: [
    ButtonModule,
    CommonModule
  ],
  templateUrl: './datascanner-health.component.html',
  styleUrl: './datascanner-health.component.scss'
})
export class DatascannerHealthComponent implements OnInit, OnDestroy {

  status: string = 'Unknown';
  error: boolean = false;

  healthChecked: any;

  ngOnInit(): void {
    this.getHealthStatus();
    this.healthChecked = setInterval(() => {
      this.getHealthStatus();
    }, 5000);
  }

  ngOnDestroy(): void {
      // Stop the interval when the component is destroyed
      if (this.healthChecked) {
        clearInterval(this.healthChecked);
      }
      this.healthChecked = null;
  }

  constructor(private configService: ConfigService, private msgDlgService: MessageDlgService) {

  }

  restartService() {
    this.configService.restartDataScanner().subscribe({
      next: (response: {Status: string}) => {
        console.log(response);
        this.msgDlgService.showInfo('Data Scanner service restarted successfully');
      },
      error: (error) => {
        console.error('Error restarting service:', error);
        this.msgDlgService.showError(error);
      }
    });
  }

  getHealthStatus() {
    this.configService.checkDataScannerHealth().subscribe({
      next: (response: {Status: string}) => {
        console.log(response);
        if (response.Status == 'Healthy') {
          console.log('Data Scanner is healthy');
          this.status = 'Healthy';
          this.error = false;
        } else {
          this.status = 'Unhealthy';
          this.error = true;
        }
      },
      error: (error) => {
        console.error('Error fetching health status:', error);
        this.status = 'Stopped';
        this.error = true;
      }
    });
  }
}
