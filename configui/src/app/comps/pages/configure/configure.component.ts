import { Component, OnInit } from '@angular/core';
import { ConfigService } from '../../../services/config-service';
import { MessageDlgService } from '../../common/error-dlg/msg-dlg.service';
import { ApiResponse, AppConfigDto, ConfigurationDto } from '../../../model/common.model';
import { CommonModule } from '@angular/common';
import { SetupConstants } from '../../../model/setup-constants';
import { FormsModule } from '@angular/forms';
import { InputTextModule } from 'primeng/inputtext';
import { ButtonModule } from 'primeng/button';
import { Router } from '@angular/router';
import { InputSwitchModule } from 'primeng/inputswitch';
import { DbConnectionConfigDto } from '../../../model/config.model';
import { TooltipModule } from 'primeng/tooltip';
@Component({
  selector: 'app-configure',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    InputTextModule,
    ButtonModule,
    InputSwitchModule,
    TooltipModule
  ],
  templateUrl: './configure.component.html',
  styleUrl: './configure.component.scss'
})
export class ConfigureComponent implements OnInit{
  configurations: AppConfigDto[] = [];
  configDone: boolean = false;

  config: ConfigurationDto = {
    // Initialize with default values
    automatorServer: '',  
    automatorPort: '8081',
    automatorTimeout: "60000",

    eflowServer: '',
    eflowPort: '8081',
    eflowClientName: '',
    eflowClientId: '',
    CBSAPIURL: '',
    PrintQueueAPIURL: '',

    corrBizDbConnStr: '',
    corrTxnDbConnStr: '',
    configDone: false,

    multiPlantEnabled: false  
  }

  bizDbConnected: number = -1;
  txnDbConnected: number = -1;
  eFlowConnected: number = -1;

  connStringHelpText: string = `If you are running on Docker environment, you need to specify the <span style='color:yellow'>port number</span> also.`;

  constructor(public configService: ConfigService, private msgDlg: MessageDlgService, private router: Router) {

  }

  ngOnInit(): void {
      this.getConfigurations();
  }

  setConfigDone() {
    const _config = this.configurations.find(c => c.Key == SetupConstants.CONFIG_DONE);
    if (_config && _config.Value == 'true') { 
      this.configDone = true;
    } else {
      this.configDone = false;
    }
    this.configurations.splice(this.configurations.findIndex(c => c.Key == SetupConstants.CONFIG_DONE), 1);
  }
  

  getConfigurations() {
    this.configService.getConfigurations().subscribe({
      next: (res: ApiResponse<AppConfigDto[]>) => { 
        console.log(res);
        this.configurations = res.Data;
        this.initConfig();
        this.setConfigDone();
      },
      error: (err: any) => {
        if (err.status === 502) {
          this.msgDlg.showErrorMsg('Failed to connect to server. Please check server is running. If you have started the server just now, it may take a while to come up', 'Connection Error');
        } else {
          this.msgDlg.showError(err);
        }
      }
    });
  }

