import { Component, OnDestroy, OnInit } from '@angular/core';
import { IClerck } from '../../services/interfaces';
import { ClerckService } from '../../services/Clercks.service';
import { FormGroup, FormBuilder, Validators, AbstractControl, ValidatorFn, FormArray, FormControl  } from "@angular/forms";
import { ActivatedRoute, Router } from '@angular/router';
import 'rxjs/add/operator/map';
import 'rxjs/add/operator/switchMap';
import 'rxjs/add/operator/delay';

import "rxjs/add/operator/takeUntil";
import { Subject } from 'rxjs/Subject';
import { Location } from '@angular/common'; 
import { Message } from 'primeng/components/common/api';
@Component({
    selector: 'clerck-create',
    templateUrl: 'clerck-create.component.html'  
})

export class ClerckCreateComponent implements OnInit, OnDestroy {

    private ngUnsubscribe: Subject<void> = new Subject<void>();
    private clerckForm: FormGroup;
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
        this.clerckForm = this.fb.group({
           clerckName: ['', [Validators.required, Validators.minLength(3)]],
           clerckEmail: this.fb.group({ emailValue: [] }),
           clerckPhone: this.fb.group({ phoneNumber: ['', [Validators.required, Validators.maxLength(50)]] }),
           password: ['', [Validators.required, Validators.minLength(6)]],
           confirmPassword: ['', Validators.compose([Validators.required, Validators.minLength(6), this.validateAreEqual.bind(this)])],
        });
    }
    //[Validators.compose([Validators.required, this.validateAreEqual.bind(this)])])
    ngOnDestroy()
    {
        // If subscribed, we must unsubscribe before Angular destroys the component.
        // Failure to do so could create a memory leak.
        this.ngUnsubscribe.next();
        this.ngUnsubscribe.complete(); 
    }
    cancel()
    {
        this.router.navigate(['home']);
    }

    private validateAreEqual(fieldControl: FormControl)
    {
        //console.log(this.clerckForm);
        if (this.clerckForm)
            {
            return fieldControl.value === this.clerckForm.get("password").value ? null : { NotEqual: true };
        }
    }
    save(): void
    {
        
        const formModel = this.clerckForm.value;
      
        this.clerckService.createClerck(formModel as IClerck).takeUntil(this.ngUnsubscribe).subscribe(clerck =>
        {
            this.clerck = clerck;
            this.msgs = [];
            this.msgs.push({ severity: 'success', summary: 'Clerck:', detail: 'Your data has been successfully saved' });
            //clear form
            this.clerckForm.reset();
        },
            error => {
                this.errorMessage = <any>error;
                //console.log(this.errorMessage);
            this.msgs = [];
            this.msgs.push({
                severity: 'error', summary: 'Clerck:', detail: this.errorMessage });
            });
    }
    goBack(): void {
        this.location.back(); 
    }
}