import { Component, OnDestroy, OnInit, ViewChild } from '@angular/core';
import { FormGroup, FormBuilder, Validators, AbstractControl, ValidatorFn, FormArray } from "@angular/forms";
import "rxjs/add/operator/takeUntil";
import { Subject } from 'rxjs/Subject';
import { Location } from '@angular/common';
import { ICase, ICourts, ICaseChangeCourt } from '../../services/interfaces';
import { CaseService } from '../../services/Case.service';
import { CourtsService } from '../../services/Courts.service';

import { DataTableModule, DataTable } from 'primeng/components/datatable/datatable';
import { PaginatorModule, Paginator } from 'primeng/components/paginator/paginator';
import { LazyLoadEvent } from 'primeng/components/common/lazyloadevent';
import { Message } from 'primeng/components/common/api';

@Component({
    selector: 'change-court-name',
    templateUrl: './change-court-name.component.html'
})
export class ChangeCourtNameComponent {
    @ViewChild('dataTable') dataTable: DataTable;
    @ViewChild('paginator') paginator: Paginator;
    errorMessage: string = "";
    caseList: ICase[] = [];
    selectedCaseList: ICase[] = [];
    courts: ICourts[];
    changeCaseCourtModel: ICaseChangeCourt;
    private ngUnsubscribe: Subject<void> = new Subject<void>();
    changeCourtNameForm: FormGroup;
    msgs: Message[] = [];
    constructor(private location: Location, private caseService: CaseService,
        private fb: FormBuilder,
        private courtsService: CourtsService)
    {

        
    }

     ngOnInit() {
         this.changeCourtNameForm = this.fb.group({
             currentSelectedCourt: ['', [Validators.required, Validators.minLength(3)]],
             newSelectedCourt: ['', [Validators.required, Validators.minLength(3)]],
             //selectedCaseList: ['', [Validators.required]],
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

    searchCourts(event) {
        //search
        this.courtsService.searchCourts(event.query).takeUntil(this.ngUnsubscribe).subscribe(x => {
            this.courts = x;
            //console.log(this.courts);
        }, error => this.errorMessage = <any>error);
    }

    getCaseByCourtId(event)
    {
       
        this.caseService.getCaseByCourtId(event.courtId).takeUntil(this.ngUnsubscribe)
            .subscribe(caselist => {
                this.caseList = caselist;                
            },
            error => this.errorMessage = <any>error);  
    }

    save(): void
    {          
        this.changeCaseCourtModel = this.changeCourtNameForm.value as ICaseChangeCourt;
        this.changeCaseCourtModel.selectedCaseList = this.selectedCaseList;   
        this.caseService.changeCaseCourt(this.changeCaseCourtModel).takeUntil(this.ngUnsubscribe)
            .subscribe(caselist =>
            {            
                this.msgs = [];
                this.msgs.push({ severity: 'success', summary: 'Court:', detail: 'Your data has been successfully saved' });
            },
            error => {
            this.errorMessage = <any>error
            this.msgs = [];
            this.msgs.push({ severity: 'error', summary: 'Case:', detail: this.errorMessage });
            });  
    }
}

//console.log(this.selectedCaseList);
//const formModel = this.changeCourtNameForm.value;
    //loadCaseListLazy(event: LazyLoadEvent) {
    //    // Index of the new page if event.page not defined.
    //    let pageIndex = event.first / event.rows + 1;
    //    setTimeout(() => {
    //        this.caseService.getCasePageList(pageIndex, event.rows).takeUntil(this.ngUnsubscribe)
    //            .subscribe(caselist => {
    //                this.caseList = caselist;
    //            },
    //            error => this.errorMessage = <any>error);
    //    }, 250);
    //}

//courtId
//this.changeCaseCourtModel.currentSelectedCourt = formModel.currentSelectedCourt;

        //this.changeCaseCourtModel.newSelectedCourt = formModel.newSelectedCourt;

        //console.log(this.changeCaseCourtModel);


