import { Component, OnDestroy, OnInit } from '@angular/core';
import { IClerck } from '../../services/interfaces';
import { ClerckService } from '../../services/Clercks.service';
import { FormGroup, FormBuilder, Validators, AbstractControl, ValidatorFn, FormArray, ReactiveFormsModule, FormControl  } from "@angular/forms";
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
    //moduleId: module.id,
    selector: 'clerck-edit',
    templateUrl: 'clerck-edit.component.html'  
})

export class ClerckEditComponent implements OnInit, OnDestroy {

    private ngUnsubscribe: Subject<void> = new Subject<void>();
    private clerckEditForm: FormGroup;
    public clerck: IClerck;
    errorMessage: string;
    msgs: Message[] = [];
    
    constructor(private route: ActivatedRoute,
        private router: Router,
        private fb: FormBuilder,
        private location: Location,
        private clerckService: ClerckService)
    {

    }

    ngOnInit()
    {

        this.route.queryParams.subscribe(params => {
            this.clerckService.getClerckById(Number.parseInt(params['Id'])).takeUntil(this.ngUnsubscribe)
                .subscribe(clerck => {
                    this.clerck = clerck;
                    this.buildForm();
                });   
        });   
    }

    buildForm(): void {

        this.clerckEditForm = this.fb.group({
            clerckId: this.clerck.clerckId,
            clerckName: this.clerck.clerckName,
            clerckEmail: this.fb.group({ emailValue: [this.clerck.clerckEmail.emailValue] }),
            clerckPhone: this.fb.group({ phoneNumber: [this.clerck.clerckPhone.phoneNumber, [Validators.required]] }),
            //password: ['', [Validators.required, Validators.minLength(6)]],
            //confirmPassword: ['', Validators.compose([Validators.required, Validators.minLength(6), this.validateAreEqual.bind(this)])],
            //changeClerckPassword:['false'],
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
        this.router.navigate(['home']);
    }

    private validateAreEqual(fieldControl: FormControl) {
        //console.log(this.clerckEditForm);
        if (this.clerckEditForm) {
            return fieldControl.value === this.clerckEditForm.get("password").value ? null : { NotEqual: true };
        }
    }

    save(): void
    {
        
        const formModel = this.clerckEditForm.value;
        this.clerckService.updateClerck(formModel as IClerck).takeUntil(this.ngUnsubscribe).subscribe(clerck =>
        {
            this.msgs = [];
            this.msgs.push({ severity: 'success', summary: 'Clerck:', detail: 'Your data has been successfully saved' });

            //this.clerck = clerck;
        },
            error => {
            this.errorMessage = <any>error;
            this.msgs = [];
            this.msgs.push({ severity: 'error', summary: 'Clerck:', detail: this.errorMessage });
            });
    }
    goBack(): void {
        this.location.back();
    }
}