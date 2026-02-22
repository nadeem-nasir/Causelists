import { Component, OnDestroy, OnInit } from '@angular/core';
import { INewsLetterSubscription } from '../../services/interfaces';
import { NewsSubscriptionService } from '../../services/News.Subscription.service';
import { FormGroup, FormBuilder, Validators, AbstractControl, ValidatorFn, FormArray, ReactiveFormsModule  } from "@angular/forms";
import { ActivatedRoute, Router } from '@angular/router';
import 'rxjs/add/operator/map';
import 'rxjs/add/operator/switchMap';
import 'rxjs/add/operator/delay';
import "rxjs/add/operator/takeUntil";
import { Subject } from 'rxjs/Subject';
import { Location } from '@angular/common'; 
import { Observable } from "rxjs/Observable";

@Component({
    //moduleId: module.id,
    selector: 'news-subscription-edit',
    templateUrl: 'news-subscription-edit.component.html'  
})

export class NewsSubEditComponent implements OnInit, OnDestroy {

    private ngUnsubscribe: Subject<void> = new Subject<void>();
    private newsSubForm: FormGroup;
    public newsSub: INewsLetterSubscription;
    errorMessage: string;
    Id: number;

    constructor(private route: ActivatedRoute,
        private router: Router,
        private fb: FormBuilder,
        private location: Location,
        private newsSubService: NewsSubscriptionService)
    {

    }

    ngOnInit()
    {

        this.route.queryParams.subscribe(params => {
            this.newsSubService.getNewsSubById(Number.parseInt(params['Id']))
                .subscribe(newsSub => {
                    this.newsSub = newsSub;
                    this.buildForm();
                });    
        }); 
    }

    buildForm(): void
    {
        this.newsSubForm = this.fb.group({
            Id: this.newsSub.newsLetterSubscriptionId,
            newsLetterSubscriptionEmail: this.newsSub.newsLetterSubscriptionEmail,
            newsLetterSubscriptionActive: this.newsSub.newsLetterSubscriptionActive,
            newsLetterSubscriptionCreatedOnUtc: this.newsSub.newsLetterSubscriptionCreatedOnUTC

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

    save(): void
    {
        
        const formModel = this.newsSubForm.value;
        this.newsSubService.updateNewsSub(formModel as INewsLetterSubscription).subscribe(newsSub =>
        {
            this.newsSub = newsSub;
        },
            error => this.errorMessage = <any>error);
    }


    goBack(): void {
        this.location.back();
    }
}