  initConfig() {
    this.configurations.forEach(c => {
      if (c.Key == SetupConstants.AUTOMATOR_URL) {
        this.config.automatorServer = c.Value;
      }
      // if (c.Key == SetupConstants.AUTOMATOR_PORT) {
      //   this.config.automatorPort = c.Value || '8081';
      // }
      if (c.Key == SetupConstants.AUTOMATOR_TIMEOUT) {
        this.config.automatorTimeout = c.Value || '60000';
      }
      if (c.Key == SetupConstants.EFLOW_URL) {
        this.config.eflowServer = c.Value;
      }
      // if (c.Key == SetupConstants.EFLOW_PORT) {
      //   this.config.eflowPort = c.Value || '8081';
      // }
      if (c.Key == SetupConstants.CLIENT_NAME) {
        this.config.eflowClientName = c.Value;
      }
      if (c.Key == SetupConstants.CBS_API_URL) {
        this.config.CBSAPIURL = c.Value;
      }
      if (c.Key == SetupConstants.PRINTQUEUE_API_URL) {
        this.config.PrintQueueAPIURL = c.Value;
      }      
      if (c.Key == SetupConstants.CLIENT_ID) {  
        this.config.eflowClientId = c.Value;
      }
      if (c.Key == SetupConstants.CORR_BIZ_DB_CONN_STR) {
        this.config.corrBizDbConnStr = c.Value || 
        'Server=<db-machine-ip>;Database=<main-db-name>;User Id=<db-user>;Password=<db-pass>;TrustServerCertificate=true;Encrypt=false';
      }
      if (c.Key == SetupConstants.CORR_DB_CONN_STR) {
        this.config.corrTxnDbConnStr = c.Value || 
          'Server=<db-machine-ip>;Database=<txn-db-name>;User Id=<db-user>;Password=<db-pass>;TrustServerCertificate=true;Encrypt=false';
      }
      if (c.Key == SetupConstants.ENABLE_MULTI_PLANT) {  
        this.config.multiPlantEnabled = c.Value == 'true';
      }
      if (c.Key == SetupConstants.CONFIG_DONE) {
        this.config.configDone = c.Value == 'true';
      }
      if (c.Key == SetupConstants.AUTOMATOR_API_KEY) {
        this.config.automatorApiKey = c.Value;
      }
    });
  }

  validateInput() {
    if (this.config.automatorServer == null || this.config.automatorServer == '') {
      this.msgDlg.showErrorMsg('Please enter Automator Server URL', 'Validation Error');
      return false;
    }
    if (this.config.automatorPort == null || this.config.automatorPort == '') {
      this.msgDlg.showErrorMsg('Please enter Automator Port', 'Validation Error');
      return false;
    }
    if (this.config.eflowServer == null || this.config.eflowServer == '') {
      this.msgDlg.showErrorMsg('Please enter eFlow Server URL', 'Validation Error');
      return false;
    }
    if (this.config.eflowPort == null || this.config.eflowPort == '') {
      this.msgDlg.showErrorMsg('Please enter eFlow Port', 'Validation Error');
      return false;
    }
    if (this.config.corrBizDbConnStr == null || this.config.corrBizDbConnStr == '') {
      this.msgDlg.showErrorMsg('Please enter Corr Biz DB Connection String', 'Validation Error');
      return false;
    }
    if (this.config.corrTxnDbConnStr == null || this.config.corrTxnDbConnStr == '') {
      this.msgDlg.showErrorMsg('Please enter Corr Txn DB Connection String', 'Validation Error');
      return false;
    }
    return true;
  }

