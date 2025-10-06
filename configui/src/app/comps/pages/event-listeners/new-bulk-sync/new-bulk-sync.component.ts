import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MonacoEditorModule } from 'ngx-monaco-editor-v2';
import { ButtonModule } from 'primeng/button';
import { CheckboxModule } from 'primeng/checkbox';
import { DropdownModule } from 'primeng/dropdown';
import { InputTextModule } from 'primeng/inputtext';
import { StepperModule } from 'primeng/stepper';
import { TableModule } from 'primeng/table';
import { TargetComponent } from '../create-listener/target/target.component';
import { BulkSyncCreatorDto, EventListenerDto, EventTargetDto } from '../../../../model/config.model';
import { ListenersComponent } from '../listeners/listeners.component';
import { ConfigService } from '../../../../services/config-service';
import { MessageDlgService } from '../../../common/error-dlg/msg-dlg.service';
import { SEEDING_EL_TAG } from '../../../../model/constants';
import { ApiResponse, PortalError } from '../../../../model/common.model';
import { ColorPickerModule } from 'primeng/colorpicker';
import { Router } from '@angular/router';
import { SelectTargetComponent } from "../select-target/select-target.component";

@Component({
  selector: 'app-new-bulk-sync',
  standalone: true,
  imports: [
    CheckboxModule,
    FormsModule,
    CommonModule,
    InputTextModule,
    ButtonModule,
    DropdownModule,
    MonacoEditorModule,
    StepperModule,
    TableModule,
    TargetComponent,
    ListenersComponent,
    ColorPickerModule,
    SelectTargetComponent
],
  templateUrl: './new-bulk-sync.component.html',
  styleUrl: './new-bulk-sync.component.scss'
})
export class NewBulkSyncComponent implements OnInit {
  targets: EventTargetDto[] = [];
  selectedTargets: EventTargetDto[] = []
  eventListeners: EventListenerDto[] = [];
  tagName: string = "";
  color: string = "#000000";

  constructor(
    private configService: ConfigService,
    private msgDlg: MessageDlgService,
    private router: Router,
  ) {
    
  }
  ngOnInit(): void {
    this.getEventListeners();
  }

  getEventListeners() {
    this.configService.getEventListenerWithTag(SEEDING_EL_TAG).subscribe({
      next: (res: ApiResponse<EventListenerDto[]>) => {
        console.log(res);
        this.eventListeners = res.Data.filter(l => l.BulkSync);
      },
      error: (err: PortalError) => {
        this.msgDlg.showError(err);
      }
    });
  }

  getTargets() {
    this.configService.getEventTargetsByTag(SEEDING_EL_TAG).subscribe({
      next: (res: ApiResponse<EventTargetDto[]>) => {
        this.showFilteredTargets(res.Data);
      },
      error: (err: PortalError) => {
        this.msgDlg.showError(err);
      }
    })
  }

  showFilteredTargets(tgt: EventTargetDto[]) {
    const selectedListeners = this.eventListeners.filter(l => l.Selected);
    const targetOptions = tgt.filter(t => selectedListeners.find(l => l.Id == t.EventListenerId) != null);
    targetOptions.forEach(t => t.Selected = true);
    this.targets = targetOptions;
  }

  startSync() {
    const bulk: BulkSyncCreatorDto = {
      Tag: this.tagName,
      Color: this.color,
      EventTargets: this.selectedTargets,
      EventListeners: this.eventListeners.filter(l => l.Selected)
    };
    this.configService.createBulkSync(bulk).subscribe({
      next: (res: ApiResponse<boolean>) => {
        this.msgDlg.showSuccess("Bulk Sync Created", "Success");
        this.router.navigate(['listeners']);
      }
      , error: (err: PortalError) => {
        this.msgDlg.showError(err);
      }
    });
  }

  onStepChange(event: number) {
    if (event == 1) {
      this.getTargets();
    }
  }

  next(nextEvent: any, selectedTargets: EventTargetDto[] | undefined) {
    this.getTargets();
    nextEvent.emit();
    if (selectedTargets) {
      this.selectedTargets = selectedTargets;
    }
  }

  cancel() {
    this.router.navigate(['listeners']);
  }
}
