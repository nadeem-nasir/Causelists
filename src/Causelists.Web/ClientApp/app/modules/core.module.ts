/*CoreModule  contain  singleton services, single-instance components, and export any third-party modules 
 needed in AppModule */
import { NgModule } from '@angular/core';
import { SharedModule } from '../modules/shared.module';
////services
import { Configuration } from '.././services/app.constants';
import { NewsService } from '.././services/News.service';
import { NewsSubscriptionService } from '.././services/News.Subscription.service';
import { CourtsService } from '../services/Courts.service';
import { CityService } from '../services/City.service';
import { ClerckService } from '../services/Clercks.service';
import { ClientService } from '../services/Clients.service';
import { CaseStatusService } from '../services/CaseStatus.service';
import { ToDoListService } from '../services/ToDoList.service';
import { DashboardService} from '../services/Dashboard.service';
import { CaseService } from '../services/Case.service';
import { CorporateDepartmentService } from '../services/CorporateDepartment.service';
import { CaseHearingHistoryService } from '../services/CaseHearingHistory.service';
import { CaseScheduleService } from '../services/CaseSchedule.service';
import { OrganizationService } from '../services/Organization.service';

import { AuthGuard } from '../guards/index';

@NgModule({
    imports: [
       
    ],
    declarations: [
        //StarComponent
    ],
    providers: [
        NewsService,
        Configuration,
        NewsSubscriptionService,
        AuthGuard,
        CourtsService,
        CityService,
        ClerckService,
        ClientService,
        CaseStatusService,
        CaseService,
        ToDoListService,
        DashboardService,
        CorporateDepartmentService,
        CaseHearingHistoryService,
        CaseScheduleService,
        OrganizationService 
        ],
    exports: [
        //StarComponent,
        //CommonModule,
        SharedModule
    ]
})
export class CoreModule { }