  saveConfigurations() {
    if (!this.validateInput()) {
      return;
    }
    let configDone = true;
    this.configurations.forEach(c => {
      if (c.Key == SetupConstants.AUTOMATOR_URL && this.config.automatorServer != null) {
        c.Value = this.config.automatorServer;
      }
      if (c.Key == SetupConstants.AUTOMATOR_PORT && this.config.automatorPort != null) {
        c.Value = this.config.automatorPort;
      }
      if (c.Key == SetupConstants.AUTOMATOR_TIMEOUT && this.config.automatorTimeout != null) {
        c.Value = this.config.automatorTimeout;
      }
      if (c.Key == SetupConstants.EFLOW_URL && this.config.eflowServer != null) {
        c.Value = this.config.eflowServer;
      }
      if (c.Key == SetupConstants.EFLOW_PORT  && this.config.eflowPort != null) {
        c.Value = this.config.eflowPort;
      }
      if (c.Key == SetupConstants.CLIENT_NAME && this.config.eflowClientName != null) {
        c.Value = this.config.eflowClientName;
      }
      if (c.Key == SetupConstants.CBS_API_URL && this.config.CBSAPIURL != null) {
        c.Value = this.config.CBSAPIURL;
      }
      if (c.Key == SetupConstants.PRINTQUEUE_API_URL && this.config.PrintQueueAPIURL != null) {
        c.Value = this.config.PrintQueueAPIURL;
      }      

      if (c.Key == SetupConstants.CLIENT_ID && this.config.eflowClientId != null) {  
        c.Value = this.config.eflowClientId;
      }
      if (c.Key == SetupConstants.CORR_BIZ_DB_CONN_STR && this.config.corrBizDbConnStr != null) {
        c.Value = this.config.corrBizDbConnStr;
      }
      if (c.Key == SetupConstants.CORR_DB_CONN_STR && this.config.corrTxnDbConnStr != null) {
        c.Value = this.config.corrTxnDbConnStr;
      }
      if (c.Key == SetupConstants.ENABLE_MULTI_PLANT && this.config.multiPlantEnabled != null) {  
        c.Value = this.config.multiPlantEnabled.toString();
      }
      if (c.Key == SetupConstants.AUTOMATOR_API_KEY && this.config.automatorApiKey != null) {
        c.Value = this.config.automatorApiKey;
      }
    });

    this.configurations.forEach(c => {
      if ((c.Key != "ConfigDone" && c.Key != SetupConstants.CBS_API_URL && c.Key != SetupConstants.PRINTQUEUE_API_URL) && 
          (c.Value == null || c.Value == undefined || c.Value == '')) {
        configDone = false;
      };
    });
    if (configDone) {
      this.configService.saveConfigurations(this.configurations).subscribe({
        next: (res: ApiResponse<boolean>) => {
          this.msgDlg.showSuccess('Configurations saved successfully');
          this.getConfigurations();
        },
        error: (err: any) => {
          this.msgDlg.showError(err);
        }
      });
    } else {
      this.msgDlg.showErrorMsg('Please enter all values for configurations', 'Validation Error');
    }
  }

  viewListeners() {
    this.router.navigate(['listeners']);
  }

  cancel() {

  }

  testConnection(dbType: string) {
    switch(dbType) {
      case 'biz':
        if (this.config.corrBizDbConnStr) {
          const connDto: DbConnectionConfigDto = {
            ConnectionString: this.config.corrBizDbConnStr
          };
          this.configService.testConnection(connDto).subscribe({
            next: (res: ApiResponse<boolean>) => {
              if (res.Data) {
                this.msgDlg.showSuccess('Connection to Corr Biz DB is successful');
                this.bizDbConnected = 1;
              } else {
                this.msgDlg.showErrorMsg('Failed to connect to Corr Biz DB', 'Connection Error');
                this.bizDbConnected = 0;
              }
            },
            error: (err: any) => {
              this.msgDlg.showError(err);
              this.bizDbConnected = 0;
            }
          });
        }
        break;
      case 'txn':
        const connDto: DbConnectionConfigDto = {
          ConnectionString: this.config.corrTxnDbConnStr
        };
        this.configService.testConnection(connDto).subscribe({
          next: (res: ApiResponse<boolean>) => {
            if (res.Data) {
              this.msgDlg.showSuccess('Connection to Corr Txn DB is successful');
              this.txnDbConnected = 1;
            } else {
              this.msgDlg.showErrorMsg('Failed to connect to Corr Txn DB', 'Connection Error');
              this.txnDbConnected = 0;
            }
          },
          error: (err: any) => {
            this.msgDlg.showError(err);
            this.txnDbConnected = 0;
          }
        });
        break;
      default:
        this.msgDlg.showErrorMsg('Invalid DB Type', 'Validation Error');
    }
  }

  testeFlowConnection() {
    const connDto: DbConnectionConfigDto = {
      eFlowUrl: this.config.eflowServer
    };
    this.configService.testeFlowConnection(connDto).subscribe({
      next: (res: ApiResponse<boolean>) => {
        if (res.Data) {
          this.msgDlg.showSuccess('Connection to eFlow is successful');
          this.eFlowConnected = 1;
        } else {
          this.msgDlg.showErrorMsg('Failed to connect to eFlow', 'Connection Error');
          this.eFlowConnected = 0;
        }
      },
      error: (err: any) => {
        this.msgDlg.showError(err);
        this.eFlowConnected = 0;
      }
    });
  }
}
