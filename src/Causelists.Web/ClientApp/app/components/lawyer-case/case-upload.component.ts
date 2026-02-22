import { Component, OnDestroy, OnInit, ViewChild } from '@angular/core';
import { FormGroup, FormBuilder, Validators, AbstractControl, ValidatorFn, FormArray } from "@angular/forms";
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
    selector: 'case-upload',
    templateUrl: './case-upload.component.html'
})
export class CaseUploadComponent {
    private ngUnsubscribe: Subject<void> = new Subject<void>();
    @ViewChild('caseInfoFile') caseInfoFile;
    msgs: Message[] = [];
    progressValue: number = -1;
    constructor(private location: Location)
    {
    }

    private upload() {
        const fileBrowser = this.caseInfoFile.nativeElement;
        let currentUserToken = JSON.parse(localStorage.getItem('currentUserToken'));
        if (fileBrowser.files && fileBrowser.files[0])
        {
            const formData = new FormData();
            formData.append('caseInfoFile', fileBrowser.files[0]);
            const xhr = new XMLHttpRequest();          
            xhr.open('POST', '/api/Case/UploadCase', true);
            xhr.setRequestHeader('Authorization', 'Bearer ' + currentUserToken.access_token);
            xhr.upload.onprogress = (e) => {
                var percentComplete = Math.ceil((e.loaded / e.total) * 100);
                this.progressValue = percentComplete
            };
            xhr.onload = () =>
            {
                if (xhr.status === 201 || xhr.status === 200)
                {
                    //var resp = JSON.parse(xhr.response);
                    this.msgs.push({ severity: 'success', summary: 'Notes:', detail: 'Your data has been successfully saved' });
                    this.progressValue = -1;
                    this.caseInfoFile.nativeElement.value = "";
                    //this.caseNoteForm.reset();
                    //todo: emit event
                } else
                {
                    //todo: error handling
                    //var resp = JSON.parse(xhr.response);
                    this.msgs = [];
                    this.msgs.push({ severity: 'error', summary: 'upload files :', detail: "problem in uploading file" });
                    this.progressValue = -1; 
                    this.caseInfoFile.nativeElement.value = "";
                }
            };
            xhr.onerror = () => {
                //var resp = JSON.parse(xhr.response);
                this.msgs = [];
                this.msgs.push({ severity: 'error', summary: 'upload files :', detail: "problem in uploading file" });
                this.progressValue = -1;
                this.caseInfoFile.nativeElement.value = "";
            };
            xhr.send(formData);
        }
        else
        {
            this.msgs = [];
            this.msgs.push({ severity: 'error', summary: 'upload files :', detail: 'please select valid file' });
        }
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
}

/* using this solutions for file upload

https://stackoverflow.com/questions/40214772/file-upload-in-angular-2
http://blog.teamtreehouse.com/uploading-files-ajax
*/