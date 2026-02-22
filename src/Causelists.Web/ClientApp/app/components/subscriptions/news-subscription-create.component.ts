import { Component, OnDestroy, OnInit } from '@angular/core';
import { INewsLetterSubscription } from '../../services/interfaces';
import { NewsSubscriptionService } from '../../services/News.Subscription.service';
import { FormGroup, FormBuilder, Validators, AbstractControl, ValidatorFn, FormArray  } from "@angular/forms";
import { ActivatedRoute, Router } from '@angular/router';
import 'rxjs/add/operator/map';
import 'rxjs/add/operator/switchMap';
import 'rxjs/add/operator/delay';

import "rxjs/add/operator/takeUntil";
import { Subject } from 'rxjs/Subject';
import { Location } from '@angular/common'; 

@Component({
    selector: 'news-subscription-create',
    templateUrl: './news-subscription-create.component.html'  
})

export class NewsSubscriptionCreateComponent implements OnInit, OnDestroy {

    private sub: any; // pointer to subscription on Route
    newsLetterSubscriptionForm: FormGroup;
    public newsSubscription: INewsLetterSubscription;
    errorMessage: string;
    private ngUnsubscribe: Subject<void> = new Subject<void>();
    constructor(private route: ActivatedRoute,
        private router: Router,
        private fb: FormBuilder,
        private newsSubscriptionService: NewsSubscriptionService, private location: Location)
    {

    }

    ngOnInit()
    {
        this.newsLetterSubscriptionForm = this.fb.group({
            newsLetterSubscriptionEmail: ['', [Validators.required, Validators.email]],
            //newsLetterSubscriptionGuid:'',
            newsLetterSubscriptionActive: 'true',
            newsLetterSubscriptionCreatedOnUtc: '',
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
        //console.log(this.newsForm.value);
        const formModel = this.newsLetterSubscriptionForm.value;
        this.newsSubscriptionService.createNewsSubscription(formModel as INewsLetterSubscription).takeUntil(this.ngUnsubscribe).subscribe(newsSub =>
        {
            this.newsSubscription = newsSub;
        },
            error => this.errorMessage = <any>error);
    }


    goBack(): void {
        this.location.back();
    }
}

//const modal: INews =
        //    {
        //    newsId: 0,
        //    newsTitle: formModel.newsTitle ,
        //    newsShort: formModel.newsShort ,
        //    newsFull: formModel.newsFull, 
        //    newsPublished: formModel.newsPublished ,
        //    newsStartDateUtc: formModel.newsStartDateUtc.toISOString() ,
        //    newsEndDateUtc: formModel.newsEndDateUtc.toISOString() ,
        //    newsCreatedOnUtc: formModel.newsCreatedOnUtc.toISOString() 
        //};

        //console.log(formModel.newsPublished);
        //console.log(formModel.newsStartDateUtc.toISOString());
        //console.log (JSON.parse(JSON.stringify(modal)));


//http://brianflove.com/2017/07/21/migrating-to-http-client/
/* 
NewsTitle
NewsShort
NewsFull
NewsPublished
NewsStartDateUtc
NewsEndDateUtc
NewsCreatedOnUtc
*/
 /* 
        newsCreatedOnUtc:"2017-10-03T22:00:00.000Z"
        newsEndDateUtc:"2017-10-03T22:00:00.000Z"
        newsFull:"Test Test"
        newsId:0
        newsPublished:"Yes"
        newsShort:"Test"
        newsStartDateUtc:"2017-10-03T22:00:00.000Z"
        newsTitle:"Test"
        */
        //let news1: INews;
        //news1.newsId = 0;
        //news1.newsTitle = formModel.newsTitle as string;
        //news1.newsShort = formModel.newsShort as string;
        //news1.newsFull = formModel.newsFull as string;
        //news1.newsPublished = formModel.newsPublished as boolean;
        //news1.newsStartDateUtc = formModel.newsStartDateUtc as string;
        //news1.newsEndDateUtc = formModel.newsEndDateUtc as string;
        //news1.newsCreatedOnUtc = formModel.newsCreatedOnUtc as string;
        //const body =
        //    {
        //        NewsTitle: "News from postman",
        //        NewsShort: "Short news from postmen",
        //        newsFull: "NewsFull from post man",
        //        newsPublished: "True",
        //        newsCreatedOnUtc: "2017-10-01T22:00:00.000Z",
        //        NewsStartDateUtc: "2017-10-01T22:00:00.000Z",
        //        NewsEndDateUtc: "2017-10-01T22:00:00.000Z"

        //    }
        //let news = JSON.parse(JSON.stringify(this.newsForm.value)) as INews;
        //console.log(news);

        //console.log(JSON.parse(JSON.stringify(this.newsForm.value)));

        //let news1 = this.newsForm.value as INews;
        //console.log(news1);