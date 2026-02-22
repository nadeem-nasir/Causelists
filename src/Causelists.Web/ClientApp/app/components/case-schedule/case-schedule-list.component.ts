import { Component, OnInit, OnDestroy, ViewChild } from '@angular/core';
import { IClient, ICaseSchedule } from '../../services/interfaces';
import { ClientService } from '../../services/Clients.service';
import { CaseScheduleService} from '../../services/CaseSchedule.service'
import { PaginatorModule, Paginator } from 'primeng/components/paginator/paginator';
import { DataTableModule, DataTable } from 'primeng/components/datatable/datatable';
import { LazyLoadEvent } from 'primeng/components/common/lazyloadevent';
import { ActivatedRoute, Router } from '@angular/router';
import "rxjs/add/operator/takeUntil";
import { Subject } from 'rxjs/Subject';
import { Location } from '@angular/common';
//import { ButtonModule, DialogModule, Dialog } from 'primeng/primeng';
import { Message } from 'primeng/components/common/api';
@Component({
    selector: 'case-schedule-list',
    templateUrl: './case-schedule-list.component.html',
})
export class CaseScheduleListComponent implements OnInit {
    @ViewChild('dataTable') dataTable: DataTable;
    @ViewChild('paginator') paginator: Paginator;
    errorMessage: string;
    client: IClient[] = [];
    selectedSchedule: IClient;
    caseScheduleList: ICaseSchedule[] = [];
    private ngUnsubscribe: Subject<void> = new Subject<void>();
    display: boolean = false;
    msgs: Message[] = [];
    constructor(private route: ActivatedRoute , private _clientService: ClientService, private _caseScheduleService: CaseScheduleService, private location: Location)
    {
        //debugger;
    }
    ngOnInit(): void {
        // this.dataTable.reset();
        this.route.queryParams.subscribe(params =>
        {
            this._caseScheduleService.getCaseScheduleByClientId(Number.parseInt(params['Id'])).takeUntil(this.ngUnsubscribe)
            .subscribe(schedule =>
            {
                this.caseScheduleList = schedule;
                //console.log(this.caseScheduleList);
            },
                error => this.errorMessage = <any>error);
        });
    }
    
    ngOnDelete(id: any): void
    {
        this._caseScheduleService.deleteCaseSchedule(id)
            .subscribe(schedule =>
            {
                this.caseScheduleList = this.caseScheduleList.filter(item => item.caseScheduleId !== id);
                this.msgs = [];
                this.msgs.push({ severity: 'success', summary: 'Client:', detail: 'Your data has been successfully saved' });
            }, error =>
            {
                 this.errorMessage = <any>error;
                this.msgs = [];
                this.msgs.push({ severity: 'error', summary: 'Client:', detail: this.errorMessage });
            });
    }
    ngOnDestroy()
    {
        // If subscribed, we must unsubscribe before Angular destroys the component.
        // Failure to do so could create a memory leak.
        this.ngUnsubscribe.next();
        this.ngUnsubscribe.complete();
    }
    goBack(): void {
        this.location.back();
    }
}


//loadClientsListLazy(event: LazyLoadEvent) {
    //    // Index of the new page if event.page not defined.
    //    let pageIndex = event.first / event.rows + 1;
    //    setTimeout(() => {
    //        this._clientService.getClientPageList(pageIndex, event.rows).takeUntil(this.ngUnsubscribe)
    //            .subscribe(client => {
    //                this.client = client;
    //            },
    //            error => this.errorMessage = <any>error);
    //    }, 250);
    //}