import { Component, OnInit, OnDestroy, ViewChild} from '@angular/core';
import { ICourts } from '../../services/interfaces';
import { CourtsService } from '../../services/Courts.service';
import "rxjs/add/operator/takeUntil";
import { Subject } from 'rxjs/Subject';
import { Location } from '@angular/common'; 
import { PaginatorModule, Paginator } from 'primeng/components/paginator/paginator';
import { DataTableModule, DataTable } from 'primeng/components/datatable/datatable';
import { LazyLoadEvent } from 'primeng/components/common/lazyloadevent';
import { ButtonModule, DialogModule, Dialog } from 'primeng/primeng';
import { Message } from 'primeng/components/common/api';

@Component({
    selector: 'courts',
    templateUrl: './courts.component.html',
})
export class CourtsListComponent implements OnInit
{
    errorMessage: string;
    courts: ICourts[] = [];
    private ngUnsubscribe: Subject<void> = new Subject<void>();
    @ViewChild('dataTable') dataTable: DataTable;
    @ViewChild('paginator') paginator: Paginator;
    display: boolean = false;
    msgs: Message[] = [];

    constructor(private _courtService: CourtsService, private location: Location)
    {
        
    }
    ngOnInit(): void
    {
        
    }

    ngOnDelete(id: any): void {
        this._courtService.deleteCourt(id).takeUntil(this.ngUnsubscribe).subscribe(city => {
            this.courts = this.courts.filter(item => item.courtId != id);
            this.msgs = [];
            this.msgs.push({ severity: 'success', summary: 'Courts:', detail: 'Your data has been successfully deleted' });
        }, error =>{
        this.errorMessage = <any>error
        this.msgs = [];
        this.msgs.push({ severity: 'error', summary: 'Courts:', detail: this.errorMessage });
       });
    }

    ngOnDestroy() {
        // If subscribed, we must unsubscribe before Angular destroys the component.
        // Failure to do so could create a memory leak.
        this.ngUnsubscribe.next();
        this.ngUnsubscribe.complete();
    }

    loadCourtListLazy(event: LazyLoadEvent) {
        // Index of the new page if event.page not defined.
        let pageIndex = event.first / event.rows + 1;
        setTimeout(() => {
            this._courtService.getCourts(pageIndex, event.rows).takeUntil(this.ngUnsubscribe)
                .subscribe(court => {
                    this.courts = court;
                },
                error => this.errorMessage = <any>error);
        }, 250);
    }

    goBack(): void {
        this.location.back();
    }
    
}

//http://brianflove.com/2017/07/21/migrating-to-http-client/