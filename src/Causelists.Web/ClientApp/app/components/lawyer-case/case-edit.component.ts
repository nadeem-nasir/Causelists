import { Component, OnDestroy, OnInit } from '@angular/core';
import { FormGroup, FormBuilder, Validators, AbstractControl, ValidatorFn, FormArray, ReactiveFormsModule  } from "@angular/forms";
import { ActivatedRoute, Router } from '@angular/router';
import { Observable } from "rxjs/Observable";
import { Subject } from 'rxjs/Subject';
import { Location } from '@angular/common'; 
import 'rxjs/add/operator/map';
import 'rxjs/add/operator/switchMap';
import 'rxjs/add/operator/delay';
import "rxjs/add/operator/takeUntil";

import { ICaseStatus, IClerck, IClient, ICourts, ICase, IClientDepartment } from '../../services/interfaces';
import { CaseStatusService } from '../../services/CaseStatus.service';
import { ClerckService } from '../../services/Clercks.service';
import { ClientService } from '../../services/Clients.service';
import { CaseService } from '../../services/Case.service';
import { CourtsService } from '../../services/Courts.service';

import * as Moment from "moment";
import { Message } from 'primeng/components/common/api';
@Component({
    selector: 'case-edit',
    templateUrl: './case-edit.component.html'
})
export class CaseEditComponent {
    private ngUnsubscribe: Subject<void> = new Subject<void>();
    caseForm: FormGroup;
    errorMessage: string;
    caseStatus: ICaseStatus[];
    clercks: IClerck[];
    courts: ICourts[];
    clients: IClient[];
    caseModel: ICase;
    caseRemainingAmount: number;
    clientDepartments: IClientDepartment[];
    msgs: Message[] = [];
    //private caseInsertOrUpdateFlag: number = 0;
    constructor(private location: Location,
        private fb: FormBuilder,
        private router: Router,
        private caseStatusService: CaseStatusService,
        private clerckService: ClerckService,
        private clientService: ClientService,
        private caseService: CaseService,
        private courtsService: CourtsService,
        private route: ActivatedRoute) {
        /* */
        //Get case status
        this.caseStatusService.getCaseStatus().takeUntil(this.ngUnsubscribe).subscribe(x => {
            this.caseStatus = x;

        }, error => this.errorMessage = <any>error);

        //getClerck
        this.clerckService.getClerck().takeUntil(this.ngUnsubscribe).subscribe(x => {
            this.clercks = x;

        }, error => this.errorMessage = <any>error);

        //get client
        //this.clientService.getClient().takeUntil(this.ngUnsubscribe).subscribe(x => {
        //    this.clients = x;

        //}, error => this.errorMessage = <any>error);


        //Get court 
        //this.courtsService.getCourts().takeUntil(this.ngUnsubscribe).subscribe(x => {
        //    this.courts = x;
        //    //console.log(this.courts);
        //}, error => this.errorMessage = <any>error);

       
    };
    ngOnInit() {
        this.route.queryParams.subscribe(params =>
        {
       this.caseService.getCaseById(Number.parseInt(params['Id']))
                .subscribe(cas => {
                    this.caseModel = cas;
                    //console.log(this.caseModel);                  
                    this.buildForm();        
               });
        });
    }

    buildForm(): void {
        this.caseForm = this.fb.group({
            caseName: [this.caseModel.caseName, [Validators.required, Validators.minLength(3)]],
            caseCourtName: this.caseModel.caseCourtName,
            caseProceeding: this.caseModel.caseProceeding,
            casePreviousDate: this.caseModel.casePreviousDate? Moment(this.caseModel.casePreviousDate).toDate():'',
            caseNextDate: this.caseModel.caseNextDate?Moment(this.caseModel.caseNextDate).toDate():'',
            caseCreationDate: this.caseModel.caseCreationDate?Moment(this.caseModel.caseCreationDate).toDate():'',
            caseDescriptions: this.caseModel.caseDescriptions,
            caseShelfNumber: this.caseModel.caseShelfNumber,
            caseOppositCounselPhone: this.caseModel.caseOppositCounselPhone,
            caseOppositCounselName: this.caseModel.caseOppositCounselName,
            caseIsSensitive: this.caseModel.caseIsSensitive,
            caseReminderDateTime: this.caseModel.caseReminderDateTime ?Moment(this.caseModel.caseReminderDateTime).toDate():'',
            caseStatusId: this.caseModel.caseStatusId,
            caseClientId: [this.caseModel.caseClientId, [Validators.required]],
            caseClerckId: this.caseModel.caseClerckId,
            caseSelectedCourt: [this.caseModel.caseCourt],
            caseSettledAmount: this.caseModel.caseSettledAmount,
            casePaidAmount: this.caseModel.caseSettledAmount - this.caseModel.caseRemainingAmount,
            clientTypeId: this.caseModel.caseClient ? this.caseModel.caseClient.clientTypeId:1 ,
            caseClientDepartmentId: this.caseModel.caseClientDepartmentId,
            caseId: this.caseModel.caseId
        });

        this.caseRemainingAmount = this.caseModel.caseRemainingAmount;
        //this.selectedClientTypeValue = this.caseModel.caseClient.clientTypeId;
        var clientType =  this.caseModel.caseClient ? this.caseModel.caseClient.clientTypeId : 1;
        this.clientService.getClientByTypeId(clientType).takeUntil(this.ngUnsubscribe).subscribe(x => {
            this.clients = x;

        }, error => this.errorMessage = <any>error);


        if (this.caseModel.caseClient != null && this.caseModel.caseClient.clientTypeId== 1)
        {
            this.getClientDepartmentByClientId(null);
        }
    }

