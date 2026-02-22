import { Component, OnDestroy, OnInit, ViewChild } from '@angular/core';
import { FormGroup, FormBuilder, Validators, AbstractControl, ValidatorFn, FormArray } from "@angular/forms";
import "rxjs/add/operator/takeUntil";
import { Subject } from 'rxjs/Subject';
import { Location } from '@angular/common';
import { IClientsWithPendingAmount  } from '../../services/interfaces';
import { CaseService } from '../../services/Case.service';
import { CourtsService } from '../../services/Courts.service';
import { DataTableModule, DataTable } from 'primeng/components/datatable/datatable';
import { PaginatorModule, Paginator } from 'primeng/components/paginator/paginator';
import { LazyLoadEvent } from 'primeng/components/common/lazyloadevent';
import { Message } from 'primeng/components/common/api';
@Component({
    selector: 'update-case-payment',
    templateUrl: './update-case-payment.component.html'
})

export class UpdateCasePaymentComponent
{
    @ViewChild('dataTable') dataTable: DataTable;
    @ViewChild('paginator') paginator: Paginator;
    errorMessage: string = "";
    clientsList: IClientsWithPendingAmount[] = [];
    msgs: Message[] = [];

    
    private ngUnsubscribe: Subject<void> = new Subject<void>();
    changeCourtNameForm: FormGroup;

    constructor(private location: Location, private caseService: CaseService,
        private fb: FormBuilder)
    {
        caseService.getClientsWithPendingAmount()
            .subscribe(clientsList => {
                this.clientsList = clientsList;
            },
            error => this.errorMessage = <any>error);
    }

    ngOnInit()
    {
        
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

    updatecaseRemainingAmount(rowData: IClientsWithPendingAmount): void
    {
        this.caseService.UpdateCaseWithPendingAmount(rowData).takeUntil(this.ngUnsubscribe).subscribe(causelist =>
        {
            this.msgs = [];
            this.msgs.push({ severity: 'success', summary: 'Case payments:', detail: 'Your data has been successfully saved' });
        },
            error => {
                this.errorMessage = <any>error
                this.msgs = [];
                this.msgs.push({ severity: 'error', summary: 'Case:', detail: this.errorMessage });
            });;
    }
}

    //searchCourts(event) {
    //    //search
    //    this.courtsService.searchCourts(event.query).takeUntil(this.ngUnsubscribe).subscribe(x => {
    //        this.courts = x;
    //        //console.log(this.courts);
    //    }, error => this.errorMessage = <any>error);
    //}

    //getCaseByCourtId(event) {
    //    console.log(event);

    //    this.caseService.getCaseByCourtId(event.courtId).takeUntil(this.ngUnsubscribe)
    //        .subscribe(caselist => {
    //            this.caseList = caselist;
    //            //console.log(this.caseList);
    //        },
    //        error => this.errorMessage = <any>error);
    //}

    //save(): void {
    //    this.changeCaseCourtModel = this.changeCourtNameForm.value as ICaseChangeCourt;
    //    this.changeCaseCourtModel.selectedCaseList = this.selectedCaseList;
    //    //console.log(this.changeCaseCourtModel);

    //    this.caseService.changeCaseCourt(this.changeCaseCourtModel).takeUntil(this.ngUnsubscribe)
    //        .subscribe(caselist => {

    //            console.log(caselist);
    //        },
    //        error => this.errorMessage = <any>error);
    //}





