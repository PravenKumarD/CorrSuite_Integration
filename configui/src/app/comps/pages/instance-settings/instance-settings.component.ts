import { Component, OnInit } from '@angular/core';
import { TopicMapComponent } from "./topic-map/topic-map.component";
import { ButtonModule } from 'primeng/button';
import { DatascannerHealthComponent } from "./datascanner-health/datascanner-health.component";

@Component({
  selector: 'app-instance-settings',
  standalone: true,
  imports: [
    TopicMapComponent,
    ButtonModule,
    DatascannerHealthComponent
],
  templateUrl: './instance-settings.component.html',
  styleUrl: './instance-settings.component.scss'
})
export class InstanceSettingsComponent implements OnInit {
  constructor() {
  }

  ngOnInit(): void {
    // Initialization logic here
  }

  // Add any additional methods or properties as needed
}