    ngOnDestroy() {


        // If subscribed, we must unsubscribe before Angular destroys the component.
        // Failure to do so could create a memory leak.
        this.ngUnsubscribe.next();
        this.ngUnsubscribe.complete();
    }
    save(): void {
        const formModel = this.caseForm.value;
        this.caseModel = this.caseForm.value as ICase;
        this.caseModel.caseRemainingAmount = this.caseRemainingAmount;
        //setCourtName
        if (formModel.caseSelectedCourt != null && typeof (formModel.caseSelectedCourt) === 'object') {
            this.caseModel.caseCourtName = formModel.caseSelectedCourt.courtName;
            this.caseModel.caseCourtId = formModel.caseSelectedCourt.courtId;
            //console.log(this.caseModel);
        }
        else if (formModel.caseSelectedCourt != null && typeof (formModel.caseSelectedCourt) === 'string') {
            this.caseModel.caseCourtName = formModel.caseSelectedCourt;
            this.caseModel.caseCourtId = 0;
            //console.log(this.caseModel);
        }
        else {
            this.caseModel.caseCourtId = 0;
            this.caseModel.caseCourtName = '';
        }//end set courtName

        /* update dates in iso*/
        if (this.caseModel.casePreviousDate) {
            this.caseModel.casePreviousDate = Moment(this.caseModel.casePreviousDate).format("YYYY-MM-DDTHH:mm:ss.SSS[Z]");
        }

        if (this.caseModel.caseNextDate) {
            this.caseModel.caseNextDate = Moment(this.caseModel.caseNextDate).format("YYYY-MM-DDTHH:mm:ss.SSS[Z]");

        }

        if (this.caseModel.caseCreationDate) {
            this.caseModel.caseCreationDate = Moment(this.caseModel.caseCreationDate).format("YYYY-MM-DDTHH:mm:ss.SSS[Z]");
        }
        if (this.caseModel.caseReminderDateTime) {
            this.caseModel.caseReminderDateTime = Moment(this.caseModel.caseReminderDateTime).format("YYYY-MM-DDTHH:mm:ss.SSS[Z]");
        }


        /*end update dates*/
        //save
       
        this.caseService.updateCaseInfo(this.caseModel).takeUntil(this.ngUnsubscribe).subscribe(caseInfo =>
        {
            this.msgs = [];
            this.msgs.push({ severity: 'success', summary: 'Case:', detail: 'Your data has been successfully saved' });
        },
            error =>
            {
            this.errorMessage = <any>error
            this.msgs = [];
            this.msgs.push({ severity: 'error', summary: 'Case:', detail: this.errorMessage });
            });      
    }

    searchCourts(event) {
        //search
        this.courtsService.searchCourts(event.query).takeUntil(this.ngUnsubscribe).subscribe(x => {
            this.courts = x;
            //console.log(this.courts);
        }, error => this.errorMessage = <any>error);
    }

    goBack(): void {
        this.location.back();
    }

    calculateRemaingAmout(event): void {
        var settleAmount = this.caseForm.get('caseSettledAmount').value;
        var paidAmount = this.caseForm.get('casePaidAmount').value;
        if (settleAmount > 0 && paidAmount > 0) {
            this.caseRemainingAmount = settleAmount - paidAmount;
        }
    }

    getClientsByTypeId(event): void {
        var clientTypeId: 0;
        if (event)
        {
            clientTypeId = event;
        }
        else
        {
            clientTypeId = this.caseForm.get('clientTypeId').value;
        }
            
        this.clientDepartments = [];

        this.clientService.getClientByTypeId(clientTypeId).takeUntil(this.ngUnsubscribe).subscribe(x => {
            this.clients = x;
        }, error => this.errorMessage = <any>error);

    }
    getClientDepartmentByClientId(event): void {
        var clientId = this.caseForm.get('caseClientId').value;
        var clientTypeId = this.caseForm.get('clientTypeId').value;
       

        if (clientTypeId == 1) {
            this.clientService.getClientDepartmentByClientId(clientId).takeUntil(this.ngUnsubscribe).subscribe(x =>
            {
                this.clientDepartments = x;
            }, error => this.errorMessage = <any>error);
        }
        else {
            this.clientDepartments = [];
        }
    }

    


    setSelectedClient(optionOne, optionTwo): boolean
    {
        return optionOne == optionTwo;
    }
    setSelectedClerck(optionOne, optionTwo): boolean
    {
        return optionOne == optionTwo;

    }

    setSelectedStatus(optionOne, optionTwo): boolean
    {
        return optionOne == optionTwo;
    }

    setSelectedDepartment(optionOne, optionTwo): boolean
    {
        return optionOne == optionTwo;
    }
}

//if (this.caseInsertOrUpdateFlag <= 0) {
        //    this.caseService.createCase(this.caseModel).takeUntil(this.ngUnsubscribe).subscribe(caseInfo => {
        //        console.log(caseInfo);
        //        console.log(this.caseModel);
        //        this.caseModel = caseInfo;
        //        this.caseInsertOrUpdateFlag = this.caseModel.caseId;
        //    },
        //        error => this.errorMessage = <any>error);
        //} else {
            //update case 
            //this.caseModel.caseId = this.caseInsertOrUpdateFlag;

        //}
// console.log(this.courts.find(x => x.courtId == this.caseModel.caseCourtId));
//console.log(this.caseModel.caseReminderDateTime);
//this.caseReminderDateTime = Moment(this.caseModel.caseReminderDateTime).toDate();