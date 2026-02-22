import { Component, OnInit, OnDestroy, ViewChild } from '@angular/core';

import { INewsLetterSubscription } from '../../services/interfaces';
import { NewsSubscriptionService } from '../../services/News.Subscription.service';

import "rxjs/add/operator/takeUntil";
import { Subject } from 'rxjs/Subject';
import { Location } from '@angular/common'; 

import { DataTableModule, DataTable } from 'primeng/components/datatable/datatable';
import { PaginatorModule, Paginator } from 'primeng/components/paginator/paginator';
import { LazyLoadEvent } from 'primeng/components/common/lazyloadevent';
import { ButtonModule, DialogModule, Dialog } from 'primeng/primeng';


@Component({
    selector: 'news-subscription',
    templateUrl: './news-subscription.component.html',
})
export class NewsLetterSubscriptionComponent implements OnInit
{
    @ViewChild('dataTable') dataTable: DataTable;
    @ViewChild('paginator') paginator: Paginator;

    errorMessage: string;
    _newsletterssubcription: INewsLetterSubscription[] = [];
    private ngUnsubscribe: Subject<void> = new Subject<void>();
    display: boolean = false;

    constructor(private _newsSubService: NewsSubscriptionService, private location: Location)
    { }
    ngOnInit(): void
    {
        this._newsSubService.getNewsLetterSubscription().takeUntil(this.ngUnsubscribe)
            .subscribe(newsletterssubcription => {
                this._newsletterssubcription = newsletterssubcription;
            },
            error => this.errorMessage = <any>error);
    }

    ngOnDelete(id: any): void {
        this._newsSubService.deleteNewsSubscription(id);
        /*.subscribe(city => {

        this.city = city;
    }, error => this.errorMessage = <any>error);*/
    }

    ngOnDestroy()
    {
        // If subscribed, we must unsubscribe before Angular destroys the component.
        // Failure to do so could create a memory leak.
        this.ngUnsubscribe.next();
        this.ngUnsubscribe.complete();
    }

    goBack(): void {
        this.location.back();
    }
    showDialog() {
        this.display = true;
    }
}


/* testing for commit and changes in files  */