import { ModuleWithProviders } from '@angular/core';
import { Routes, RouterModule } from '@angular/router';
import { AuthGuard } from '../guards/index';
import { CorporateClientsHomeComponent } from '../components/corporate-clients/corporate-clients-home/corporate.clients.home.component';
import { DepartmentCreateComponent } from '../components/corporate-clients/departments/department-create.component';
import { DepartmentEditComponent } from '../components/corporate-clients/departments/department-edit.component';
import { CaselistComponent } from '../components/corporate-clients/cases/case-list.component';


const CorporateClientsRoutes: Routes = [
    {
        path: '',//routes to clients-home
        component: CorporateClientsHomeComponent,
        children: [
            {
                path: '',//routes to clients-home
                component: CorporateClientsHomeComponent,
                //children: [
                //    {
                //        path: 'department-edit',
                //        component: DepartmentEditComponent
                //    }],
            },
            {
                path: 'department-create',
                component: DepartmentCreateComponent
            },
            //{
            //    path: 'department-edit',
            //    component: DepartmentEditComponent
            //},
            {
                path: 'case-list',
                component: CaselistComponent
            }
        ],
    },
    {
        path: 'department-edit',
        component: DepartmentEditComponent
    },   
];
export const CorporateClientsRoutingModule: ModuleWithProviders = RouterModule.forChild(CorporateClientsRoutes);

