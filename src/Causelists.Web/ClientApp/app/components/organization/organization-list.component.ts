import { Component, OnInit, OnDestroy, ViewChild } from '@angular/core';
import { IOrganization } from '../../services/interfaces';
import { OrganizationService } from '../../services/Organization.service';
import "rxjs/add/operator/takeUntil";
import { Subject } from 'rxjs/Subject';
import { Location } from '@angular/common';
import { DataTableModule, DataTable } from 'primeng/components/datatable/datatable';
import { PaginatorModule, Paginator } from 'primeng/components/paginator/paginator';
import { LazyLoadEvent } from 'primeng/components/common/lazyloadevent';
import { ButtonModule, DialogModule, Dialog } from 'primeng/primeng';
import { Message } from 'primeng/components/common/api';

@Component({
    selector: 'organization-list',
    templateUrl: './organization-list.component.html',
})
export class OrganizationListComponent implements OnInit {
    @ViewChild('dataTable') dataTable: DataTable;
    @ViewChild('paginator') paginator: Paginator;

    errorMessage: string;
    organization: IOrganization[] = [];
    private ngUnsubscribe: Subject<void> = new Subject<void>();
    display: boolean = false;
    selectedClerck: IOrganization;
    msgs: Message[] = [];
    constructor(private _organizationService: OrganizationService,
        private location: Location)
    {

    }
    ngOnInit(): void {
        this._organizationService.getOrganization().takeUntil(this.ngUnsubscribe)
            .subscribe(organization => {
                this.organization = organization;
                //console.log(this.clerck);
            },
            error => this.errorMessage = <any>error);
    }
    ngOnDelete(id: any): void {
        this._organizationService.deleteOrganization(id)
            .subscribe(clerck => {
                this.msgs = [];
                this.msgs.push({ severity: 'success', summary: 'Organization:', detail: 'Your data has been successfully saved' });
                this.organization = this.organization.filter(item => item.organizationId !== id);
            }, error => {
                this.errorMessage = <any>error;
                this.msgs = [];
                this.msgs.push({ severity: 'error', summary: 'Organization:', detail: this.errorMessage });
            });
    }

    joinOrganization(rowData: IOrganization): void
    {
         this._organizationService.joinOrganization(rowData)
            .subscribe(org => {
                this.msgs = [];
                this.msgs.push({ severity: 'success', summary: 'Organization:', detail: 'Your data has been successfully saved' });
                //this.organization = this.organization.filter(item => item.organizationId !== id);
            }, error => {
                this.errorMessage = <any>error;
                this.msgs = [];
                this.msgs.push({ severity: 'error', summary: 'Organization:', detail: this.errorMessage });
            });
    }

    ngOnDestroy() {
        // If subscribed, we must unsubscribe before Angular destroys the component.
        // Failure to do so could create a memory leak.
        this.ngUnsubscribe.next();
        this.ngUnsubscribe.complete();
    }

    goBack(): void {
        this.location.back();
    }
    
}

//http://brianflove.com/2017/07/21/migrating-to-http-client/