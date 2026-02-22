import { Component, OnDestroy, OnInit, ViewChild } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import "rxjs/add/operator/takeUntil";
import { Subject } from 'rxjs/Subject';
import { Location } from '@angular/common'; 
import { ICauseList } from '../../services/interfaces';

import { DataTableModule, DataTable } from 'primeng/components/datatable/datatable';
import { PaginatorModule, Paginator } from 'primeng/components/paginator/paginator';
import { LazyLoadEvent } from 'primeng/components/common/lazyloadevent';

import { CaseService } from '../../services/Case.service';

import * as Moment from "moment";
import { Message } from 'primeng/components/common/api';


@Component({
    selector: 'dailycauselists',
    templateUrl: './dailyCauselists.component.html'
})
export class DailyCauselistsComponent
{
    @ViewChild('dataTable') dataTable: DataTable;
    @ViewChild('paginator') paginator: Paginator;

    private ngUnsubscribe: Subject<void> = new Subject<void>();
    causeList: ICauseList[] = [];
    errorMessage: string;
    msgs: Message[] = [];
    selectedCase: ICauseList;
    constructor(private location: Location, private caseService: CaseService, private route: ActivatedRoute)
    {
       
        this.route.queryParams.subscribe(params =>
        {

            console.log(Number.parseInt(params['Id']));

            if (Number.parseInt(params['Id']) == 1) {
                caseService.getCauseList()
                    .subscribe(causelist => {
                        this.causeList = causelist;
                    },
                        error => this.errorMessage = <any>error);

            } else if (Number.parseInt(params['Id']) == 2) {

                caseService.getPendingCaseList()
                    .subscribe(causelist => {
                        this.causeList = causelist;
                    },
                        error => this.errorMessage = <any>error);
            }
        });
    }



    ngOnDestroy() {
        // If subscribed, we must unsubscribe before Angular destroys the component.
        // Failure to do so could create a memory leak.
        this.ngUnsubscribe.next();
        this.ngUnsubscribe.complete();
    }

    updateProceedingAndNextDate(rowData: ICauseList):void
    {      
        const formModel = rowData as ICauseList;      
        this.caseService.updateProceedingAndNextDate(formModel).takeUntil(this.ngUnsubscribe).subscribe(causelist =>
        {
            this.msgs = [];
            this.msgs.push({ severity: 'success', summary: 'Cause list:', detail: 'Your data has been successfully saved' });
            //console.log(causelist);
            this.causeList = this.causeList.filter(item => item !== rowData);
        },
            error => {
                this.errorMessage = <any>error;
                this.msgs = [];
                this.msgs.push({ severity: 'error', summary: 'Cause list:', detail: this.errorMessage });
            });;
    }

    markCaseASClose(rowData: ICauseList): void
    {
        const formModel = rowData as ICauseList;  

        this.caseService.markCaseASClose(formModel).takeUntil(this.ngUnsubscribe).subscribe(causelist =>
        {
            this.msgs = [];
            this.msgs.push({ severity: 'success', summary: 'Cause list:', detail: 'Your data has been successfully saved' });
            //console.log(causelist);
            this.causeList = this.causeList.filter(item => item !== rowData);
        },
            error => {

                this.errorMessage = <any>error;
                this.msgs = [];
                this.msgs.push({ severity: 'error', summary: 'Cause list:', detail: this.errorMessage });
                console.log(this.errorMessage);
            });;   
    }

    goBack(): void {
        this.location.back();
    }
}



/* 
 let index = this.findSelectedCarIndex();
        this.cars = this.cars.filter((val,i) => i!=index);
        this.car = null;
        this.displayDialog = false;
*/



 //console.log(Moment(rowData.caseNewNextDate).format("YYYY-MM-DDTHH:mm:ss.SSS[Z]"));
        //formModel.caseNewNextDate = Moment(rowData.caseNewNextDate).format("YYYY-MM-DDTHH:mm:ss.SSS[Z]");
 //console.log(Moment(rowData.caseNewNextDate).format("YYYY-MM-DDTHH:mm:ss.SSS[Z]"));
        //formModel.caseNewNextDate = Moment(rowData.caseNewNextDate).format("YYYY-MM-DDTHH:mm:ss.SSS[Z]");
 //todo: check date format
        //console.log(rowData.caseNewNextDate.toLocaleDateString());
        //console.log(rowData.caseNewNextDate);
        //console.log(rowData.caseNewNextDate);     
        //rowData.caseNewNextDate = rowData.caseNewNextDate;

