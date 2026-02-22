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
    selector: 'department-create',
    templateUrl: 'department-create.component.html'  
})

export class DepartmentCreateComponent implements OnInit, OnDestroy
{
    private ngUnsubscribe: Subject<void> = new Subject<void>();
    departmentForm: FormGroup;
    public department: ICorporateDepartment;
    errorMessage: string;
    msgs: Message[] = [];
    constructor(private route: ActivatedRoute,
        private router: Router,
        private fb: FormBuilder,
        private departmentService: CorporateDepartmentService, private location: Location)
    {

    }
    ngOnInit()
    {
        this.departmentForm = this.fb.group({
            corporateDepartmentId: 0,
            corporateClientId:0,
            corporateDepartmentName: ['', [Validators.required, Validators.minLength(3)]],
            corporateDepartmentDescription: '',
            corporateDepartmentContactPerson: '',
            //departmentEmail: this.fb.group({ corporateDepartmentEmail: [] }),
            //departmentPhone: this.fb.group({ corporateDepartmentPhone: ['', [Validators.required]] }),
            corporateDepartmentContact: this.fb.array([])
        });

       


    }
    ngOnDestroy() {
        // If subscribed, we must unsubscribe before Angular destroys the component.
        // Failure to do so could create a memory leak.
        this.ngUnsubscribe.next();
        this.ngUnsubscribe.complete();
    }
    cancel()
    {
        this.router.navigate(['/clients-home']);
    }
    save(): void
    {
        
        const formModel = this.departmentForm.value;
        //console.log(formModel);
        //console.log(formModel as  ICorporateDepartment);
        this.departmentService.createDepartment(formModel as ICorporateDepartment).takeUntil(this.ngUnsubscribe).subscribe(department =>
        {
            this.department = department;

            this.msgs = [];
            this.msgs.push({ severity: 'success', summary: 'Department:', detail: 'Your data has been successfully saved' });

            this.departmentForm.reset();
            //set caseId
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

    buildDepartmentContact(): FormGroup
    {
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
}