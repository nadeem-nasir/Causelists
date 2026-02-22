import { Component, OnDestroy, OnInit } from '@angular/core';
import { IClient, IEmail, IAddress, IPhone } from '../../services/interfaces';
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
    selector: 'client-create',
    templateUrl: 'client-create.component.html'
})

export class ClientCreateComponent implements OnInit, OnDestroy {

    private ngUnsubscribe: Subject<void> = new Subject<void>();
    clientForm: FormGroup;
    public client: IClient;
    errorMessage: string;
    msgs: Message[] = [];
    iemail: IEmail;
    constructor(private route: ActivatedRoute,
        private router: Router,
        private fb: FormBuilder,
        private clientService: ClientService, private location: Location) {

    }
    ngOnInit() {
        this.clientForm = this.fb.group({
            clientName: ['', [Validators.required, Validators.minLength(3)]],
            clientDescriptions: '',
            clientEmail: this.fb.group({ emailValue: [] }),
            clientAddress: this.fb.group({ addressCompleteDetail: [] }),
            clientPhone: this.fb.group({ phoneNumber: [''] }),
            clientPhone2: this.fb.group({ phoneNumber: '' }),
            clientTypeId: '2',
            clientDepartment: this.fb.array([]),
        });
    }
    ngOnDestroy() {
        // If subscribed, we must unsubscribe before Angular destroys the component.
        // Failure to do so could create a memory leak.
        this.ngUnsubscribe.next();
        this.ngUnsubscribe.complete();
    }
    cancel() {
        this.router.navigate(['/home']);
    }
    save(): void {
        //console.log(this.clientForm.value.clientTypeId);
        const formModel = this.clientForm.value;

        this.clientService.createClient(formModel as IClient).takeUntil(this.ngUnsubscribe).subscribe(client => {
            this.client = client;
            this.msgs = [];
            this.msgs.push({ severity: 'success', summary: 'Client:', detail: 'Your data has been successfully saved' });

            this.clientForm.reset();
            
            const control = <FormArray>this.clientForm.controls['clientDepartment'];
            if ( control && control.length > 0)
            {
                control.removeAt(0);
            }               
        },
            error => {
                this.errorMessage = <any>error;
                this.msgs = [];
                this.msgs.push({ severity: 'error', summary: 'Client:', detail: this.errorMessage });
            });
    }
    goBack(): void {
        this.location.back();
    }

    /*ClientDepartment */
    buildClientDepartment(): FormGroup {
        return this.fb.group
            ({
                clientDepartmentId: 0,
                clientId: 0,
                departmentContactPerson: '',
                departmentName: ['', Validators.required],
                departmentEmail: ['', ],
                departmentPhone: ['', ],
                departmentPhone2: '',
                departmentDescription: ''
            });
    }

    addClientDepartment() {
        const control = <FormArray>this.clientForm.controls['clientDepartment'];
        control.push(this.buildClientDepartment());
    }
    removeClientDepartment(i: number) {
        const control = <FormArray>this.clientForm.controls['clientDepartment'];
        control.removeAt(i);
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