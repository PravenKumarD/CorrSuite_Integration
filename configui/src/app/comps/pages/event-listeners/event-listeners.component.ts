import { Component, OnInit, ViewChild } from '@angular/core';
import { Table, TableModule } from 'primeng/table';
import { ConfigService } from '../../../services/config-service';
import { ApiResponse, PortalError } from '../../../model/common.model';
import { EventListenerConfigDto, EventListenerDto, EventListenerQueryDto, EventTargetDto } from '../../../model/config.model';
import { MessageDlgService } from '../../common/error-dlg/msg-dlg.service';
import { CommonModule } from '@angular/common';
import { DialogModule } from 'primeng/dialog';
import { EditListenerComponent } from "./edit-listener/edit-listener.component";
import { EditTargetComponent } from "./edit-target/edit-target.component";
import { EditQueryComponent } from "./edit-query/edit-query.component";
import { StyleService } from '../../../services/style-service';
import { TooltipModule } from 'primeng/tooltip';
import { Router } from '@angular/router';
import { ButtonModule } from 'primeng/button';
import { AddNewQueryComponent } from "./add-new-query/add-new-query.component";
import { PlatformService } from '../../../services/platform.service';
import { DropdownModule } from 'primeng/dropdown';
import _ from 'lodash';
import { SidebarModule } from 'primeng/sidebar';
import { TabViewModule } from 'primeng/tabview';
import { OverlayPanelModule } from 'primeng/overlaypanel';
import { TimeAgoPipe } from '../../../pipes/timeago.pipe';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { CheckboxChangeEvent, CheckboxModule } from 'primeng/checkbox';
import { FormsModule } from '@angular/forms';
import { ConfirmService } from '../../common/inline-confirm/confirm-service';

@Component({
  selector: 'app-event-listeners',
  standalone: true,
  imports: [
    TableModule,
    CommonModule,
    DialogModule,
    EditListenerComponent,
    EditTargetComponent,
    EditQueryComponent,
    TooltipModule,
    ButtonModule,
    AddNewQueryComponent,
    DropdownModule,
    SidebarModule,
    TabViewModule,
    OverlayPanelModule,
    TimeAgoPipe,
    TranslateModule,
    CheckboxModule,
    FormsModule
],
  providers: [
    TimeAgoPipe
  ],
  templateUrl: './event-listeners.component.html',
  styleUrl: './event-listeners.component.scss'
})
export class EventListenersComponent implements OnInit {
  eventListeners: EventListenerDto[] = [];
  eventListenerConfig: EventListenerConfigDto | undefined;
  targets: EventTargetDto[] = [];

  selectedListener: EventListenerDto | undefined;
  selectedTarget: EventTargetDto | undefined;
  newTarget: EventTargetDto | undefined;
  editListenerFlag: boolean = false;
  editTargetFlag: boolean = false;
  editQueryFlag: boolean = false;
  
  addNewQueryFlag: boolean = false;
  addNewQueryMode: string = "add";

  addTargetFlag: boolean = false;
  eventQueries: EventListenerQueryDto[] = [];
  selectedEventQuery: EventListenerQueryDto | undefined;

  uniqTags: { Tag: string, Selected: boolean, Color: string }[] = [];
  showListenerEdit: boolean = false;
  selectedIndex: number = -1;

  error: { code: string, message: string } | undefined;
  selectedListenerForDetails: EventListenerDto | undefined;

  preslecctIds: number[] = [];

  bulkSyncOptions = [
    { label: "All", value: "all" },
    { label: "Yes", value: true },
    { label: "No", value: false }
  ];

  activeOptions = [
    { label: "All", value: "all" },
    { label: "Active", value: true },
    { label: "Inactive", value: false }
  ];

  selectAll: boolean = false;

  constructor(private configService: ConfigService,
    private confirmService: ConfirmService,
    private msgDlg: MessageDlgService,
      public style: StyleService,
      private router: Router,
      private ts: TranslateService,
      private ps: PlatformService) { 

    }
  
  ngOnInit(): void {
    this.getEventListeners(true);
  }

  selectAllListeners(event: CheckboxChangeEvent, table: Table) {
    const _list = table.filteredValue || this.eventListeners;
    if (event.checked) {
      _list.forEach((listener: EventListenerDto) => {
        listener.Selected = true;
      });
    } else {
      _list.forEach((listener: EventListenerDto) => {
        listener.Selected = false;
      });
    }
  }

