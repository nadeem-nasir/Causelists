import { Component, OnDestroy, OnInit } from '@angular/core';
import { FormGroup, FormBuilder, Validators, AbstractControl, ValidatorFn, FormArray  } from "@angular/forms";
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
    selector: 'case-create',
    templateUrl: './case-create.component.html'
})
export class CaseCreateComponent
{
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

   private caseInsertOrUpdateFlag: number = 0;
    constructor(private location: Location,
        private fb: FormBuilder,
        private router: Router,
        private caseStatusService: CaseStatusService,
        private clerckService: ClerckService,
        private clientService: ClientService,
        private caseService: CaseService,
        private courtsService: CourtsService)
    {
        /* */
        //Get case status
        this.caseStatusService.getCaseStatus().takeUntil(this.ngUnsubscribe).subscribe(x =>
        {
            this.caseStatus = x;
           
        }, error => this.errorMessage = <any>error);

        //getClerck
        this.clerckService.getClerck().takeUntil(this.ngUnsubscribe).subscribe(x => {
            this.clercks = x;
           
        }, error => this.errorMessage = <any>error);

      
        //Get court 
        //this.courtsService.getCourts().takeUntil(this.ngUnsubscribe).subscribe(x => {
        //    this.courts = x;
        //}, error => this.errorMessage = <any>error);
    };
    
    ngOnInit()
    {

        this.caseForm = this.fb.group({
            caseName: ['', [Validators.required, Validators.minLength(3)]],
            caseCourtName: '',
            caseProceeding: '',
            casePreviousDate: '',
            caseNextDate: '',
            caseCreationDate: '',
            caseDescriptions: '',          
            caseShelfNumber: '',
            caseOppositCounselPhone: '',
            caseOppositCounselName: '',
            caseIsSensitive: 0,
            caseReminderDateTime: '',
            caseStatusId: 0,
            caseClientId: ['', [Validators.required]],
            caseClerckId: 0,
            caseSelectedCourt: [''],
            caseSettledAmount: 0,
            casePaidAmount: 0, 
            clientTypeId: 2,
            caseClientDepartmentId:0
        });
        //get client
        this.clientService.getClientByTypeId(2).takeUntil(this.ngUnsubscribe).subscribe(x =>
        {
            this.clients = x;

        }, error => this.errorMessage = <any>error);

    }
    ngOnDestroy()
    {
        

        // If subscribed, we must unsubscribe before Angular destroys the component.
        // Failure to do so could create a memory leak.
        this.ngUnsubscribe.next();
        this.ngUnsubscribe.complete();
    }
    save(): void
    {      
        const formModel = this.caseForm.value;
        this.caseModel = this.caseForm.value as ICase;
        this.caseModel.caseRemainingAmount = this.caseRemainingAmount;

        //setCourtName
        if (formModel.caseSelectedCourt != null && typeof (formModel.caseSelectedCourt) === 'object')
        {
            this.caseModel.caseCourtName = formModel.caseSelectedCourt.courtName;
            this.caseModel.caseCourtId = formModel.caseSelectedCourt.courtId;
            //console.log(this.caseModel);
        }
        else if (formModel.caseSelectedCourt != null && typeof (formModel.caseSelectedCourt) === 'string')
        {
            this.caseModel.caseCourtName = formModel.caseSelectedCourt;
            this.caseModel.caseCourtId = 0;
            //console.log(this.caseModel);
        }
        else
        {
            this.caseModel.caseCourtId = 0;
            this.caseModel.caseCourtName = '';
        }//end set courtName

        /* update dates in iso*/
        if (this.caseModel.casePreviousDate)
        {
            this.caseModel.casePreviousDate = Moment(this.caseModel.casePreviousDate).format("YYYY-MM-DDTHH:mm:ss.SSS[Z]");
        }

        if (this.caseModel.caseNextDate)
        {
            this.caseModel.caseNextDate = Moment(this.caseModel.caseNextDate).format("YYYY-MM-DDTHH:mm:ss.SSS[Z]");

        }

        if (this.caseModel.caseCreationDate)
        {
            this.caseModel.caseCreationDate = Moment(this.caseModel.caseCreationDate).format("YYYY-MM-DDTHH:mm:ss.SSS[Z]");
        }
        if (this.caseModel.caseReminderDateTime)
        {
            this.caseModel.caseReminderDateTime = Moment(this.caseModel.caseReminderDateTime).format("YYYY-MM-DDTHH:mm:ss.SSS[Z]");
        }

        if (+this.caseModel.caseIsSensitive > 0)
        {
            this.caseModel.caseIsSensitive = true;
        }
        else
        {
            this.caseModel.caseIsSensitive = false;

        }
        this.caseModel.caseIsSensitive =  this.caseModel.caseIsSensitive;
        //console.log(this.caseModel);

        /*end update dates*/
        //save
        if (this.caseInsertOrUpdateFlag <= 0)
        {
            this.caseService.createCase(this.caseModel).takeUntil(this.ngUnsubscribe).subscribe(caseInfo =>
            {             
                 this.caseModel = caseInfo;
                 this.caseInsertOrUpdateFlag = this.caseModel.caseId;
                 this.msgs = [];
                 this.msgs.push({ severity: 'success', summary: 'Courts:', detail: 'Your data has been successfully saved' });
            },
                error => {
                this.errorMessage = <any>error
                this.msgs = [];
                this.msgs.push({ severity: 'error', summary: 'Case:', detail: this.errorMessage });
                });
        } else
        {
            //update case 
            this.caseModel.caseId = this.caseInsertOrUpdateFlag;
            this.caseService.updateCaseInfo(this.caseModel).takeUntil(this.ngUnsubscribe).subscribe(caseInfo =>
            {
                this.msgs = [];
                this.msgs.push({ severity: 'success', summary: 'Courts:', detail: 'Your data has been successfully saved' });
                
            },
                error =>
                {
                this.errorMessage = <any>error
                this.msgs = [];
                this.msgs.push({ severity: 'error', summary: 'Case:', detail: this.errorMessage });
                });
        }
    }

