import { Component, EventEmitter, Input, Output } from '@angular/core';
import { EventTargetDto } from '../../../../model/config.model';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ButtonModule } from 'primeng/button';
import _ from "lodash";
import { CheckboxChangeEvent, CheckboxModule } from 'primeng/checkbox';
import { TableModule } from 'primeng/table';
import { PlatformService } from '../../../../services/platform.service';
import { DialogModule } from 'primeng/dialog';
import { InputTextModule } from 'primeng/inputtext';
import { TooltipModule } from 'primeng/tooltip';

@Component({
  selector: 'app-select-target',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    ButtonModule,
    CheckboxModule,
    TableModule,
    DialogModule,
    InputTextModule,
    TooltipModule
  ],
  templateUrl: './select-target.component.html',
  styleUrl: './select-target.component.scss'
})
export class SelectTargetComponent {
  addTargetFlag: boolean = false;
  uniqueTargets: { Target: string, Selected: boolean }[] = [];

  copyDestinationFlag: boolean = false;

  @Output("nextEvent") nextEvent = new EventEmitter<EventTargetDto[]>();
  @Output("close") closeEvent = new EventEmitter<any>();
  
  @Input("targets") set _targets (t: EventTargetDto[]) {
    this.targets = t;
    if (this.targets) {
      this.uniqueTargets = this.getUniqueTargets();
    }
    this.selectedTargets = this.targets;
  }
  targets: EventTargetDto[] = [];
  selectedTargets: EventTargetDto[] = [];
  target: EventTargetDto | undefined;
  code: string = '';

  newDestName: string = '';
  source: string = '';

  constructor(private ps: PlatformService) {
    this.target = {
      Destination: '',
      Type: '',
      Attributes: '',
      EventClass: '',
      Format: '',
      Id: 0,
      EventListenerId: 0,
      CDate: new Date(),
      MDate: new Date()
    };
  }

  resetTargetObject() {
    this.target = {
      Destination: '',
      Type: '',
      Attributes: '',
      EventClass: '',
      Format: '',
      Id: 0,
      EventListenerId: 0,
      CDate: new Date(),
      MDate: new Date()
    };
    this.code = "{}";
  }

  showNext() {
    this.nextEvent.emit(this.selectedTargets);
  }

  onCancel() {
    this.addTargetFlag = false
    this.resetTargetObject();
  }
  
  goBack() {
    this.closeEvent.emit();
  }

  getUniqueTargets(): { Target: string, Selected: boolean }[] {
    const uniqueTargets = _.uniqBy(this.targets, 'Destination');
    return uniqueTargets.map(target => ({
      Target: target.Destination,
      Selected: true
    }));
  }
  targetChanged(event: CheckboxChangeEvent) {
    this.selectedTargets = this.targets.filter(t => 
      t.Destination == this.uniqueTargets.find(ut => ut.Selected && ut.Target == t.Destination)?.Target
    );
  }

  targetTableHeight() {
    return (this.ps.windowHeight - 450) + "px";
  }

  copyDestination(source: string) {
    this.copyDestinationFlag = true;
    this.source = source;
  }

  copyDestinationNow() {
    this.copyDestinationFlag = false;
    this.targets.forEach(t => {
      if (this.source == t.Destination) {
        const _target = JSON.parse(JSON.stringify(t));
        _target.Id = 0;
        _target.EventListenerId = t.EventListenerId;
        _target.Destination = this.newDestName;
        this.selectedTargets.push(_target);
      }
    });
  }
}
