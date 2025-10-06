import { Component, EventEmitter, Input, OnInit, Output } from '@angular/core';
import { ConfigService } from '../../../../services/config-service';
import { EventListenerDto, EventListenerQueryDto } from '../../../../model/config.model';
import { CommonModule } from '@angular/common';
import { InputTextModule } from 'primeng/inputtext';
import { MonacoEditorModule } from 'ngx-monaco-editor-v2';
import { FormsModule } from '@angular/forms';
import { ButtonModule } from 'primeng/button';
import { ApiResponse } from '../../../../model/common.model';
import { MessageDlgService } from '../../../common/error-dlg/msg-dlg.service';
@Component({
  selector: 'app-add-new-query',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    InputTextModule,
    MonacoEditorModule,
    ButtonModule
  ],
  templateUrl: './add-new-query.component.html',
  styleUrl: './add-new-query.component.scss'
})
export class AddNewQueryComponent implements OnInit {

  @Input("eventListenerQuery") set _eventListenerQuery(e: EventListenerQueryDto | undefined) {
    if (e) {
      this.eventListenerQuery = e;
    } else {
      this.eventListenerQuery = {
        Id: 0,
        EventListenerId: 0,
        Name: "",
        Query: "",
        Description: ""
      }
    }
  }

  @Input("eventListener") set _eventListener(el: EventListenerDto | undefined) {
    this.eventListener = el;
  }

  eventListenerQuery: EventListenerQueryDto | undefined;
  eventListener: EventListenerDto | undefined;
  @Input("mode") set _mode (m: string) {
    this.mode = m;
  }
  @Output("close") close = new EventEmitter<boolean>();

  editorOptions = {theme: 'vs-light', language: 'sql'};
  mode: string = "add";

  constructor(private configService: ConfigService, private msgDlg: MessageDlgService) { }

  ngOnInit(): void {
  }

  closeDialog(isSaved: boolean = false) {
    this.close.emit(isSaved);
  }

  initSqlEditor(editor: any) {
    if (editor != null) {
      setTimeout(() => {
        editor.getAction('editor.action.formatDocument').run();
      }, 1000);
    }
  }

  saveQuery() {
    if (this.eventListenerQuery != null) {
      if (this.eventListenerQuery.Id > 0) {
        this.configService.updateEventQuery(this.eventListenerQuery).subscribe({
          next: (res: ApiResponse<boolean>) => {
            this.closeDialog(true);
          },
          error: (err: any) => {
            this.msgDlg.showError(err);
          }
        });
      } else {
        if (this.eventListener) {
          this.eventListenerQuery.EventListenerId = this.eventListener.Id;
        }
        this.configService.createEventQuery(this.eventListenerQuery).subscribe({
          next: (res: ApiResponse<boolean>) => {
            this.closeDialog(true);
          },
          error: (err: any) => {
            this.msgDlg.showError(err);
          }
        });
      }
    }
  }

}
