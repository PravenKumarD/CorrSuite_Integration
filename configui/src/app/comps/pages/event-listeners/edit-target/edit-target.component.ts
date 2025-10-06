import { Component, EventEmitter, Input, Output } from '@angular/core';
import { EventTargetDto } from '../../../../model/config.model';
import { FormsModule } from '@angular/forms';
import { InputTextModule } from 'primeng/inputtext';
import { ButtonModule } from 'primeng/button';
import { ConfigService } from '../../../../services/config-service';
import { MonacoEditorModule } from 'ngx-monaco-editor-v2';
import { CheckboxModule } from 'primeng/checkbox';

@Component({
  selector: 'app-edit-target',
  standalone: true,
  imports: [
    FormsModule,
    InputTextModule,
    ButtonModule,
    MonacoEditorModule,
    CheckboxModule
  ],
  templateUrl: './edit-target.component.html',
  styleUrl: './edit-target.component.scss'
})
export class EditTargetComponent {
  constructor(private configService: ConfigService) {

  }

  @Input("target") set _target (t: EventTargetDto | undefined) {
    this.target = t;
    if (this.target) {
      this.code = this.target.Attributes;
    }
    if (this._editor) {
      const _this = this;
      setTimeout(() => {
        _this._editor.getAction('editor.action.formatDocument').run();
      }, 1000);
    }
  }

  @Input("mode") set _mode (m: string | undefined) {
    if (m) {
      this.mode = m;
    }
  }

  @Output() closeEditTarget = new EventEmitter<boolean>();

  target: EventTargetDto | undefined;
  mode: string = "edit";
  editorOptions = {theme: 'vs-dark', language: 'json'};
  code: string= "{}";
  _editor: any;

  close() {
    this.closeEditTarget.emit(true);
  }

  initEditor(editor: any) {
    if (editor) {
      this._editor = editor;
      setTimeout(() => {
        editor.getAction('editor.action.formatDocument').run();
      }, 1000);
    }
  }

  save() {
    const _code = JSON.stringify(JSON.parse(this.code));
    if (this.target) {
      this.target.Attributes = _code;
      if (this.mode == "add") {
        this.configService.createEventTarget(this.target).subscribe((response) => {
          this.closeEditTarget.emit(true);
        });
      } else {
        this.configService.updateEventTarget(this.target).subscribe((response) => {
          this.closeEditTarget.emit(true);
        });
      }
    }
  }
}
