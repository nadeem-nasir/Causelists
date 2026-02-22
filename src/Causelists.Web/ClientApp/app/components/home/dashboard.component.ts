import { Component, OnInit, OnDestroy, ViewChild } from '@angular/core';
import { ICase, ICauseList, IClient, ICaseCount, IClientsWithPendingAmount } from '../../services/interfaces';
import { DashboardService } from '../../services/Dashboard.service';
import { ClientService } from '../../services/Clients.service';
import { PaginatorModule, Paginator } from 'primeng/components/paginator/paginator';
import { DataTableModule, DataTable } from 'primeng/components/datatable/datatable';
import { CalendarModule } from 'primeng/primeng';
import { LazyLoadEvent } from 'primeng/components/common/lazyloadevent';

import "rxjs/add/operator/takeUntil";
import { Subject } from 'rxjs/Subject';
import { Location, DatePipe } from '@angular/common';
import { ButtonModule, DialogModule, Dialog } from 'primeng/primeng';

import { ActivatedRoute, Router } from '@angular/router';
import { ICurrentUserInfo } from '../../services/interfaces';

@Component({
    selector: 'dashboard',
    templateUrl: './dashboard.component.html',
})
export class DashboardComponent implements OnInit {
    @ViewChild('dataTable') dataTable: DataTable;
    @ViewChild('paginator') paginator: Paginator;
    errorMessage: string;
    cases_today: ICase[] = [];
    cases_tomorrow: ICase[] = [];
    cases_oneday: ICase[] = [];
    cases_3day: ICase[] = [];
    client: IClient[] = [];
    private ngUnsubscribe: Subject<void> = new Subject<void>();
    tomorrow: Date = new Date();
    dayaftertomorrow: Date = new Date();
    threedayaftertoday: Date = new Date();
    allCasesCount: ICaseCount;
    thisweekCasesCount: ICaseCount;
    thismonthCasesCount: ICaseCount;
    count: ICaseCount[] = [];
    sensitivelist: ICase[] = [];
    latestlist: ICase[] = [];
    firstDate: string;
    lastDate: string;
    filteredList: ICase[] = [];
    privateClient: number;
    corporateClient: number;
    privateClients: IClient[] = [];
    corporateClients: IClient[] = [];
    newDate: Date;
    sensitiveListCount: number;
    clientsWithPendingAmount: IClientsWithPendingAmount[] = [];
    constructor(private _dashboardService: DashboardService, private _clientService: ClientService, private location: Location, private datePipe: DatePipe,
        private router: Router) {
        this.newDate = new Date();
     /*   var currentUserInfo = JSON.parse(localStorage.getItem('currentUserInfo')) as ICurrentUserInfo;
        currentUserInfo.isCurrentUserCorporateClient ? this.router.navigate(['/clients-home']):"";
       */ 
        this.privateClient = 2;
        this.corporateClient = 1;

        /* 
        CorporateClient = 1
        PrivateClients = 2
        */
    }
 
    ngOnInit(): void {
        var currentUserInfo = JSON.parse(localStorage.getItem('currentUserInfo')) as ICurrentUserInfo;
        if (currentUserInfo.isCurrentUserCorporateClient)//This check will stop loading cases on dashboard of corporateclient
            this.router.navigate(['/clients-home']);
        else {
            this._dashboardService.getCasesCount().takeUntil(this.ngUnsubscribe) //weekly, monthly, total
                .subscribe(countlist => {
                    this.count = countlist;
                },
                error => this.errorMessage = <any>error);

            this._dashboardService.getCase(this.transformDate(new Date())).takeUntil(this.ngUnsubscribe) // today's cases
                .subscribe(clist => {
                    this.cases_today = clist;
                },
                error => this.errorMessage = <any>error);

            this.tomorrow.setDate(this.tomorrow.getDate() + 1);
            this._dashboardService.getCase(this.transformDate(this.tomorrow)).takeUntil(this.ngUnsubscribe) // tomorrow's cases
                .subscribe(clist => {
                    this.cases_tomorrow = clist;
                },
                error => this.errorMessage = <any>error);

            this.dayaftertomorrow.setDate(this.dayaftertomorrow.getDate() + 2); //day after tomorrow
            this._dashboardService.getCase(this.transformDate(this.dayaftertomorrow)).takeUntil(this.ngUnsubscribe)
                .subscribe(clist => {
                    this.cases_oneday = clist;
                },
                error => this.errorMessage = <any>error);

            this.threedayaftertoday.setDate(this.threedayaftertoday.getDate() + 3); //three day after today cases
            this._dashboardService.getCase(this.transformDate(this.threedayaftertoday)).takeUntil(this.ngUnsubscribe)
                .subscribe(clist => {
                    this.cases_3day = clist;
                },
                error => this.errorMessage = <any>error);

            this._dashboardService.getCaseSensitive().takeUntil(this.ngUnsubscribe).subscribe(caselist => {
                this.sensitivelist = caselist;
                this.sensitiveListCount = caselist.length;
            });
            this._dashboardService.getCaseLatest().takeUntil(this.ngUnsubscribe).subscribe(caselist => this.latestlist = caselist);


            this._dashboardService.getClients(this.privateClient).takeUntil(this.ngUnsubscribe)
                .subscribe(client => {
                    this.privateClients = client;
                },
                error => this.errorMessage = <any>error);
            this._dashboardService.getClients(this.corporateClient).takeUntil(this.ngUnsubscribe)
                .subscribe(client => {
                    this.corporateClients = client;
                },
                error => this.errorMessage = <any>error);

            this._dashboardService.getClientsWithPendingAmount().takeUntil(this.ngUnsubscribe)
                .subscribe(client => {
                    this.clientsWithPendingAmount = client;
                },
                error => this.errorMessage = <any>error);
        }
    }    
    getCaseFilter(selectedDate: string, pageNumber: number, pageSize: number): void {
        this.filteredList = [];
        this.firstDate = this.transformDate(selectedDate);
        this._dashboardService.getCaseFilter(this.firstDate, pageNumber.toString(), pageSize.toString()).takeUntil(this.ngUnsubscribe).subscribe(clist => {
            this.filteredList = clist;
        }
            , error => this.errorMessage = <any>error);
    }
    loadCasesListLazy(event: LazyLoadEvent) {
        // Index of the new page if event.page not defined.
        let pageIndex = event.first / event.rows + 1;
        setTimeout(() => {
            this._dashboardService.getCaseFilter(this.firstDate,pageIndex.toString(), event.rows.toString()).takeUntil(this.ngUnsubscribe)
                .subscribe(clist => {
                    this.filteredList = clist;
                },
                error => this.errorMessage = <any>error);
        }, 250);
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
 
    transformDate(date): string {
        return this.datePipe.transform(date, 'yyyy-MM-dd');

    }

}