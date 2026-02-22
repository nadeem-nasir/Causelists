import { Component, OnInit, OnDestroy,ViewChild } from '@angular/core';

import { ICity } from '../../services/interfaces';
import { CityService } from '../../services/City.service';

import "rxjs/add/operator/takeUntil";
import { Subject } from 'rxjs/Subject';
import { Location } from '@angular/common'; 
import { PaginatorModule, Paginator } from 'primeng/components/paginator/paginator';
import { DataTableModule, DataTable } from 'primeng/components/datatable/datatable';
import { LazyLoadEvent } from 'primeng/components/common/lazyloadevent';
import { ButtonModule, DialogModule, Dialog } from 'primeng/primeng';

@Component({
    selector: 'city-list',
    templateUrl: './city-list.component.html',
})
export class CityListComponent implements OnInit
{
    errorMessage: string;
    city: ICity[] = [];
    private ngUnsubscribe: Subject<void> = new Subject<void>();
    @ViewChild('dataTable') dataTable: DataTable;
    @ViewChild('paginator') paginator: Paginator;
display: boolean = false;


    constructor(private _cityService: CityService,
        private location: Location)
    {
        //debugger;
    }
    ngOnDelete(id: any): void {
        this._cityService.deleteCity(id)
      }
    ngOnInit(): void
    {
        this._cityService.getCity().takeUntil(this.ngUnsubscribe)
            .subscribe(city => {
                this.city = city;
            },
            error => this.errorMessage = <any>error);
    }

    ngOnDestroy() {
        // If subscribed, we must unsubscribe before Angular destroys the component.
        // Failure to do so could create a memory leak.
        this.ngUnsubscribe.next();
        this.ngUnsubscribe.complete();
    }
    showDialog(){
        this.display=true;
    }
    goBack(): void {
        this.location.back();
    }
    
}

//http://brianflove.com/2017/07/21/migrating-to-http-client/