    searchCourts(event)
    {
        //search
        this.courtsService.searchCourts(event.query).takeUntil(this.ngUnsubscribe).subscribe(x =>
        {
            this.courts = x;
            //console.log(this.courts);
        }, error => this.errorMessage = <any>error);
    }

    goBack(): void
    {
        this.location.back();
    }

    calculateRemaingAmout(event):void
    {
       var settleAmount =  this.caseForm.get('caseSettledAmount').value;
       var paidAmount = this.caseForm.get('casePaidAmount').value;
       if (settleAmount > 0 && paidAmount > 0)
       {
           this.caseRemainingAmount = settleAmount - paidAmount;
       }
    }

    getClientsByTypeId(clientTypeId:number): void
    {
        
        //var clientTypeId = this.caseForm.get('clientTypeId').value;
        this.clientDepartments = [];
       

        this.clientService.getClientByTypeId(clientTypeId ).takeUntil(this.ngUnsubscribe).subscribe(x => {
            this.clients = x;
        }, error => this.errorMessage = <any>error);

    }
    getClientDepartmentByClientId(event): void 
    {     
        var clientId = this.caseForm.get('caseClientId').value;
        var clientTypeId = this.caseForm.get('clientTypeId').value;     
        if (clientTypeId == 1)
        {
            this.clientService.getClientDepartmentByClientId(clientId).takeUntil(this.ngUnsubscribe).subscribe(x => {
                this.clientDepartments = x;
            }, error => this.errorMessage = <any>error);
        }
        else
        {
            this.clientDepartments = [];
        }
    }

    //toggleAddclientDepartment(clientType:number ): void
    //{
    //    if (clientType === 2)
    //    {
    //        this.isCorporateClient = true;
    //    }
    //    else
    //    {
    //        this.isCorporateClient = false;
    //    }
    //}
     //this.clientForm.get('clientTypeId').valueChanges
        //    .subscribe(value => this.toggleAddclientDepartment(value));
    /*ClientDepartment */
    //setCourtsIdOrName(): void
    //{
    //}
    //toggleReminderDateTime(): void
    //{
    //    console.log();
    //    //this.caseForm.get('caseIsSensitive').value;
    //    if (this.caseForm.get('caseIsSensitive').value <= 0)
    //    {
    //        //not sensitive
    //        this.caseForm.controls['caseReminderDateTime'].disabled;
    //    }
    //    else
    //    {
    //        //sensitive
    //        this.caseForm.controls['caseReminderDateTime'].reset({disabled: true });
    //    }
    //    //ReminderDateTime
    //    //this.activityForm.controls['docType'].reset({ value: '2', disabled: true });
    //}

}
/* 
2 - If it's a FormControl:

<input type="text" formControlName="activeCategory" (change)="checkValue($event)">
So, in component, you can manipulate the docType control using disable/enable methods:

checkValue(event: Event) {
  const ctrl = this.activityForm.get('docType');

  if (event.value === 'document') {
    ctrl.enable();
  } else {
    ctrl.disable();
  }
}

*/