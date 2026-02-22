import { Component, OnDestroy, OnInit, ViewChild } from '@angular/core';
import { FormGroup, FormBuilder} from '@angular/forms';
import "rxjs/add/operator/takeUntil";
import { Subject } from 'rxjs/Subject';
import { Location } from '@angular/common';
import { ICauseList, ICase, ICorporateDepartment } from '../../../services/interfaces';
import { CaseService } from '../../../services/Case.service';
import { ClientService } from '../../../services/Clients.service';
import { CorporateDepartmentService } from '../../../services/CorporateDepartment.service';
import { DataTableModule, DataTable } from 'primeng/components/datatable/datatable';
import { PaginatorModule, Paginator } from 'primeng/components/paginator/paginator';
import { LazyLoadEvent } from 'primeng/components/common/lazyloadevent';
//import { ButtonModule } from 'primeng/primeng';
import { ActivatedRoute, Router } from '@angular/router';


@Component({
    selector: 'case-list',
    templateUrl: './case-list.component.html'
})
export class CaselistComponent implements OnInit {
    @ViewChild('dataTable') dataTable: DataTable;
    @ViewChild('paginator') paginator: Paginator;
    errorMessage: string = "";
    caseList: ICase[] = [];
    departmentList: ICorporateDepartment[] = [];
    selectedDepartmentId: number = 0;
    //departmentForm: FormGroup;
    private ngUnsubscribe: Subject<void> = new Subject<void>();
    //causeList: ICauseList[];
    constructor(private fb: FormBuilder, private location: Location, private caseService: CaseService,
        private clientService: ClientService,
        private corporateDepartmentService: CorporateDepartmentService ,private router: Router)
    {

    }
    ngOnInit() {

        this.corporateDepartmentService.getCorporateDepartment().takeUntil(this.ngUnsubscribe)
            .subscribe(department => {
                this.departmentList = department;
                if (this.selectedDepartmentId <= 0 && this.departmentList.length> 0) {
                    this.selectedDepartmentId = this.departmentList[0].corporateDepartmentId;
                }
            },
            error => this.errorMessage = <any>error);
    };

    ngOnDestroy()
    {
        // If subscribed, we must unsubscribe before Angular destroys the component.
        // Failure to do so could create a memory leak.
        this.ngUnsubscribe.next();
        this.ngUnsubscribe.complete();
    }

    goBack(): void
    {
        this.location.back();
    }

    loadCaseListOnChange(departmentId)
    {
        this.selectedDepartmentId = departmentId;
        console.log(departmentId); //this event has department id that we can use, inorder to get the cases....
        setTimeout(() => {
            this.corporateDepartmentService.getCorporateDepartmentsCases(1, 10, departmentId).takeUntil(this.ngUnsubscribe)
                .subscribe(caselist =>
                {
                    this.caseList = [];
                    this.caseList = caselist;
                },
                error => this.errorMessage = <any>error);
        }, 250);
    }

    loadCaseListLazy(event: LazyLoadEvent) {
        // Index of the new page if event.page not defined.
        let pageIndex = event.first / event.rows + 1;       
        setTimeout(() => {
            this.corporateDepartmentService.getCorporateDepartmentsCases(pageIndex, event.rows, this.selectedDepartmentId).takeUntil(this.ngUnsubscribe)
                .subscribe(caselist => {
                    this.caseList = caselist;
                },
                error => this.errorMessage = <any>error);
        }, 250);
    }

    //update(Id: string) {
    //    this.router.navigate(['case-edit', Id]);
    //}
}

