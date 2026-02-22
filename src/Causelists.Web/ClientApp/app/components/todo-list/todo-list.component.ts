import { Component, OnInit, OnDestroy, ViewChild } from '@angular/core';
import { IToDoList } from '../../services/interfaces';
import { ToDoListService } from '../../services/ToDoList.service';

import "rxjs/add/operator/takeUntil";
import { Subject } from 'rxjs/Subject';
import { Location } from '@angular/common';
import { PaginatorModule, Paginator } from 'primeng/components/paginator/paginator';
import { DataTableModule, DataTable } from 'primeng/components/datatable/datatable';
import { LazyLoadEvent } from 'primeng/components/common/lazyloadevent';
import { ButtonModule, DialogModule, Dialog } from 'primeng/primeng';
import { Message } from 'primeng/components/common/api';
@Component({
    selector: 'todo-list',
    templateUrl: './todo-list.component.html',
})
export class ToDoListComponent implements OnInit {
    errorMessage: string;
    toDoList: IToDoList[] = [];
    private ngUnsubscribe: Subject<void> = new Subject<void>();
    @ViewChild('dataTable') dataTable: DataTable;
    @ViewChild('paginator') paginator: Paginator;
    display: boolean = false;
    msgs: Message[] = [];

    constructor(private _toDoListService: ToDoListService,
        private location: Location) {
        //debugger;
    }
    ngOnDelete(id: any): void {
        this._toDoListService.deleteToDoList(id).takeUntil(this.ngUnsubscribe)
            .subscribe(toDoList => {

                this.toDoList = this.toDoList.filter(item => item.toDoListId != id);
                this.msgs = [];
                this.msgs.push({ severity: 'success', summary: 'Clients:', detail: 'Your data has been successfully deleted' });

            },
            error => {
            this.errorMessage = <any>error
            this.msgs = [];
            this.msgs.push({ severity: 'error', summary: 'Clients:', detail: this.errorMessage });
            });
    }
    ngOnInit(): void {
        this._toDoListService.getToDoList().takeUntil(this.ngUnsubscribe)
            .subscribe(toDoList => {
                this.toDoList = toDoList;
                //console.log(this.toDoList);
            },
            error => this.errorMessage = <any>error);
    }

    ngOnDestroy() {
        // If subscribed, we must unsubscribe before Angular destroys the component.
        // Failure to do so could create a memory leak.
        this.ngUnsubscribe.next();
        this.ngUnsubscribe.complete();
    }
    //showDialog() {
    //    this.display = true;
    //}
    goBack(): void {
        this.location.back();
    }
}

//http://brianflove.com/2017/07/21/migrating-to-http-client/