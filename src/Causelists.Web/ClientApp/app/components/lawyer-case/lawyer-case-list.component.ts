import { Component, OnDestroy, OnInit, ViewChild } from '@angular/core';
import "rxjs/add/operator/takeUntil";
import { Subject } from 'rxjs/Subject';
import { Location } from '@angular/common';
import { ICauseList, ICase } from '../../services/interfaces';
import { CaseService } from '../../services/Case.service';
import { DataTableModule, DataTable } from 'primeng/components/datatable/datatable';
import { PaginatorModule, Paginator } from 'primeng/components/paginator/paginator';
import { LazyLoadEvent } from 'primeng/components/common/lazyloadevent';
import { ActivatedRoute, Router } from '@angular/router';
import { Message } from 'primeng/components/common/api';

@Component({
    selector: 'lawyer-case-list',
    templateUrl: './lawyer-case-list.component.html'
})
export class LawyerCaselistComponent {
    @ViewChild('dataTable') dataTable: DataTable;
    @ViewChild('paginator') paginator: Paginator;
    errorMessage: string = "";
    caseList: ICase[] = [];
    selectedCase: ICase;
    private ngUnsubscribe: Subject<void> = new Subject<void>();
    //causeList: ICauseList[];
    msgs: Message[] = [];
    constructor(private location: Location, private caseService: CaseService, private router: Router)
    {

        //this.caseService.getCasePageList(1,4).takeUntil(this.ngUnsubscribe)
        //    .subscribe(caselist => {
        //        this.caseList = caselist;
        //        //console.log(this.caseList);
        //    },
        //    error => this.errorMessage = <any>error);  
    }


    ngOnDestroy()
    {
        // If subscribed, we must unsubscribe before Angular destroys the component.
        // Failure to do so could create a memory leak.
        this.ngUnsubscribe.next();
        this.ngUnsubscribe.complete();
    }

    goBack(): void
    {
        this.location.back();
    }

    loadCaseListLazy(event: LazyLoadEvent) {
        // Index of the new page if event.page not defined.
        let pageIndex = event.first / event.rows + 1;
        setTimeout(() => {
            this.caseService.getCasePageList(pageIndex, event.rows).takeUntil(this.ngUnsubscribe)
                .subscribe(caselist => {
                    this.caseList = caselist;
                    
                },
                error => this.errorMessage = <any>error);
        }, 250);
    }
    update(Id: string) {
        this.router.navigate(['case-edit', Id]);
    }

    ngOnDelete(id: any): void {
        this.caseService.deleteCase(id).takeUntil(this.ngUnsubscribe).subscribe(caseinfo => {

            this.caseList = this.caseList.filter(item => item.caseId != id);

            this.msgs = [];
            this.msgs.push({ severity: 'success', summary: 'Courts:', detail: 'Your data has been successfully deleted' });
        }, error => {
            this.errorMessage = <any>error
            this.msgs = [];
            this.msgs.push({ severity: 'error', summary: 'Courts:', detail: this.errorMessage });
        });
    }

    NotifyCaseStatus(id: any): void {
        this.caseService.NotifyCaseStatusByCaseId(id).takeUntil(this.ngUnsubscribe).subscribe(client => {
            this.msgs = [];
            this.msgs.push({ severity: 'success', summary: 'Case:', detail: 'Case status has been sent successfully' });
            
        }, error => {
            this.errorMessage = <any>error;
            this.msgs = [];
            this.msgs.push({ severity: 'error', summary: 'Case:', detail: this.errorMessage });
        });
    }
}

