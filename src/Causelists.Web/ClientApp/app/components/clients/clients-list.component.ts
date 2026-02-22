import { Component, OnInit, OnDestroy, ViewChild } from '@angular/core';
import { IClient } from '../../services/interfaces';
import { ClientService } from '../../services/Clients.service';
import { CaseService } from '../../services/Case.service';
import { PaginatorModule, Paginator } from 'primeng/components/paginator/paginator';
import { DataTableModule, DataTable } from 'primeng/components/datatable/datatable';
import { LazyLoadEvent } from 'primeng/components/common/lazyloadevent';
import "rxjs/add/operator/takeUntil";
import { Subject } from 'rxjs/Subject';
import { Location } from '@angular/common'; 
import { Message } from 'primeng/components/common/api';
@Component({
    selector: 'clients-list',
    templateUrl: './clients-list.component.html',
})
export class ClientListComponent implements OnInit {
    @ViewChild('dataTable') dataTable: DataTable;
    @ViewChild('paginator') paginator: Paginator;
    errorMessage: string;
    client: IClient[] = [];
    selectedClient: IClient;
    private ngUnsubscribe: Subject<void> = new Subject<void>();
    display: boolean = false;
    msgs: Message[] = [];
    constructor(private _clientService: ClientService, private caseService: CaseService, private location: Location) {
        //debugger;
    }
    ngOnInit(): void
    {     
    }

    ngOnDelete(id: any): void
    {
        this._clientService.deleteClient(id).takeUntil(this.ngUnsubscribe).subscribe(client =>
        {
            this.msgs = [];
            this.msgs.push({ severity: 'success', summary: 'Clients:', detail: 'Your data has been successfully deleted' });
            this.client = this.client.filter(item => item.clientId !== id);
        }, error => {
                this.errorMessage = <any>error;
                this.msgs = [];
                this.msgs.push({ severity: 'error', summary: 'Clients:', detail: this.errorMessage });
            });
};
    
ngOnDestroy()
{
        // If subscribed, we must unsubscribe before Angular destroys the component.
        // Failure to do so could create a memory leak.
        this.ngUnsubscribe.next();
        this.ngUnsubscribe.complete();
    }

    loadClientsListLazy(event: LazyLoadEvent) {
        // Index of the new page if event.page not defined.
        let pageIndex = event.first / event.rows + 1;
        setTimeout(() => {
            this._clientService.getClientPageList(pageIndex, event.rows).takeUntil(this.ngUnsubscribe)
                .subscribe(client => {
                    this.client = client;
                    console.log(this.client);
                },
                error => this.errorMessage = <any>error);
        }, 250);
    }

    goBack(): void {
        this.location.back();
    }  

    NotifyCaseStatus(id: any):void
    {
        this.caseService.NotifyCaseStatusByClientId(id).takeUntil(this.ngUnsubscribe).subscribe(client => {
            this.msgs = [];
            this.msgs.push({ severity: 'success', summary: 'Clients:', detail: 'Case status has been sent successfully' });
           
        }, error => {
            this.errorMessage = <any>error;
            this.msgs = [];
            this.msgs.push({ severity: 'error', summary: 'Clients:', detail: this.errorMessage });
        });
    }
}

//http://brianflove.com/2017/07/21/migrating-to-http-client/