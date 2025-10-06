import { Component, EventEmitter, Input, OnInit, Output } from '@angular/core';
import { EventListenerDto } from '../../../../model/config.model';
import { FormsModule } from '@angular/forms';
import { InputTextModule } from 'primeng/inputtext';
import { ButtonModule } from 'primeng/button';
import { CheckboxModule } from 'primeng/checkbox';
import { ConfigService } from '../../../../services/config-service';
import { TooltipModule } from 'primeng/tooltip';
import { StyleService } from '../../../../services/style-service';
import { MessageDlgService } from '../../../common/error-dlg/msg-dlg.service';
@Component({
  selector: 'app-edit-listener',
  standalone: true,
  imports: [
    FormsModule,
    InputTextModule,
    ButtonModule,
    CheckboxModule,
    TooltipModule
  ],
  templateUrl: './edit-listener.component.html',
  styleUrl: './edit-listener.component.scss'
})
export class EditListenerComponent implements OnInit {
  listener: EventListenerDto | undefined;

  @Input("listener") set _el(e: EventListenerDto | undefined) {
    if (e) {
      this.listener = JSON.parse(JSON.stringify(e));
    } else {
      this.listener = undefined;
    }
  }
  @Output("close") close = new EventEmitter<boolean>();
  constructor(private configService: ConfigService,
    public style: StyleService, private msgDlg: MessageDlgService) { }
  
  ngOnInit(): void {
  } 

  cancelEdit() {
    this.close.emit(false);
  }

  saveListener() {
    if (this.listener) {
      this.configService.updateEventListener(this.listener).subscribe({
        next: (response) => {
          this.close.emit(true);
          this.msgDlg.showSuccess("Listener updated successfully", "Success");
        },
        error: (err) => {
          console.error('Error updating listener:', err);
          this.close.emit(false);
        }
      });
    }
  }
}
