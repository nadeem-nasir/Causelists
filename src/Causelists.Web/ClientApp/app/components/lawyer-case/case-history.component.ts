import { Component, OnDestroy, OnInit, ViewChild } from '@angular/core';
import "rxjs/add/operator/takeUntil";
import { Subject } from 'rxjs/Subject';
import { Location } from '@angular/common';
import { ICaseHearingHistory } from '../../services/interfaces';
import { CaseHearingHistoryService } from '../../services/CaseHearingHistory.service';
import { DataTableModule, DataTable } from 'primeng/components/datatable/datatable';
import { PaginatorModule, Paginator } from 'primeng/components/paginator/paginator';
import { LazyLoadEvent } from 'primeng/components/common/lazyloadevent';
import { ActivatedRoute, Router } from '@angular/router';
import { Message } from 'primeng/components/common/api';
import * as Moment from "moment";
@Component({
    selector: 'case-history',
    templateUrl: './case-history.component.html'
})
export class CaseHistoryComponent {
    @ViewChild('dataTable') dataTable: DataTable;
    @ViewChild('paginator') paginator: Paginator;
    msgs: Message[] = [];
    errorMessage: string;
    caseList: ICaseHearingHistory[] = [];
    //selectedCase: ICaseHearingHistory;
    private ngUnsubscribe: Subject<void> = new Subject<void>();
    
    constructor(private location: Location, private caseHearingHistoryService: CaseHearingHistoryService, private router: Router,
        private route: ActivatedRoute)
    {
    }
    ngOnDestroy() {
        // If subscribed, we must unsubscribe before Angular destroys the component.
        // Failure to do so could create a memory leak.
        this.ngUnsubscribe.next();
        this.ngUnsubscribe.complete();
    }

    goBack(): void
    {
        this.location.back();
    }

    ngOnDelete(id: any): void
    {
        this.caseHearingHistoryService.deleteHistory(id).takeUntil(this.ngUnsubscribe)
            .subscribe(dt =>
            {
                this.msgs = [];
                this.msgs.push({ severity: 'success', summary: 'Case History:', detail: 'Your data has been successfully saved' });
                this.caseList = this.caseList.filter(item => item.caseHearingId !== id);
            }, error =>
            {
                this.errorMessage = <any>error;
                this.msgs = [];
                this.msgs.push({ severity: 'error', summary: 'Case History:', detail: this.errorMessage });
            });
    }

    update(rowData: ICaseHearingHistory): void
    {
        //console.log(rowData);
        if (rowData.caseHearingDateFormated)
        {
            rowData.caseHearingDate = Moment(rowData.caseHearingDateFormated).format("YYYY-MM-DDTHH:mm:ss.SSS[Z]");
        }
        this.caseHearingHistoryService.updateHistoryInfo(rowData).takeUntil(this.ngUnsubscribe)
            .subscribe(dt => {
                this.msgs = [];
                this.msgs.push({ severity: 'success', summary: 'Case History:', detail: 'Your data has been successfully saved' });
            }, error => {
                this.errorMessage = <any>error;
                this.msgs = [];
                this.msgs.push({ severity: 'error', summary: 'Case History:', detail: this.errorMessage });
            });      
    }
    loadCaseListLazy(event: LazyLoadEvent)
    {
        // Index of the new page if event.page not defined.
        let pageIndex = event.first / event.rows + 1;
        this.route.queryParams.subscribe(params => {
        setTimeout(() => {
            this.caseHearingHistoryService.gtCaseHistoryPageList(Number.parseInt(params['Id']), pageIndex, event.rows).takeUntil(this.ngUnsubscribe)
                .subscribe(caselist => {
                    caselist.forEach(item =>
                    {
                        item.caseHearingDateFormated = item.caseHearingDate ? Moment(item.caseHearingDate).toDate(): null

                    })
                    this.caseList = caselist;
                },
                error => this.errorMessage = <any>error);
            }, 250);
        });
    }   
}

//const formModel = this.courtEditForm.value;
        //this.courtService.updateCourt(formModel as ICourts).takeUntil(this.ngUnsubscribe).subscribe(court => {
        //    this.msgs = [];
        //    this.msgs.push({ severity: 'success', summary: 'Courts:', detail: 'Your data has been successfully saved' });
        //    //this.court = court;
        //},
        //    error => {
        //        this.errorMessage = <any>error;
        //        this.msgs = [];
        //        this.msgs.push({ severity: 'error', summary: 'Courts:', detail: this.errorMessage });

        //    });