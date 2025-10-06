import { Component, EventEmitter, Input, OnInit, Output } from '@angular/core';
import { EventListenerConfigDto } from '../../../../model/config.model';
import { FormsModule } from '@angular/forms';
import { InputTextModule } from 'primeng/inputtext';
import { MonacoEditorModule } from 'ngx-monaco-editor-v2';
import { ButtonModule } from 'primeng/button';
import { ConfigService } from '../../../../services/config-service';
import { MessageDlgService } from '../../../common/error-dlg/msg-dlg.service';


@Component({
  selector: 'app-edit-query',
  standalone: true,
  imports: [
    FormsModule,
    InputTextModule,
    MonacoEditorModule,
    ButtonModule
  ],
  templateUrl: './edit-query.component.html',
  styleUrl: './edit-query.component.scss'
})
export class EditQueryComponent implements OnInit {
  editorOptions = {theme: 'vs-light', language: 'sql'};
  editorOptionsJson = {theme: 'vs-light', language: 'json'};
  eventconfig: EventListenerConfigDto | undefined;

  sqlEditor: any;
  jsonEditor: any;
  
  @Input("eventconfig") set _eventconfig (e: EventListenerConfigDto | undefined) {
    this.eventconfig = e;
  }

  @Output("close") closeEvent = new EventEmitter<boolean>();

  @Input("index") set _index (i: number) {
    setTimeout(() => {
      if (this.sqlEditor) {
        this.sqlEditor.layout();
      }
      if (this.jsonEditor) {
        this.jsonEditor.layout();
      }
    }, 300);
  }

  constructor(private configService: ConfigService, private msgDlg: MessageDlgService) {

  }

  ngOnInit(): void {

  }

  initSqlEditor(editor: any) {
    if (editor) {
      this.sqlEditor = editor;
      setTimeout(() => {
        editor.layout();
        editor.getAction('editor.action.formatDocument')?.run();
      }, 1000);
      
      setTimeout(() => {
        editor.layout();
        editor.getAction('editor.action.formatDocument')?.run();
      }, 2000);
    }
  }
  
  initEditor(editor: any) {
    this.jsonEditor = editor;
    if (editor) {
      setTimeout(() => {
        editor.layout();
        editor.getAction('editor.action.formatDocument').run();
      }, 1000);

      setTimeout(() => {
        editor.layout();
        editor.getAction('editor.action.formatDocument').run();
      }, 2000);
    }
  }

  save() {
    if (this.eventconfig) {
      this.configService.updateEventConfiguration(this.eventconfig).subscribe({
        next: (res) => {
          this.closeEvent.emit(true);
          this.msgDlg.showSuccess("Event configuration updated successfully", "Success");
        },
        error: (err) => {
          this.msgDlg.showError(err);
        }
      });
    }
  }
  close() {
    this.closeEvent.emit(false);
  }
}
