import { Component, OnDestroy, OnInit} from '@angular/core';
import { FormGroup, FormBuilder, Validators, AbstractControl, ValidatorFn, FormArray } from "@angular/forms";
import { ActivatedRoute, Router } from '@angular/router';
import { Observable } from "rxjs/Observable";
import { Subject } from 'rxjs/Subject';
import { Location } from '@angular/common';
import 'rxjs/add/operator/map';
import 'rxjs/add/operator/switchMap';
import 'rxjs/add/operator/delay';
import "rxjs/add/operator/takeUntil";
import { ICaseSchedule, ICaseScheduleType, IClientDepartment } from '../../services/interfaces';
import { CaseScheduleService } from '../../services/CaseSchedule.service';
import { ClientService } from '../../services/Clients.service';
import * as Moment from "moment";
import { Message } from 'primeng/components/common/api';

@Component({
    selector: 'case-schedule-create',
    templateUrl: './case-schedule-create.component.html'
})
export class CaseScheduleCreateComponent
{
    
    private ngUnsubscribe: Subject<void> = new Subject<void>();
    caseScheduleForm: FormGroup;
    errorMessage: string;
    msgs: Message[] = [];
    uploadedFiles: any[] = [];
    caseScheduleType: ICaseScheduleType[] = [];
    clientDepartment: IClientDepartment[] = [];
  
    //fileList: FileList[]= [];
    caseScheduleModel: ICaseSchedule[] = [];;
    clientId: number;
    constructor(private location: Location,
        private fb: FormBuilder,
        private router: Router,
        private caseScheduleService: CaseScheduleService,
        private clientService: ClientService,
        private route: ActivatedRoute)
    {

    }
    ngOnInit()
    {
        this.route.queryParams.subscribe(params => {
            this.clientId = Number.parseInt(params['Id']);
        });

        this.caseScheduleService.getCaseScheduleType().takeUntil(this.ngUnsubscribe).subscribe(caseScheduleType =>
        {
            this.caseScheduleType = caseScheduleType;

        });

        this.clientService.getClientDepartmentByClientId(this.clientId).takeUntil(this.ngUnsubscribe).subscribe(clientDepartment => {

            this.clientDepartment = clientDepartment;
        });
        this.caseScheduleForm = this.fb.group({
            clientDepartmentSchedule: this.fb.array([this.buildClientDepartmentSchedule()]),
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

    buildClientDepartmentSchedule(): FormGroup
    {
        return this.fb.group
            ({
                caseScheduleTypeId: ['', [Validators.required]],
                caseDepartmentId: ['', [Validators.required]],            
                caseScheduleClientId: this.clientId,
            });
    }

    addClientDepartmentSchedule() {
        const control = <FormArray>this.caseScheduleForm.controls['clientDepartmentSchedule'];
        control.push(this.buildClientDepartmentSchedule());
    }
    removeClientDepartmentSchedule(i: number) {
        const control = <FormArray>this.caseScheduleForm.controls['clientDepartmentSchedule'];
        control.removeAt(i);
    }

    save(): void
    {     
        this.caseScheduleModel = this.caseScheduleForm.value.clientDepartmentSchedule as ICaseSchedule[];
        this.caseScheduleService.createCaseSchedule(this.caseScheduleModel).takeUntil(this.ngUnsubscribe).subscribe(caseNoteInfo =>
        {
            this.msgs = [];
            this.msgs.push({ severity: 'success', summary: 'CaseNotes:', detail: 'Your data has been successfully saved' });
        },
            error =>
            {
                this.errorMessage = <any>error;
                this.msgs = [];
                this.msgs.push({ severity: 'error', summary: 'CaseNotes:', detail: this.errorMessage });
            });
        this.caseScheduleForm.reset();
    }
}


 //const formModel = this.caseScheduleForm.value as ICaseSchedule;
        //console.log(this.caseScheduleForm.value.clientDepartmentSchedule);
        //console.log(formModel as ICaseSchedule[]);
        //for (let schedule   of formModel) {
        //    this.caseScheduleModel.push(schedule);
        //}
        //this.caseScheduleModel.push(formModel.values);
        //for (let schedule in formModel.) {
        //    this.caseScheduleModel.push(schedule);
        //}
        //this.caseScheduleModel = formModel as ICaseSchedule[];
        //console.log(this.caseScheduleModel);
        //formModel.forEach(function (schedule)
        //{
        //    console.log(schedule);
        //});

        //formModel.forEach(schedule => {
        //    this.caseScheduleModel.push(schedule);
        //}); 
        //formModel.caseScheduleClientId = this.clientId;
 //this.caseNotesModel = this.caseNoteForm.value as ICaseNotes;
        //this.caseNotesModel.noteId = 0;
        //this.caseNotesModel.caseId = this.caseId;
        //this.caseNotesModel.noteFiles = [];
        //this.caseNotesModel.noteCreationDate = Date.UTC.toString();
        //this.caseNotesModel.noteFiles = this.fileList;
        //const formData = new FormData();

        //let fileBrowser = this.fileInput.nativeElement;
        //let reader = new FileReader();
        //if (fileBrowser.files)
        //{
        //    for (let file of fileBrowser.files)
        //    {
        //        console.log(file);
        //        reader.readAsDataURL(file);
        //        console.log(reader.result.split(',')[1]);
        //        this.caseNotesModel.noteFiles.push(reader.result.split(',')[1]);
        //    }

        //}
        //console.log(this.fileInput.files);
        //let reader = new FileReader();
        //for (let file of this.fileInput.files) {
        //    //console.log(file);
        //    reader.readAsText(file);
        //    console.log(reader.result);
        //    this.caseNotesModel.noteFiles.push(reader.result);
        //}
        //    formData.append(file.name, file);

        //let fi = this.fileInput.nativeElement;
        //console.log(fi);
        //this.caseNotesModel.noteFiles = this.uploadedFiles;
        //console.log(formData);
        //this.caseService.createCaseNotes(this.caseNotesModel).takeUntil(this.ngUnsubscribe).subscribe(caseNoteInfo => {

        //    this.msgs = [];
        //    this.msgs.push({ severity: 'success', summary: 'CaseNotes:', detail: 'Your data has been successfully saved' });
        //},
        //    error => {
        //        this.errorMessage = <any>error;
        //        this.msgs = [];
        //        this.msgs.push({ severity: 'error', summary: 'CaseNotes:', detail: this.errorMessage });
        //    });