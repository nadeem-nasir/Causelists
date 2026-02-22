import { NgModule } from '@angular/core';
//import { SharedModule } from './shared.module';
import { HttpClientModule } from '@angular/common/http';
import { RouterModule } from '@angular/router';
import { DatePipe } from '@angular/common';
import { CoreModule } from './core.module';
//import { NoopAnimationsModule } from '@angular/platform-browser/animations';
/* primefaces*/
import { CalendarModule } from 'primeng/components/calendar/calendar';
import { FileUploadModule } from 'primeng/components/fileupload/fileupload';
import { MultiSelectModule } from 'primeng/components/multiselect/multiselect';
import { TabViewModule } from 'primeng/components/tabview/tabview';
import { DropdownModule } from 'primeng/components/dropdown/dropdown';
import { RadioButtonModule } from 'primeng/components/radiobutton/radiobutton';
import { AutoCompleteModule } from 'primeng/components/autocomplete/autocomplete';
//import { TabMenuModule } from 'primeng/components/tabmenu/tabmenu';
//import { MenuItem } from 'primeng/components/common/menuitem';
import { PaginatorModule, Paginator } from 'primeng/components/paginator/paginator';
import { DataTableModule, DataTable } from 'primeng/components/datatable/datatable';
import { DialogModule } from 'primeng/components/dialog/dialog';
import { MessagesModule } from 'primeng/components/messages/messages';
/*end primefaces*/

import { CorporateClientsHomeComponent } from '../components/corporate-clients/corporate-clients-home/corporate.clients.home.component';

import { CorporateClientsRoutingModule } from "./corporate-clients-routing.module";
import { DepartmentCreateComponent } from '../components/corporate-clients/departments/department-create.component';
import { DepartmentEditComponent } from '../components/corporate-clients/departments/department-edit.component';
import { CaselistComponent } from '../components/corporate-clients/cases/case-list.component';
@NgModule({
    declarations: [
        CorporateClientsHomeComponent,
        DepartmentCreateComponent,
        DepartmentEditComponent,
        CaselistComponent

    ],
    providers: [
        DatePipe
    ],
    imports:[
        CorporateClientsRoutingModule,
        CoreModule,
        DataTableModule, PaginatorModule, DialogModule, MessagesModule
    ]
})
export class CorporateClientsModule
{

}