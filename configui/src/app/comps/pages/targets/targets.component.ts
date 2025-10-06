import { Component, OnInit } from '@angular/core';
import { PlatformService } from '../../../services/platform.service';
import { Table, TableModule } from 'primeng/table';
import { CommonModule } from '@angular/common';
import { ButtonModule } from 'primeng/button';
import { CheckboxChangeEvent, CheckboxModule } from 'primeng/checkbox';
import { EventTargetDto } from '../../../model/config.model';
import { ConfigService } from '../../../services/config-service';
import { ApiResponse } from '../../../model/common.model';
import { FormsModule } from '@angular/forms';
import { DropdownModule } from 'primeng/dropdown';
import { ConfirmService } from '../../common/inline-confirm/confirm-service';
import { MessageDlgService } from '../../common/error-dlg/msg-dlg.service';
import { StyleService } from '../../../services/style-service';
import { DialogModule } from 'primeng/dialog';
import { EditTargetComponent } from "../event-listeners/edit-target/edit-target.component";

@Component({
  selector: 'app-targets',
  standalone: true,
  imports: [
    TableModule,
    CommonModule,
    ButtonModule,
    CheckboxModule,
    FormsModule,
    DropdownModule,
    DialogModule,
    EditTargetComponent
],
  templateUrl: './targets.component.html',
  styleUrl: './targets.component.scss'
})
export class TargetsComponent implements OnInit {

  targets: EventTargetDto[] = [];
  selectedTargets: EventTargetDto[] = [];

  selectAll: boolean = false;

  uniqDestinations: { Dest: string, Selected: boolean }[] = [];
  uniqTypes: { Type: string, Selected: boolean }[] = [];
  uniqFormats: { Format: string, Selected: boolean }[] = [];

  statusOpts: { label: string, value: any }[] = [
    { label: 'All', value: 'All' },
    { label: 'Active', value: true },
    { label: 'Inactive', value: false }
  ];

  editTargetFlag: boolean = false;
  selectedTarget: EventTargetDto | undefined;

  constructor(public ps: PlatformService,
    private configService: ConfigService,
    private msgDlgService: MessageDlgService,
    public style: StyleService,
    private confirmService: ConfirmService) {

  }

  ngOnInit(): void {
    this.getEventTargets();
  }

  closeEditTarget(event: any) {
    this.editTargetFlag = false;
    this.selectedTarget = undefined;
    this.getEventTargets();
  }
  
  getEventTargets() {
    this.configService.getAllEventTargets().subscribe({
      next: (res: ApiResponse<EventTargetDto[]>) => {
        this.targets = res.Data || [];
        this.createFileterData();
      }
    });
  }

  createFileterData() {
    this.uniqDestinations = [{  Dest: "All", Selected: false }];
    this.uniqTypes = [{ Type: "All", Selected: false }];
    this.uniqFormats = [{ Format: "All", Selected: false }];

    this.targets.forEach((target: EventTargetDto) => {
      if (target.Destination && !this.uniqDestinations.some(d => d.Dest === target.Destination)) {
        this.uniqDestinations.push({ Dest: target.Destination, Selected: false });
      }
      if (target.Type && !this.uniqTypes.some(t => t.Type === target.Type)) {
        this.uniqTypes.push({ Type: target.Type, Selected: false });
      }
      if (target.Format && !this.uniqFormats.some(f => f.Format === target.Format)) {
        this.uniqFormats.push({ Format: target.Format, Selected: false });
      }
    });
  }

  getListenerContainerHeight() {
    return this.ps.windowHeight - 100;
  }

  getListenerTableHeight() {
    return (this.ps.windowHeight - 220) + "px";
  }

  selectAllListeners(event: CheckboxChangeEvent, table: Table) {
    const _list = table.filteredValue || this.targets;
    if (event.checked) {
      _list.forEach((target: EventTargetDto) => {
        target.Selected = true;
      });
    } else {
      _list.forEach((target: EventTargetDto) => {
        target.Selected = false;
      });
    }
  }

  activate(status: boolean, event: any) {
    if (status) {
      this.confirmService.getConfirmation({
        message: `You are about to activate selected destinations. Are you sure?`,
        acceptCommand: (data: any) => {
          this.activateTargets(true);
        },
        rejectCommand: (data: any) => {
        },
        data: {}
      }, event);
    } else {
      this.confirmService.getConfirmation({
        message: `You are about to deactivate selected destinations. Are you sure?`,
        acceptCommand: (data: any) => {
          this.activateTargets(false);
        },
        rejectCommand: (data: any) => {
        },
        data: {}
      }, event);
    }
  }

  activateTargets(status: boolean) {
    const selectedTargets = this.targets.filter(t => t.Selected);
    if (selectedTargets.length === 0) {
      this.msgDlgService.showError("Please select at least one target to activate.");
      return;
    }
    const ids = selectedTargets.map(t => t.Id);
    this.configService.activateDeactivateTargets(ids, status).subscribe(
      {
        next: (res: boolean) => {
          if (res) {
            this.msgDlgService.showSuccess("Selected targets updated successfully.");
            this.getEventTargets();
            this.selectAll = false;
          } else {
            this.msgDlgService.showError("Failed to update selected targets.");
          }
        },
        error: (err) => {
          this.msgDlgService.showError("An error occurred while updating targets: " + err.message);
        }
      }
    )
  }

  editTarget(target: EventTargetDto) {
    this.selectedTarget = JSON.parse(JSON.stringify(target));
    this.editTargetFlag = true;
  }
}
