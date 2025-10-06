import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { Branding, Company } from '../../../model/access.model';
import { ButtonModule } from 'primeng/button';
import { TranslateService } from '@ngx-translate/core';
import { LangService } from '../../../services/lang.service';
import { Translation } from '../../../model/config.model';
import { MessageDlgService } from '../../common/error-dlg/msg-dlg.service';
import { ConfigureComponent } from "../configure/configure.component";

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [
    ButtonModule,
    ConfigureComponent
],
  templateUrl: './home.component.html',
  styleUrl: './home.component.scss',
  providers: []
})
export class HomeComponent implements OnInit {
  company: Company | undefined;
  branding: Branding | undefined;
  compname: string | undefined;

  // View Binding variables
  // loggedIn: boolean = false;
  constructor(
    private readonly actRoute: ActivatedRoute,
    private readonly ts: TranslateService,
  private readonly ls: LangService,
  private readonly msgService: MessageDlgService) {

  }

  ngOnInit(): void {
  }
}
