import { Component, OnInit, HostListener } from '@angular/core';
import uniqBy from 'lodash/uniqBy';
import { Table, TableModule } from 'primeng/table'; 
import { ImportEventListenerDto } from '../../../model/config.model';
import { ConfigService } from '../../../services/config-service';
import { ApiResponse, PortalError } from '../../../model/common.model';
import { MessageDlgService } from '../../common/error-dlg/msg-dlg.service';
import { ConfirmService } from '../../common/inline-confirm/confirm-service';
import { StyleService } from '../../../services/style-service';
import { PlatformService } from '../../../services/platform.service';
import { TranslateService } from '@ngx-translate/core';
import { CheckboxChangeEvent, CheckboxModule } from 'primeng/checkbox';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { DropdownModule } from 'primeng/dropdown';
import { ButtonModule } from 'primeng/button';
import { TagModule } from 'primeng/tag';
import { TimeAgoPipe } from '../../../pipes/timeago.pipe';
import { OverlayPanelModule } from 'primeng/overlaypanel';
import { TooltipModule } from 'primeng/tooltip';

@Component({
  selector: 'app-import-event-listeners',
  standalone: true,
  imports: [
    TableModule, 
    CheckboxModule, 
    FormsModule, 
    CommonModule,
    ButtonModule,
    DropdownModule,
    TagModule,
    TimeAgoPipe,
    OverlayPanelModule,
    TooltipModule
  ],
  templateUrl: './import-event-listeners.component.html',
  styleUrl: './import-event-listeners.component.scss'
})
export class ImportEventListenersComponent implements OnInit {
  eventListeners: ImportEventListenerDto[] = [];
  uniqTags: { Tag: string; Selected: boolean; Color: string }[] = [];
  selectAll = false;
  listenerTableHeight = '400px';
  private preslecctIds: number[] = [];

  selectedImportListenerForDetails: ImportEventListenerDto | undefined;
  error: { code: string, message: string } | undefined;

  constructor(
    private configService: ConfigService,
    private msgDlg: MessageDlgService,
    private confirmService: ConfirmService,
    public style: StyleService,
    private ps: PlatformService,
    private ts: TranslateService
  ) {}

  acknowledgmentOptions = [
    { label: "All", value: "all" },
    { label: "Yes", value: true },
    { label: "No", value: false }
  ];

    activeOptions = [
    { label: "All", value: "all" },
    { label: "Active", value: true },
    { label: "Inactive", value: false }
  ];

  ngOnInit() {
    this.onResize();
    this.loadListeners(true);
  }

    selectAllListeners(event: CheckboxChangeEvent, table: Table) {
      const _list = table.filteredValue || this.eventListeners;
      if (event.checked) {
        _list.forEach((listener: ImportEventListenerDto) => {
          listener.Selected = true;
        });
      } else {
        _list.forEach((listener: ImportEventListenerDto) => {
          listener.Selected = false;
        });
      }
    }

  showImportListenerError(op: any, event: any, listener: ImportEventListenerDto) {
    this.selectedImportListenerForDetails = listener;
    op.toggle(event);
    this.error = this.style.getImportErrorMessage(listener);
  }

  getListenerTableHeight() {
    return (this.ps.windowHeight - 220) + "px";
  }

    getListenerContainerHeight() {
    return this.ps.windowHeight - 100;
  }

  @HostListener('window:resize')
  onResize() {
    this.listenerTableHeight = `${window.innerHeight - 220}px`;
  }

  loadListeners(reset = false) {
    this.configService.getImportEventListeners()
      .subscribe({
        next: (res: ApiResponse<ImportEventListenerDto[]>) => {
          this.eventListeners = res.Data;
          this.uniqTags = [
            { Tag: 'All', Selected: true, Color: '#0054fe' },
            ...uniqBy(this.eventListeners, 'Tag')
              .map(l => ({ Tag: l.Tag, Selected: true, Color: l.Color }))
          ];
          if (!reset) this.restoreSelection();
          else this.preslecctIds = [];
        },
        error: err => this.msgDlg.showError(err)
      });
  }

  restoreSelection() {
    this.eventListeners.forEach(l => l.Selected = this.preslecctIds.includes(l.Id));
    this.preslecctIds = [];
  }

  activate(isActive: boolean, event: Event) {
    const selected = this.eventListeners.filter(l => l.Selected).map(l => l.Id);
    if (!selected.length) {
      this.msgDlg.showInfo(this.ts.instant('Please select at least one listener to activate/deactivate'));
      return;
    }
    this.preslecctIds = selected;
    const title = isActive ? 'activate' : 'deactivate';
    this.confirmService.getConfirmation({
      message: this.ts.instant(`Are you sure you want to ${title} selected listeners?. If you confirm, need a restart from settings page for changes to take effect.`),
      data: {},
      acceptCommand: (data: any) => {
        this.configService.activateDeactivateImportListener(selected, isActive).subscribe({
          next: (res: ApiResponse<boolean>) => {
            this.loadListeners(true);
          },
          error: (err: PortalError) => {
            this.msgDlg.showError(err);
          }
        });
      },
      rejectCommand: (data: any) => {
      }
    }, event);
  }
}
