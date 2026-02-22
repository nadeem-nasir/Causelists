import { NgModule } from '@angular/core';
import { Routes, RouterModule } from '@angular/router';
import { CorporateClientsHomeComponent } from '../components/corporate-clients/corporate-clients-home/corporate.clients.home.component';
import { DepartmentCreateComponent } from '../components/corporate-clients/departments/department-create.component';
import { CaselistComponent } from '../components/corporate-clients/cases/case-list.component';
@NgModule({
    //declarations: [CorporateClientsHomeComponent],
    imports: [
        RouterModule.forRoot([
            { path: '', redirectTo: '/dashboard', pathMatch: 'full' },
            //{ path: 'clients-home', component: CorporateClientsHomeComponent },
            //{ path: 'dashboard', loadChildren: './lawyer.case.module#LawyerCasesModule' },
            { path: 'clients-home', loadChildren: './corporate.clients.module#CorporateClientsModule' },
            { path: 'department-create', component:DepartmentCreateComponent },
            { path: 'case-list', component: CaselistComponent}
        ])
    ], 
    exports: [
        RouterModule
    ]
})
export class AppRoutingModule
{

}
  