import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, OnInit, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ButtonModule } from 'primeng/button';
import { TableModule } from 'primeng/table';
import { EventListenerDto } from '../../../../model/config.model';
import { StyleService } from '../../../../services/style-service';
import { PlatformService } from '../../../../services/platform.service';
import { CheckboxModule } from 'primeng/checkbox';
import { DropdownModule } from 'primeng/dropdown';

@Component({
  selector: 'app-listeners',
  standalone: true,
  imports: [
    TableModule,
    CommonModule,
    FormsModule,
    ButtonModule,
    CheckboxModule,
    DropdownModule
  ],
  templateUrl: './listeners.component.html',
  styleUrl: './listeners.component.scss'
})
export class ListenersComponent implements OnInit {
  @Input("listeners") set _listeners(_l: EventListenerDto[]) {
    this.eventListeners = _l;
  }
  eventListeners: EventListenerDto[] = [];
  @Output("showNext") showNextEvt = new EventEmitter<boolean>();
  @Output("close") closeEvt = new EventEmitter<boolean>();

  bulkSyncOptions = [
    { label: "Yes", value: true },
    { label: "No", value: false }
  ];

  constructor(
    public style: StyleService,
    private ps: PlatformService
  ) {
    
  }
  ngOnInit(): void {

  }

  getListenerTableHeight() {
    return (this.ps.windowHeight - 320) + "px";
  }

  showNext(next: boolean) {
    this.showNextEvt.emit(next);
  }

  goBack() {
    this.closeEvt.emit(true);
  }
}
