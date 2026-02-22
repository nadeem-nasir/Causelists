import { Component, OnInit, OnDestroy, ViewChild, HostListener, ElementRef } from '@angular/core';
import { ICorporateDepartment, ICorporateDepartmentContact} from '../../../services/interfaces';
  import "rxjs/add/operator/takeUntil";
import { Subject } from 'rxjs/Subject';
import { Location } from '@angular/common';
import { CorporateDepartmentService } from '../../../services/CorporateDepartment.service';
import { PaginatorModule, Paginator } from 'primeng/components/paginator/paginator';
import { DataTableModule, DataTable } from 'primeng/components/datatable/datatable';
import { LazyLoadEvent } from 'primeng/components/common/lazyloadevent';

import "rxjs/add/operator/takeUntil";
import { ButtonModule, DialogModule, Dialog } from 'primeng/primeng';

@Component({
    selector: 'clients-home',
    templateUrl: './corporate.clients.home.component.html'
    })
export class CorporateClientsHomeComponent implements OnInit
{
    @ViewChild('dataTable') dataTable: DataTable;
    @ViewChild('paginator') paginator: Paginator;
    errorMessage: string;
    department: ICorporateDepartment[] = [];
    contacts: ICorporateDepartmentContact[] = [];
    contactlist: Array<any> = new Array<any>();
    private ngUnsubscribe: Subject<void> = new Subject<void>();
    display: boolean = false;

    constructor(private _departmentService: CorporateDepartmentService, private location: Location, private el:ElementRef)
    {
        //debugger;
    }
    ngOnInit(): void
    {
       // this.dataTable.reset();
        this._departmentService.getCorporateDepartment().takeUntil(this.ngUnsubscribe)
            .subscribe(department => {
                this.department = department;
            },
            error => this.errorMessage = <any>error);
        
    }
    
    //cellEdit(data: ICorporateDepartment) { this._departmentService.updateCorporateDepartment(data).subscribe(u => console.log(u)); }

    //cellDirty(data: any) { console.log("cell dirty caleed");}

    ngOnDelete(id: any): void {
        this._departmentService.deleteCorporateDepartment(id);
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
}//end class
