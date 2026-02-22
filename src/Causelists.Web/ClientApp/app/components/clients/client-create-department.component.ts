import { Component, OnDestroy, OnInit } from '@angular/core';
import {IClientDepartment} from '../../services/interfaces';
import { ClientService } from '../../services/Clients.service';
import { FormGroup, FormBuilder, Validators, AbstractControl, ValidatorFn, FormArray } from "@angular/forms";
import { ActivatedRoute, Router } from '@angular/router';
import 'rxjs/add/operator/map';
import 'rxjs/add/operator/switchMap';
import 'rxjs/add/operator/delay';
import "rxjs/add/operator/takeUntil";
import { Subject } from 'rxjs/Subject';
import { Location } from '@angular/common';
import { Message } from 'primeng/components/common/api';
@Component({
    //moduleId: module.id,
    selector: 'client-create-department',
    templateUrl: 'client-create-department.component.html'
})

export class ClientCreateDepartmentComponent implements OnInit, OnDestroy
{
    private ngUnsubscribe: Subject<void> = new Subject<void>();
    clientForm: FormGroup;
    public clientDepartment: IClientDepartment;
    errorMessage: string;
    msgs: Message[] = [];
    clientId: number;
    constructor(private route: ActivatedRoute,
        private router: Router,
        private fb: FormBuilder,
        private clientService: ClientService, private location: Location)
    {

    }
    ngOnInit()
    {
        this.route.queryParams.subscribe(params => {
            this.clientId = Number.parseInt(params['Id']);
        });

        this.clientForm = this.fb.group({
            clientDepartmentId: 0,
            clientId: 0,
            departmentContactPerson: '',
            departmentName: ['', Validators.required],
            departmentEmail: ['', Validators.required],
            departmentPhone: ['', Validators.required],
            departmentDescription: ''
        });
    }
    ngOnDestroy() {
        // If subscribed, we must unsubscribe before Angular destroys the component.
        // Failure to do so could create a memory leak.
        this.ngUnsubscribe.next();
        this.ngUnsubscribe.complete();
    }
    
    save(): void {
        //console.log(this.clientForm.value.clientTypeId);
        const formModel = this.clientForm.value as IClientDepartment;
        formModel.clientId = this.clientId;
        this.clientService.createClientDepartment(formModel).takeUntil(this.ngUnsubscribe).subscribe(clientDepartment =>
        {
            this.clientDepartment = clientDepartment;
            this.msgs = [];
            this.msgs.push({ severity: 'success', summary: 'Client department:', detail: 'Your data has been successfully saved' });
            this.clientForm.reset();
        },
            error => {
                this.errorMessage = <any>error;
                this.msgs = [];
                this.msgs.push({ severity: 'error', summary: 'Client department:', detail: this.errorMessage });
            });
    }
    goBack(): void {
        this.location.back();
    }

    
}