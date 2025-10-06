import { Component, EventEmitter, Input, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ButtonModule } from 'primeng/button';
import { InputTextModule } from 'primeng/inputtext';
import { EventTargetDto } from '../../../../../model/config.model';
import { MonacoEditorModule } from 'ngx-monaco-editor-v2';
import { TableModule } from 'primeng/table';
import { CheckboxModule } from 'primeng/checkbox';
import { DialogModule } from 'primeng/dialog';
import { TooltipModule } from 'primeng/tooltip';
import { PlatformService } from '../../../../../services/platform.service';
import { MessageDlgService } from '../../../../common/error-dlg/msg-dlg.service';

@Component({
  selector: 'app-target',
  standalone: true,
  imports: [
    FormsModule,
    InputTextModule,
    ButtonModule,
    MonacoEditorModule,
    TableModule,
    CheckboxModule,
    DialogModule,
    TooltipModule
  ],
  templateUrl: './target.component.html',
  styleUrl: './target.component.scss'
})
export class TargetComponent {
  @Input("target") set _target (t: EventTargetDto | undefined) {
    this.target = t || {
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

  @Input("targets") set _targets (t: EventTargetDto[]) {
    this.targets = t;
  }
  targets: EventTargetDto[] = [];
  target: EventTargetDto;
  code: string = "";
  addTargetFlag: boolean = false;

  editorOptions = {theme: 'vs-dark', language: 'json'};
  @Output("nextEvent") nextEvent = new EventEmitter<any>();
  @Output("close") closeEvent = new EventEmitter<any>();

  constructor(private ps: PlatformService, private msgDlg: MessageDlgService) {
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
  

  initEditor(editor: any) {
    if (editor) {
      setTimeout(() => {
        editor.getAction('editor.action.formatDocument').run();
      }, 1000);
    }
  }

  addTarget() {
    if (this.validateTarget()) {
      if (this.checkForDuplicate(this.target)) {
        this.addTargetFlag = false;
        this.target.Attributes = this.code;
        this.targets.push(this.target);
        this.resetTargetObject();
      } else {
        this.msgDlg.showErrorMsg("Target Already exists", "Duplicate target");
      }
    }
  }

  copyDestination(target: EventTargetDto) {
    this.addTargetFlag = true;
    this.target = JSON.parse(JSON.stringify(target));
    this.code = this.target.Attributes;
  }

  showNext() {
    this.nextEvent.emit();
  }

  targetTableHeight() {
    return (this.ps.windowHeight - 330) + "px";
  }

  checkForDuplicate(target: EventTargetDto) {
    const _existing = this.targets.find(t => t.EventClass == target.EventClass 
        && t.Format == target.Format && t.Destination == target.Destination);
    return _existing == undefined;
  }

  validateTarget() {
    if (!this.target.Destination || this.target.Destination == "") {
      this.msgDlg.showErrorMsg("Please enter destination", "Validation Error");
      return false;
    }
    if (!this.target.EventClass || this.target.EventClass == "") {
      this.msgDlg.showErrorMsg("Please enter event class", "Validation Error");
      return false;
    }
    if (!this.target.Format || this.target.Format == "") {
      this.msgDlg.showErrorMsg("Please enter format", "Validation Error");
      return false;
    }
    if (!this.target.Type || this.target.Type == "") {
      this.msgDlg.showErrorMsg("Please enter type", "Validation Error");
      return false;
    }
    return true;
  }

  onCancel() {
    this.addTargetFlag = false
    this.resetTargetObject();
  }
  
  goBack() {
    this.closeEvent.emit();
  }
}
