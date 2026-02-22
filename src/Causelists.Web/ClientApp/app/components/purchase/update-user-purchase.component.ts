import { Component, OnDestroy, OnInit } from '@angular/core';
import { IClient, IEmail, IAddress, IPhone, IUpdateUserPurchaseInfo } from '../../services/interfaces';
import { ClientService} from '../../services/Clients.service';
import { CurrentUserService } from '../../services/CurrentUser.service';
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
    selector: 'update-user-purchase',
    templateUrl: 'update-user-purchase.component.html'
})

export class UpdateUserPurchaseComponent implements OnInit, OnDestroy {

    private ngUnsubscribe: Subject<void> = new Subject<void>();
    updatePurchaseForm: FormGroup;
    public client: IClient;
    errorMessage: string;
    msgs: Message[] = [];
    
    constructor(private route: ActivatedRoute,
        private router: Router,
        private fb: FormBuilder,
        private clientService: ClientService, private location: Location,
        private  currentUserService:CurrentUserService)
    {

    }
    ngOnInit() {
        this.updatePurchaseForm = this.fb.group({
            securityCode: ['', [Validators.required, Validators.minLength(9), Validators.maxLength(11)]],   
        });
    }
    ngOnDestroy() {
        // If subscribed, we must unsubscribe before Angular destroys the component.
        // Failure to do so could create a memory leak.
        this.ngUnsubscribe.next();
        this.ngUnsubscribe.complete();
    }
   
    save(): void
    {
       
        const formModel = this.updatePurchaseForm.value;
        this.currentUserService.updateUserPurchaseInfo(formModel as IUpdateUserPurchaseInfo).takeUntil(this.ngUnsubscribe).subscribe(result => {          
            this.msgs = [];
            this.msgs.push({ severity: 'success', summary: 'Client:', detail: 'Your data has been successfully saved' });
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

}
