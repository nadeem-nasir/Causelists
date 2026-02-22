import { Component, OnDestroy, OnInit,  } from '@angular/core';
import { IClient, IClientDepartment } from '../../services/interfaces';
import { ClientService } from '../../services/Clients.service';
import { FormGroup, FormBuilder, Validators, AbstractControl, ValidatorFn, FormArray, ReactiveFormsModule,  } from "@angular/forms";
import { ActivatedRoute, Router } from '@angular/router';
import 'rxjs/add/operator/map';
import 'rxjs/add/operator/switchMap';
import 'rxjs/add/operator/delay';
import "rxjs/add/operator/takeUntil";
import { Subject } from 'rxjs/Subject';
import { Location } from '@angular/common'; 
import { Observable } from "rxjs/Observable";
import { Message } from 'primeng/components/common/api';
@Component({
    
    selector: 'client-edit',
    templateUrl: 'client-edit.component.html'  
}) 

export class ClientEditComponent implements OnInit, OnDestroy {
   

    private ngUnsubscribe: Subject<void> = new Subject<void>();
    private clientEditForm: FormGroup;
    public client: IClient;
    errorMessage: string;
    msgs: Message[] = [];
   
    constructor(private route: ActivatedRoute,
        private router: Router,
        private fb: FormBuilder,
        private location: Location,
        private clientService: ClientService)
    {

    }

    ngOnInit()
    {
        this.route.queryParams.subscribe(params => {
            this.clientService.getClientById(Number.parseInt(params['Id'])).takeUntil(this.ngUnsubscribe)
                .subscribe(client => {
                    this.client = client;
                    this.buildForm();                  
                });   
        });  
    }
    buildForm(): void
    {
        this.clientEditForm = this.fb.group({
            clientId: this.client.clientId,
            clientName: [this.client.clientName, [Validators.required, Validators.minLength(3)]],
            clientDescriptions: this.client.clientDescriptions,
            clientEmail: this.fb.group({ emailValue: [this.client.clientEmail.emailValue] }),
            clientAddress: this.fb.group({ addressCompleteDetail: [this.client.clientAddress.addressCompleteDetail], addressId: this.client.clientAddress.addressId }),
            clientPhone: this.fb.group({ phoneNumber: [this.client.clientPhone.phoneNumber] }),
            clientPhone2: this.fb.group({ phoneNumber: [this.client.clientPhone2.phoneNumber] }),
            clientTypeId: this.client.clientTypeId,
            clientDepartment: this.fb.array([]),
        });
       
        if (this.client.clientTypeId === 1) {
            const control = <FormArray>this.clientEditForm.controls['clientDepartment'];
            this.client.clientDepartment.forEach(dep => {
                control.push(this.patchValues(dep));
            });       
        }
        //control.push(this.buildClientDepartment());
    }
    ngOnDestroy() {
        // If subscribed, we must unsubscribe before Angular destroys the component.
        // Failure to do so could create a memory leak.
        this.ngUnsubscribe.next();
        this.ngUnsubscribe.complete();
    }
    //cancel()
    //{
    //    this.router.navigate(['home']);
    //}

    save(): void
    {
        
        const formModel = this.clientEditForm.value;
        this.clientService.updateClient(formModel as IClient).takeUntil(this.ngUnsubscribe).subscribe(client =>
        {
            this.msgs = [];
            this.msgs.push({ severity: 'success', summary: 'Clients:', detail: 'Your data has been successfully saved' });

            //this.client= client;
        },
            error => {
            this.errorMessage = <any>error;
            this.msgs = [];
            this.msgs.push({ severity: 'error', summary: 'Clients:', detail: this.errorMessage });
            });
    }


    goBack(): void {
        this.location.back();
    }

    /*Client department */

    addClientDepartment() {
        const control = <FormArray>this.clientEditForm.controls['clientDepartment'];
        control.push(this.buildClientDepartment());
    }
    removeClientDepartment(i: number) {
        const control = <FormArray>this.clientEditForm.controls['clientDepartment'];
        control.removeAt(i);
    }

    buildClientDepartment(): FormGroup
    {
        return this.fb.group
            ({
                clientDepartmentId: 0,
                clientId: 0,
                departmentContactPerson: '',
                departmentName: ['', Validators.required],
                departmentEmail: ['' ],
                departmentPhone: [''],
                departmentPhone2: '',
                departmentDescription: ''
            });
    }
    patchValues(dep: IClientDepartment): FormGroup
    {
        return this.fb.group
            ({
                clientDepartmentId: dep.clientDepartmentId,
                clientId: dep.clientId,
                departmentContactPerson: dep.departmentContactPerson,
                departmentName: [dep.departmentName, Validators.required],
                departmentEmail: [dep.departmentEmail ],
                departmentPhone: [dep.departmentPhone ],
                departmentPhone2: [dep.departmentPhone2],
                departmentDescription: dep.departmentDescription
            });
    }
    /*end client department */
}

 // Update the data on the form/use patch value
        //this.clientEditForm.setControl('clientDepartment', this.fb.array(this.client.clientDepartment || []));
 //this.clientEditForm.patchValue({clientTypeId: this.client.clientTypeId });
            //this.clientEditForm.updateValueAndValidity(); 

/* 
https://stackoverflow.com/questions/43670139/angular-2-4-edit-form-populate-formarray-controls
*/