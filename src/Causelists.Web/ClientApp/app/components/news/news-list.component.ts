import { Component, OnInit, OnDestroy, ViewChild } from '@angular/core';
import { INews } from '../../services/interfaces';
import { NewsService } from '../../services/News.service';
//import { CurrentUserService } from '../../services/CurrentUser.service';
//import { ICurrentUserInfo } from '../../services/interfaces';

import "rxjs/add/operator/takeUntil";
import { Subject } from 'rxjs/Subject';
import { Location } from '@angular/common'; 
import { DataTable, DataTableModule } from 'primeng/components/datatable/datatable';
import { Paginator, PaginatorModule } from 'primeng/components/paginator/paginator';
import { LazyLoadEvent} from 'primeng/components/common/lazyloadevent';
import { ButtonModule, DialogModule, Dialog } from 'primeng/primeng';

@Component({
    selector: 'news-list',
    templateUrl: './news-list.component.html',
})
export class NewsListComponent implements OnInit
{
    errorMessage: string;
    news: INews[] = [];
    private ngUnsubscribe: Subject<void> = new Subject<void>();
    @ViewChild('dataTable') dataTable: DataTable;
    @ViewChild('paginator') paginator: Paginator;
    display: boolean = false;

    constructor(private _newsService: NewsService, private location: Location)
    {
        //debugger;
    }
    ngOnInit(): void
    {
           this._newsService.getNews()
            .subscribe(news =>
            {
                this.news = news;
            },
            error => this.errorMessage = <any>error);
    }

    ngOnDelete(id: any): void {
        this._newsService.deleteNews(id);
        /*.subscribe(city => {

        this.city = city;
    }, error => this.errorMessage = <any>error);*/
    }

    ngOnDestroy() {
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
//private _CurrentUserService: CurrentUserService
//http://brianflove.com/2017/07/21/migrating-to-http-client/







