
import { Component, OnDestroy, OnInit } from '@angular/core';
import { ICorporateDepartmentContact, ICorporateDepartment} from '../../../services/interfaces';
import { CorporateDepartmentService } from '../../../services/CorporateDepartment.service';
import { FormGroup, FormBuilder, Validators, AbstractControl, ValidatorFn, FormArray  } from "@angular/forms";
import { ActivatedRoute, Router } from '@angular/router';
import 'rxjs/add/operator/map';
import 'rxjs/add/operator/switchMap';
import 'rxjs/add/operator/delay';
import "rxjs/add/operator/takeUntil";
import { Subject } from 'rxjs/Subject';
import { Location } from '@angular/common'; 
import { Message } from 'primeng/components/common/api';

@Component({
    selector: 'department-edit',
    templateUrl: 'department-edit.component.html'  
}) 

export class DepartmentEditComponent implements OnInit, OnDestroy {


    private ngUnsubscribe: Subject<void> = new Subject<void>();
    departmentForm: FormGroup;
    public department: ICorporateDepartment;
    errorMessage: string;
    msgs: Message[] = [];
    constructor(private route: ActivatedRoute,
        private router: Router,
        private fb: FormBuilder,
        private departmentService: CorporateDepartmentService, private location: Location) {

    }
    ngOnInit() {

            this.route.queryParams.subscribe(params => {
            this.departmentService.getCorporateDepartmentById(Number.parseInt(params['Id']))
                .subscribe(department => {
                    this.department = department;
                    //console.log(this.department );
                    this.buildForm();                  
                    });   
        });     
    }
    ngOnDestroy() {
        // If subscribed, we must unsubscribe before Angular destroys the component.
        // Failure to do so could create a memory leak.
        this.ngUnsubscribe.next();
        this.ngUnsubscribe.complete();
    }
    //cancel() {
    //    this.router.navigate(['/clients-home']);
    //}
    save(): void {

        const formModel = this.departmentForm.value;
        //console.log(formModel);
        //console.log(formModel as ICorporateDepartment);
        this.departmentService.updateCorporateDepartment(formModel as ICorporateDepartment).takeUntil(this.ngUnsubscribe).subscribe(department => {
            //this.department = department;

            this.msgs = [];
            this.msgs.push({ severity: 'success', summary: 'Department:', detail: 'Your data has been successfully saved' });
        },
            error => {
                this.errorMessage = <any>error
                this.msgs = [];
                this.msgs.push({ severity: 'error', summary: 'Department:', detail: this.errorMessage });
            });
    }
    goBack(): void {
        this.location.back();
    }

    buildDepartmentContact(): FormGroup {
        return this.fb.group
            ({
                corporateDepartmentContactId: 0,
                corporateDepartmentId: 0,
                corporateDepartmentEmail: '',
                corporateDepartmentPhone: ['', Validators.required],
            });
    }

    addDepartmentContact() {
        const control = <FormArray>this.departmentForm.controls['corporateDepartmentContact'];
        control.push(this.buildDepartmentContact());
    }
    removeDepartmentContact(i: number) {
        const control = <FormArray>this.departmentForm.controls['corporateDepartmentContact'];
        control.removeAt(i);
    }   

    buildForm(): void
    {
        this.departmentForm = this.fb.group({
            corporateDepartmentId: this.department.corporateDepartmentId,
            corporateClientId: this.department.corporateClientId,
            corporateDepartmentName: [this.department.corporateDepartmentName, [Validators.required, Validators.minLength(3)]],
            corporateDepartmentDescription: this.department.corporateDepartmentDescription,
            corporateDepartmentContactPerson: this.department.corporateDepartmentContactPerson,        
            corporateDepartmentContact: this.fb.array([])
        });

        const control = <FormArray>this.departmentForm.controls['corporateDepartmentContact'];
        this.department.corporateDepartmentContact.forEach(contact => {
            control.push(this.patchValues(contact));
        });       
    }

    patchValues(contact: ICorporateDepartmentContact): FormGroup
    {
        return this.fb.group
            ({
                corporateDepartmentContactId: contact.corporateDepartmentContactId,
                corporateDepartmentId: contact.corporateDepartmentId,
                corporateDepartmentEmail: contact.corporateDepartmentEmail,
                corporateDepartmentPhone: [contact.corporateDepartmentPhone, Validators.required],              
            });
    }
}










    