  activate(isActive: boolean, event: Event) {
    const _list = this.eventListeners.filter(listener => listener.Selected).map(listener => {
      return listener.Id;
    });
    if (_list.length == 0) {
      this.msgDlg.showInfo(this.ts.instant("Please select at least one listener to activate/deactivate"));
      return;
    }
    this.preslecctIds = _list;
    this.confirmService.getConfirmation({
      message: isActive ? this.ts.instant("Are you sure you want to activate the selected listeners?"):
                          this.ts.instant("Are you sure you want to deactivate the selected listeners?"),
      data: {},
      acceptCommand: (data: any) => {
        this.configService.activateDeactivateListener(_list, isActive).subscribe({
          next: (res: ApiResponse<boolean>) => {
            this.getEventListeners(true);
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

  getEventListeners(firstLoad: boolean = false) {
    this.configService.getEventListeners().subscribe({
      next: (res: ApiResponse<EventListenerDto[]>) => {
        console.log(res);
        this.eventListeners = res.Data;
        this.generateUniqTags();
        if (firstLoad) {
          // this.selectedListener = this.eventListeners[0];
          // this.getConfigurations(this.selectedListener);
        }
        if (this.preslecctIds.length > 0) {
          this.eventListeners.forEach(listener => {
            if (this.preslecctIds.includes(listener.Id)) {
              listener.Selected = true;
            }
          });
        }
        this.preslecctIds = [];
      },
      error: (err: PortalError) => {
        this.msgDlg.showError(err);
      }
    });
  }

  generateUniqTags() {
    this.uniqTags = _.uniqBy(this.eventListeners, 'Tag').map(tag => ({
      Tag: tag.Tag,
      Selected: true,
      Color: tag.Color
    }));
    this.uniqTags.splice(0, 0, { Tag: "All", Selected: true, Color: "#0054fe" });
  }

  getConfigurations(listener: EventListenerDto) {
    this.selectedListener = listener;
    this.configService.getEventConfigurations(listener.Id).subscribe({
      next: (res: ApiResponse<EventListenerConfigDto[]>) => {
        if (res.Data.length > 0) {
          this.eventListenerConfig = res.Data[0];
          this.showListenerEdit = true;
        } else {
          this.msgDlg.showInfo('No configurations found');
          this.showListenerEdit = true;
          this.eventListenerConfig = {
            Id: 0,
            EventScanConfigId: listener.Id,
            Data: "",
            EventType: "query",
            OtherAttributes: "{}"
          };
        }
      },
      error: (err: PortalError) => {
        this.msgDlg.showError(err);
      }
    });
    this.getEventTargets(listener);
    this.getEventQueries(listener);
  }

  getEventTargets(listener: EventListenerDto) {
    this.configService.getEventTargets(listener.Id).subscribe({
      next: (res: ApiResponse<EventTargetDto[]>) => {
        this.targets = res.Data;
      },
      error: (err: PortalError) => {
        this.msgDlg.showError(err);
      }
    });
  }

  editListener(listener: EventListenerDto) {
    this.selectedListener = listener;
    // this.editListenerFlag = true;
    this.getConfigurations(listener);
  }
  closeEditListener(event: boolean) {
    this.editListenerFlag = false;
    if (event) {
      this.getEventListeners();
    }
  }

  editTarget(target: EventTargetDto) {
    this.selectedTarget = target;
    this.editTargetFlag = true;
  }
  closeEditTarget(event: boolean) {
    this.editTargetFlag = false;
    if (event) {
      if (this.selectedListener) {
        this.getEventTargets(this.selectedListener);
      }
    }
  }

  // editQuery(config: EventListenerConfigDto) {
  //   this.selectedEventConfig = config;
  //   this.editQueryFlag = true;
  // }
  closeEditQuery(saved: boolean) {
    this.editQueryFlag = false;
  }

  addNewListener() {
    this.router.navigate(['/listeners/create']);
  }

  addTarget() {
    this.addTargetFlag = true;
    this.newTarget = {
      Id: 0,
      EventListenerId: this.selectedListener?.Id ?? 0,
      EventClass: "",
      Destination: "",
      Type: "",
      Format: "",
      Attributes: "",
      CDate: new Date(),
      MDate: new Date(),
    };
  }

  closeAddTarget(event: boolean) {
    this.addTargetFlag = false;
  }

  getEventQueries(listener: EventListenerDto) {
    if (listener) {
      this.configService.getEventQueries(listener.Id).subscribe({
        next: (res: ApiResponse<EventListenerQueryDto[]>) => {
          this.eventQueries = res.Data;
        },
        error: (err: PortalError) => {
          this.msgDlg.showError(err);
        }
      });
    }
  }

  editEventQuery(query: EventListenerQueryDto) {
    this.selectedEventQuery = query;
    this.addNewQueryFlag = true;
    this.addNewQueryMode = "edit";
  }

  addQuery() {
    this.addNewQueryFlag = true;
    this.addNewQueryMode = "add";
    this.selectedEventQuery = undefined;
  }

  closeAddQuery(event: boolean) {
    this.addNewQueryFlag = false;
    if (event && this.selectedListener) {
      this.getEventQueries(this.selectedListener);
    }
  }

  startNewSync() {
    this.router.navigate(['listeners', 'bulk']);
  }

  // Heights
  getListenerTableHeight() {
    return (this.ps.windowHeight - 220) + "px";
  }

  getListenerContainerHeight() {
    return this.ps.windowHeight - 100;
  }

  getConfigSectionHeight() {
    return 390;
  }

  gettargetScrollHeight() {
    return "290px";
  }

  onTabChange(index: number) {
    this.selectedIndex = index;
  }

  showListenerError(op: any, event: any, listener: EventListenerDto) {
    this.selectedListenerForDetails = listener;
    op.toggle(event);
    this.error = this.style.getErrorMessage(listener);
  }

  retryListener(listener: EventListenerDto) {
    this.configService.resetErrorState(listener.Id).subscribe({
      next: (res: boolean) => {
        this.msgDlg.showSuccess(this.ts.instant("Listener reset successfully"), this.ts.instant("Success"));
        this.getEventListeners();
      },
      error: (err: PortalError) => {
        this.msgDlg.showError(err);
      }
    });
  }
}
