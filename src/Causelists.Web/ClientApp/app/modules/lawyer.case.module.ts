import { NgModule } from '@angular/core';

//import { SharedModule } from './shared.module';
import { HttpClientModule } from '@angular/common/http';
import { RouterModule } from '@angular/router';
import { DatePipe} from '@angular/common';
import { CoreModule } from './core.module';
//import { BrowserModule } from '@angular/platform-browser';
//import { BrowserAnimationsModule } from '@angular/platform-browser/animations';
//import { NoopAnimationsModule } from '@angular/platform-browser/animations';
import { AppComponent } from '../components/app/app.component';

import { HeaderComponent } from '../components/shared/header/header.component';
import { DailyCauselistsComponent } from '../components/lawyer-case/dailyCauselists.component';
import { LawyerCaselistComponent } from '../components/lawyer-case/lawyer-case-list.component';

import { CaseCreateComponent } from '../components/lawyer-case/case-create.component';
import { CaseEditComponent } from '../components/lawyer-case/case-edit.component';
import { DashboardComponent } from '../components/home/dashboard.component';

import { HomeComponent } from '../components/home/home.component';
import { NewsListComponent } from '../components/news/news-list.component';
import { NewsCreateComponent } from '../components/news/news-create.component';



//guards
import { AuthGuard } from '../guards/index';
import { NewsLetterSubscriptionComponent } from '../components/subscriptions/news-subscription.component';
import { NewsSubscriptionCreateComponent } from '../components/subscriptions/news-subscription-create.component';

import { CourtsListComponent} from '../components/courts/courts.component';
import { CourtCreateComponent} from '../components/courts/court-create.component';

import { CityListComponent} from '../components/city/city-list.component';
import { CityCreateComponent} from '../components/city/city-create.component';

import { ClerckListComponent } from '../components/clercks/clercks-list.component';
import { ClerckCreateComponent } from '../components/clercks/clerck-create.component';

import { ClientCreateComponent} from '../components/clients/client-create.component';
import {ClientListComponent} from '../components/clients/clients-list.component';
import { ClientCreateDepartmentComponent } from '../components/clients/client-create-department.component';
/* primefaces*/
import { CalendarModule } from 'primeng/components/calendar/calendar';
import { FileUploadModule } from 'primeng/components/fileupload/fileupload';
import { MultiSelectModule } from 'primeng/components/multiselect/multiselect';
import { TabViewModule } from 'primeng/components/tabview/tabview';
import { DropdownModule } from 'primeng/components/dropdown/dropdown';
import { RadioButtonModule } from 'primeng/components/radiobutton/radiobutton';
import { AutoCompleteModule } from 'primeng/components/autocomplete/autocomplete';
import { MessagesModule } from 'primeng/components/messages/messages';
import { CheckboxModule } from 'primeng/components/checkbox/checkbox';
import { ProgressBarModule } from 'primeng/components/progressbar/progressbar';
//import { MessageModule } from 'primeng/components/message/message';
//import { TabMenuModule } from 'primeng/components/tabmenu/tabmenu';
//import { MenuItem } from 'primeng/components/common/menuitem';
import { PaginatorModule, Paginator } from 'primeng/components/paginator/paginator';
import { DataTableModule, DataTable } from 'primeng/components/datatable/datatable';
import { DialogModule} from 'primeng/components/dialog/dialog';
/*end primefaces*/
import { CityEditComponent} from '../components/city/city-edit.component';
import { LawyerProfileComponent } from '../components/lawyer-profile/lawyer-profile.component'
import { ClerckEditComponent } from '../components/clercks/clerck-edit.component';
import { ClerckEditPasswordComponent } from '../components/clercks/clerck-edit-password.component';

import { ClientEditComponent } from '../components/clients/client-edit.component';
import { CourtEditComponent } from '../components/courts/court-edit.component';
import { NewsEditComponent } from '../components/news/news-edit.component';
import { NewsSubEditComponent } from '../components/subscriptions/news-subscription-edit.component';

/* TodoList*/
import { ToDoListCreateComponent } from '../components/todo-list/todo-list-create.component';
import { ToDoListComponent } from '../components/todo-list/todo-list.component';
import { ToDoListEditComponent } from '../components/todo-list/todo-list-edit.component';

///* CorporateClientsComponent*/
import { CorporateClientsHeaderComponent } from '../components/corporate-clients/corporate-clients-header/corporate.clients.header.component';

/*end CorporateClientsHeaderComponent*/
//import { dateFormatPipe} from '../components/date/dateFormatPipe';
/*end TodoList*/

/*Change court name  */
import { ChangeCourtNameComponent } from '../components/lawyer-case/change-court-name.component';
import { UpdateCasePaymentComponent } from '../components/lawyer-case/update-case-payment.component';
import { UpdateUserPurchaseComponent } from '../components/purchase/update-user-purchase.component';

/*case history */
import { CaseHistoryComponent } from '../components/lawyer-case/case-history.component';

