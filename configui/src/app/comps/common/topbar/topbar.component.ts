import { AfterViewInit, Component, EventEmitter, Input, OnInit, Output } from '@angular/core';
import { AppUserData, Branding, Company } from '../../../model/access.model';
import { AvatarModule } from 'primeng/avatar';
import { MenuItem } from 'primeng/api';
import { MenuModule } from 'primeng/menu';
import { ButtonModule } from 'primeng/button';
import { Router } from '@angular/router';

@Component({
  selector: 'app-topbar',
  standalone: true,
  imports: [
    AvatarModule, 
    MenuModule,
    ButtonModule
  ],
  templateUrl: './topbar.component.html',
  styleUrl: './topbar.component.scss'
})
export class TopbarComponent implements OnInit, AfterViewInit {
  branding: Branding | undefined;
  company: Company | undefined;
  user: AppUserData | undefined;
  // View Binding Variables
  title: string | undefined;
  avatarLabel: string = 'U';
  items: MenuItem[] | undefined;
  mainMenu: MenuItem[] | undefined;

  @Input('branding') set _branding (b: Branding | undefined) {
    this.branding = b;
  }
  @Input('company') set _company (c: Company | undefined) {
    this.company = c;
    this.title = this.getTitleText();
  }
  @Input('user') set _user(u: AppUserData | undefined) {
    this.user = u;
    if (this.user) {
      this.avatarLabel = this.user.userName.substring(0, 1).toUpperCase();
    }
    this.initMainMenu();
  }

  @Output('logout') logout = new EventEmitter<void>();
  @Output('signin') signin = new EventEmitter<void>();
  @Output('showMenu') showMenu = new EventEmitter<void>();

  constructor(private router: Router) {
    this.initMenuItems();
  }
  ngAfterViewInit(): void {
  }

  initMainMenu() {
    this.mainMenu = [
      {
        label: "Pages",
        items: [
          {
            label: 'Export Listeners',
            icon: 'fa-solid fa-database',
            command: () => {
              this.router.navigate(['listeners']);
            }
          },
          {
            label: 'Import Listeners',
            icon: 'fa-solid fa-database',
            command: () => {
              this.router.navigate(['import-listeners']);
            }
          },
          {
              label: 'Settings',
              icon: 'fa-solid fa-screwdriver-wrench',
              command: () => {
                this.router.navigate(['settings']);
              }
          },
          {
            label: 'Configurations',
            icon: 'fa-solid fa-gear',
            command: () => {
              this.router.navigate(['']);
            }
          },
          {
            label: 'Targets',
            icon: 'fa-solid fa-crosshairs-simple',
            command: () => {
              this.router.navigate(['targets']);
            }
          },
          {
            label: 'Logs',
            icon: 'fa-solid fa-files',
            command: () => {
              this.router.navigate(['logfiles']);
            }
          }
        ]
      }
    ]
  }

  initMenuItems() {
    if (this.user) {
      this.items = [
        {
            label: this.user?.userName,
            items: [
                {
                    label: 'My Profile',
                    icon: 'pi pi-user',
                    command: () => {

                    }
                },
                {
                    label: 'Logout',
                    icon: 'pi pi-sign-out',
                    command: () => {
                      this.logout.emit();
                    }
                }
            ]
        }
      ];
    } else {
      this.items = [
        {
            label: 'Please Signin',
            items: [
                {
                    label: 'Signin',
                    icon: 'pi pi-sign-in',
                    command: () => {
                      this.signin.emit();
                    }
                }
            ]
        }
      ];
    }
  }

  ngOnInit(): void {
    
  }

  getTitleText() {
    return "Corr Integration Configurations"
  }

  showLargeMenu() {
    this.showMenu.emit();
  }

  showSettings() {
    this.router.navigate(['settings']);
  }
}
