import { Component, OnInit, OnDestroy, ViewChild } from '@angular/core';

import { IClerck } from '../../services/interfaces';
import { ClerckService } from '../../services/Clercks.service';

import "rxjs/add/operator/takeUntil";
import { Subject } from 'rxjs/Subject';
import { Location } from '@angular/common'; 

import { DataTableModule, DataTable } from 'primeng/components/datatable/datatable';
import { PaginatorModule, Paginator } from 'primeng/components/paginator/paginator';
import {LazyLoadEvent } from 'primeng/components/common/lazyloadevent';
import { ButtonModule, DialogModule, Dialog } from 'primeng/primeng';

import { Message } from 'primeng/components/common/api';
@Component({
    selector: 'clercks-list',
    templateUrl: './clercks-list.component.html',
})
export class ClerckListComponent implements OnInit
{
    @ViewChild('dataTable') dataTable: DataTable;
    @ViewChild('paginator') paginator: Paginator;

    errorMessage: string;
    clerck: IClerck[] = [];
    private ngUnsubscribe: Subject<void> = new Subject<void>();
    display: boolean = false;
    selectedClerck: IClerck;
    msgs: Message[] = [];
    constructor(private _clerckService: ClerckService,
        private location: Location)
    {
        
    }
    ngOnInit(): void
    {
        this._clerckService.getClerck().takeUntil(this.ngUnsubscribe)
            .subscribe(clerck => {
                this.clerck = clerck;
                //console.log(this.clerck);
            },
            error => this.errorMessage = <any>error);
    }
    ngOnDelete(id: any): void {
        this._clerckService.deleteClerck(id)
            .subscribe(clerck =>
            {
                this.msgs = [];
                this.msgs.push({ severity: 'success', summary: 'Clerck:', detail: 'Your data has been successfully saved' });
                this.clerck = this.clerck.filter(item => item.clerckId !== id);        
            }, error =>
            {
                this.errorMessage = <any>error;
                this.msgs = [];
                this.msgs.push({ severity: 'error', summary: 'Clerck:', detail: this.errorMessage });
            });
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

//http://brianflove.com/2017/07/21/migrating-to-http-client/