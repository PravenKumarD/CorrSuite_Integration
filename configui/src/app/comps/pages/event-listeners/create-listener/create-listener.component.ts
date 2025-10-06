import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ButtonModule } from 'primeng/button';
import { CheckboxModule } from 'primeng/checkbox';
import { InputTextModule } from 'primeng/inputtext';
import { EventListenerCategory, EventListenerConfigDto, EventListenerDto, EventTargetDto } from '../../../../model/config.model';
import { DropdownModule } from 'primeng/dropdown';
import { MonacoEditorModule } from 'ngx-monaco-editor-v2';
import { StepperModule } from 'primeng/stepper';
import { TableModule } from 'primeng/table';
import { TargetComponent } from './target/target.component';
import { ConfigService } from '../../../../services/config-service';
import { MessageDlgService } from '../../../common/error-dlg/msg-dlg.service';
import { PortalError } from '../../../../model/common.model';
import { Router } from '@angular/router';
import { ConfigValidator } from '../../../../services/config-validator';
import { ColorPickerModule } from 'primeng/colorpicker';
@Component({
  selector: 'app-create-listener',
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
    ColorPickerModule
  ],
  templateUrl: './create-listener.component.html',
  styleUrl: './create-listener.component.scss'
})
export class CreateListenerComponent implements OnInit{

    ngOnInit(): void {
      this.categories = EventListenerCategory;
      console.log(this.categories);
    }

    constructor(private configService: ConfigService,
        private msgservice: MessageDlgService,
        private router: Router, private validator: ConfigValidator) {
      // this.getAllEventTargets();
      this.targets = [];
    }

    // getAllEventTargets() {
    //   this.configService.getAllEventTargets().subscribe({
    //       next: (response) => {
    //         console.log(response);
    //         this.targets = response.Data;
    //       },
    //       error: (error: PortalError) => {
    //         console.log(error);
    //         this.msgservice.showError(error);
    //       }
    //     }
    //   );
    // }


    listener: EventListenerDto = {
      EventName: '',
      EntityName: '',
      Destination: '',
      Description: '',
      Frequency: '',
      LastScanTime: 0,
      BatchSize: 0,
      Status: 0,
      IsActive: false,
      GroupName: '',
      Sequence: 0,
      RunStatus: 0,
      NapTime: 0,
      BulkSync: false,
      Id: 0,
      Tag: '',
      Color: '#000000'
    };
    eventconfig: EventListenerConfigDto = {
      Id: 0,
      EventScanConfigId: 0,
      EventType: '',
      Data: '',
      ApiUrl: '',
      ApiKey: '',
      ApiSecret: '',
      OtherAttributes: ''
    };
    targets: EventTargetDto[] = [];
    categories: any;
    editorOptions = {theme: 'vs-light', language: 'sql'};
    editorOptions2 = {theme: 'vs-light', language: 'json'};

    createdSuccessfully: boolean = false;

    setValue($event: any) {
      console.log($event);
      if ($event.value.Value == "bulksync") {
        this.listener.BulkSync = true;
      } else {
        this.listener.BulkSync = false;
      }
    }

    initSqlEditor(editor: any) {
      if (editor) {
        setTimeout(() => {
          editor.getAction('editor.action.formatDocument').run();
        }, 1000);
      }
    }
    save() {
      console.log(this.listener);
      console.log(this.eventconfig);
    }
    close() {

    }

    goBack() {
      this.router.navigate(['listeners']);
    }

    createListener() {
      const targets = this.targets.filter(t => t.Selected);
      if (targets.length == 0) {
        this.msgservice.showErrorMsg("Please select at least one target", "Validation Error");
        return;
      }
      targets.forEach(t => {
        t.Id = 0;
      });

      if (!this.validator.validateListener(this.listener)) {
        this.msgservice.showErrorMsg("Please fill all the required fields of listener", "Validation Error");
        return;
      }
      if (!this.validator.validateEventConfig(this.eventconfig)) {
        this.msgservice.showErrorMsg("Please fill all the required fields of event config", "Validation Error");
        return;
      }
      
      this.configService.createEventListener({Listener: this.listener, EventConfig: this.eventconfig, Targets: targets}).subscribe({
        next: (response) => {
          console.log(response);
          this.msgservice.showSuccess("Listener created successfully");
          this.createdSuccessfully = true;
        },
        error: (error: PortalError) => {
          console.log(error);
          this.msgservice.showError(error);
        }
      });
    }

    next(nextEvent: any) {
      nextEvent.emit();
    }
}
