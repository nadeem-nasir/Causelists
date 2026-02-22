import { Component, OnDestroy, OnInit } from '@angular/core';
import { IOrganization } from '../../services/interfaces';
import { OrganizationService } from '../../services/Organization.service';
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
    selector: 'organization-create',
    templateUrl: 'organization-create.component.html'
})

export class OrganizationCreateComponent implements OnInit, OnDestroy {

    private ngUnsubscribe: Subject<void> = new Subject<void>();
    organizationForm: FormGroup;
    public organization: IOrganization;
    msgs: Message[] = [];
    errorMessage: string;
    constructor(private route: ActivatedRoute,
        private router: Router,
        private fb: FormBuilder,
        private location: Location,
        private OrganizationService: OrganizationService) {
    }

    ngOnInit() {
        this.organizationForm = this.fb.group({
            organizationName: [null, [Validators.required, Validators.minLength(3)]],
            organizationSortId: 0
        });
    }
    ngOnDestroy() {
        // If subscribed, we must unsubscribe before Angular destroys the component.
        // Failure to do so could create a memory leak.
        this.ngUnsubscribe.next();
        this.ngUnsubscribe.complete();
    }
    
    save(): void {
        const formModel = this.organizationForm.value;
        this.OrganizationService.createOrganization(formModel as IOrganization).takeUntil(this.ngUnsubscribe).subscribe(organization =>
        {
            this.organization = organization;
            //display message
            this.msgs = [];
            this.msgs.push({ severity: 'success', summary: 'Organization:', detail: 'Your data has been successfully saved' });

            //clear form 
            this.organizationForm.reset();
        }, error => {
            this.errorMessage = <any>error;
            this.msgs = [];
            this.msgs.push({ severity: 'error', summary: 'Organization:', detail: this.errorMessage });
        });
    }
    goBack(): void {
        this.location.back();
    }
}