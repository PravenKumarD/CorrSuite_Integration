import { Component, OnInit } from '@angular/core';
import { LogService } from '../../../services/log-service';
import { ApiResponse } from '../../../model/common.model';
import { LogFileMetadata } from '../../../model/config.model';
import { MessageDlgService } from '../../common/error-dlg/msg-dlg.service';
import { PlatformService } from '../../../services/platform.service';
import { TableModule } from 'primeng/table';
import { CommonModule } from '@angular/common';
import { CheckboxModule } from 'primeng/checkbox';
import { FormsModule } from '@angular/forms';
import { ButtonModule } from 'primeng/button';
import { DialogModule } from 'primeng/dialog';
import { TimeAgoPipe } from "../../../pipes/timeago.pipe";
import { CalendarModule } from 'primeng/calendar';

@Component({
  selector: 'app-logs',
  standalone: true,
  imports: [
    TableModule,
    CommonModule,
    CheckboxModule,
    FormsModule,
    ButtonModule,
    DialogModule,
    TimeAgoPipe,
    CalendarModule
],
  templateUrl: './logs.component.html',
  styleUrl: './logs.component.scss'
})
export class LogsComponent implements OnInit {
  
  logFiles: LogFileMetadata[] = [];
  allLogFiles: LogFileMetadata[] = [];
  selectedLogs: string[] = []; // Array to hold selected log file names

  showLiveLogs: boolean = false;
  logFileContent: string = '';

  selectedFile: string = '';

  _interval: any;

  autoRefresh: boolean = true;

  filterDate: Date = new Date();

  constructor(private logService: LogService,
    private msgDlgService: MessageDlgService,
    public ps: PlatformService) {
    this.getListOfLogFiles();
  }

  ngOnInit(): void {
  }

  download() {
    this.selectedLogs = this.logFiles.filter(file => file.Selected).map(file => file.FileName || "");

    if (this.selectedLogs.length === 0) {
      this.msgDlgService.showErrorMsg('Please select at least one log file to download.');
      return;
    }
    this.downloadSelected();
  }

  getListOfLogFiles() {
    this.logService.getLogFiles().subscribe({
      next: (res: ApiResponse<LogFileMetadata[]>) => {
        this.logFiles = res.Data;
        this.allLogFiles = res.Data; // Store all log files for filtering
      },
      error: (err) => {
        console.error("Error occurred while fetching log files: ", err);
      }
    });
  }

  downloadSelected() {
    console.log('Downloading selected logs:', this.selectedLogs);

    this.logService.downLoadLogFiles(this.selectedLogs).subscribe({
      next: (blob: Blob) => {
        const url = window.URL.createObjectURL(blob); // Create a URL for the Blob
        const a = document.createElement('a'); // Create an anchor element
        a.href = url;
        a.download = 'logs.zip'; // Set the filename
        a.click(); // Trigger the download
        window.URL.revokeObjectURL(url); // Revoke the URL to free memory
      },
      error: (err) => {
        console.error('Error downloading selected logs:', err);
        this.msgDlgService.showErrorMsg('Error downloading selected logs, please try again');
      }
    });
  }
  getFileContent(fileName: string) {
    this.showLiveLogs = true;
    this.selectedFile = fileName;
    this.loadFileContent();
    this._interval = setInterval(() => {
      if (this.autoRefresh) {
        this.loadFileContent();
      }
    }, 5000); 
  }

  closeLogs(event: any) {
    if (this._interval) {
      clearInterval(this._interval);
      this._interval = null;
    }
    this.selectedFile = '';
  }

  loadFileContent() {
    if (this.selectedFile === '') {
      return;
    }
    this.logService.getFileContent(this.selectedFile, 500).subscribe({
      next: (res: string) => {
        this.logFileContent = res;
      },
      error: (err) => {
        console.error("Error occurred while fetching log file content: ", err);
        this.msgDlgService.showErrorMsg('Error fetching log file content, please try again');
      }
    });
  }

  filterByDate(selDate: Date) {
    const _dt = `${selDate.getFullYear()}${this.formatDateOrMonth(selDate.getMonth() + 1)}${this.formatDateOrMonth(selDate.getDate())}`;
    console.log("Selected Date => ", _dt);
    this.logFiles = this.allLogFiles.filter(file => {
      return file.FileName != null ? file.FileName?.indexOf(_dt) > -1 : false;
    });
  }

  formatDateOrMonth(mn: number): string {
    return mn < 10 ? `0${mn}` : `${mn}`;
  }

  getListenerContainerHeight() {
    return this.ps.windowHeight - 100;
  }
  getListenerTableHeight() {
    return (this.ps.windowHeight - 220) + "px";
  }
}
