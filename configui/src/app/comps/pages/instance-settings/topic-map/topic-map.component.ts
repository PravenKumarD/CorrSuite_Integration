import { CommonModule } from '@angular/common';
import { Component, Input, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { TableModule } from 'primeng/table';
import { TopicMap } from '../../../../model/config.model';
import { PlatformService } from '../../../../services/platform.service';
import { DialogModule } from 'primeng/dialog';
import { ButtonModule } from 'primeng/button';
import { InputTextModule } from 'primeng/inputtext';
import { ConfigService } from '../../../../services/config-service';
import { ApiResponse, PortalError } from '../../../../model/common.model';
import { MessageDlgService } from '../../../common/error-dlg/msg-dlg.service';

@Component({
  selector: 'app-topic-map',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    TableModule,
    DialogModule,
    ButtonModule,
    InputTextModule
  ],
  templateUrl: './topic-map.component.html',
  styleUrl: './topic-map.component.scss'
})
export class TopicMapComponent implements OnInit {
  topicMap: TopicMap[] = [];
  selectedTopic: TopicMap = {
    PlantId: '',
    TopicName: '',
    Id: 0
  };

  editedTopic: TopicMap | undefined;

  addOrEditTopicMap: boolean = false;
  editMode: boolean = false;

  constructor(private ps: PlatformService,
    private configService: ConfigService,
    private msgDlg: MessageDlgService) {
  }

  ngOnInit(): void {
    // Initialization logic here
    this.getTopicMaps();
  }

  // Add any additional methods or properties as needed

  getTopicMaps() {
    this.configService.getTopicMap().subscribe({
      next: (res: ApiResponse<TopicMap[]>) => {
        this.topicMap = res.Data;
      },
      error: (err: PortalError) => {
        console.log(err);
      }
    });
  }

  addNewTopic() {
    this.addOrEditTopicMap = true;
    this.selectedTopic = {
      PlantId: '',
      TopicName: '',
      Id: 0
    };
    this.editMode = false;
    this.editedTopic = undefined;
  }

  editTopicMap(topic: TopicMap) {
    this.addOrEditTopicMap = true;
    this.selectedTopic = JSON.parse(JSON.stringify(topic));
    this.editedTopic = topic;
    this.editMode = true;
  }

  getListenerTableHeight() {
    return (this.ps.windowHeight - 520) + "px";
  }

  saveTopicMap() {     
    this.configService.addOrUpdateTopicMap([this.selectedTopic]).subscribe((res) => {
      console.log(res);
      this.getTopicMaps();
    });

    this.addOrEditTopicMap = false;
  }
}