/*case notes */
import { CaseNotesCreateComponent } from '../components/case-notes/case-notes-create.component';
import { CaseNotesListComponent } from '../components/case-notes/case-notes-list.component';
/*end case notes */
/* Case Schedule */
import { CaseScheduleCreateComponent } from '../components/case-schedule/case-schedule-create.component'
import { CaseScheduleListComponent } from '../components/case-schedule/case-schedule-list.component'

import { OrganizationListComponent } from '../components/organization/organization-list.component'
import { OrganizationCreateComponent } from '../components/organization/organization-create.component'
//Upload case module 
import { CaseUploadComponent } from '../components/lawyer-case/case-upload.component';

import { LawyerRoutingModule } from "./lawyer-routing.module";

@NgModule({
    declarations: [
        AppComponent,
        HeaderComponent,
        CorporateClientsHeaderComponent,
        HomeComponent,
        DailyCauselistsComponent,
        NewsListComponent,
        NewsCreateComponent,
        NewsLetterSubscriptionComponent,
        NewsSubscriptionCreateComponent,
        CourtsListComponent,
        CourtCreateComponent,
        CityListComponent,
        CityCreateComponent,
        ClerckCreateComponent,
        ClerckListComponent,
        ClientListComponent,
        ClientCreateComponent,
        CityCreateComponent,
        LawyerProfileComponent,
        CaseCreateComponent,
        CaseEditComponent,
        DashboardComponent,
        CityEditComponent,
        ClerckEditComponent,
        ClerckEditPasswordComponent,
        ClientEditComponent,
        CourtEditComponent,
        NewsEditComponent,
        NewsSubEditComponent,
        LawyerCaselistComponent,
        ToDoListCreateComponent,
        ToDoListComponent,
        ToDoListEditComponent,
        ChangeCourtNameComponent,
        UpdateCasePaymentComponent,
        UpdateUserPurchaseComponent,
        CaseHistoryComponent,
        CaseNotesCreateComponent,
        CaseNotesListComponent,
        ClientCreateDepartmentComponent,
        CaseScheduleCreateComponent,
        CaseScheduleListComponent,
        CaseUploadComponent,
        OrganizationListComponent,
        OrganizationCreateComponent,
    ],
    providers: [
        DatePipe
    ],
    imports: [
        DataTableModule, PaginatorModule, DialogModule, MessagesModule, CheckboxModule, ProgressBarModule,
        //SharedModule,
        HttpClientModule,
        //NoopAnimationsModule,
        
        //FormsModule,
        CoreModule,
        CalendarModule,
        FileUploadModule,
        MultiSelectModule,
        TabViewModule,
        DropdownModule,
        RadioButtonModule,
        AutoCompleteModule,
        LawyerRoutingModule
        //RouterModule.forRoot([
        //    { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
        //    { path: 'dashboard', component: DashboardComponent},
        //    { path: 'home', component: HomeComponent },
        //    { path: 'dailycauselists', component: DailyCauselistsComponent },
        //    { path: 'lawyer-case-list', component: LawyerCaselistComponent },
        //    { path: 'case-create', component: CaseCreateComponent  },
        //    { path: 'news-list', component: NewsListComponent, canActivate: [AuthGuard] },
        //    { path: 'news-create', component: NewsCreateComponent },
        //    { path: 'news-subscription', component: NewsLetterSubscriptionComponent },
        //    { path: 'news-subscription-create', component: NewsSubscriptionCreateComponent },
        //    { path: 'courts', component: CourtsListComponent },
        //    { path: 'court-create', component: CourtCreateComponent },
        //    { path: 'city-list', component: CityListComponent },
        //    { path: 'city-create', component: CityCreateComponent },
        //    { path: 'clerck-create', component: ClerckCreateComponent },
        //    { path: 'clercks-list', component: ClerckListComponent },
        //    { path: 'client-create', component: ClientCreateComponent },
        //    { path: 'clients-list', component: ClientListComponent },
        //    { path: 'lawyer-profile', component: LawyerProfileComponent },
        //    { path: 'city-edit', component: CityEditComponent },
        //    { path: 'clerck-edit', component: ClerckEditComponent },
        //    { path: 'client-edit', component: ClientEditComponent },
        //    { path: 'court-edit', component: CourtEditComponent },
        //    { path: 'news-edit', component: NewsEditComponent },
        //    { path: 'news-subscription-edit', component: NewsSubEditComponent },


        //    { path: 'todo-create', component: ToDoListCreateComponent },
        //    { path: 'todo-list', component: ToDoListComponent },
        //    { path: 'todo-edit', component: ToDoListEditComponent },
        //    { path: '**', redirectTo: 'home' }
        //])
    ]
})
export class LawyerCasesModule {
}
//https://namitamalik.github.io/Lazy-Loading-with-Angular2-Routing/








 //NewsService,
        //Configuration
//import { Configuration } from './services/app.constants';
////services 
//import { NewsService } from './services/News.service';

//import { CommonModule } from '@angular/common';
//import { FormsModule } from '@angular/forms';
//const routes: Routes = [
//    { path: '', redirectTo: 'home', pathMatch: 'full' },
//    { path: 'home', component: HomeComponent},
//    { path: 'dailycauselists', component: DailyCauselistsComponent },
//    { path: '**', redirectTo: 'home' }
//];

