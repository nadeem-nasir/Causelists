import { Component, OnDestroy, OnInit } from '@angular/core';
import { ICourts, ICity } from '../../services/interfaces';
import { CourtsService } from '../../services/Courts.service';
import { CityService } from '../../services/City.service';
import { FormGroup, FormBuilder, Validators, AbstractControl, ValidatorFn, FormArray, ReactiveFormsModule } from "@angular/forms";
import { ActivatedRoute, Router } from '@angular/router';
import 'rxjs/add/operator/map';
import 'rxjs/add/operator/switchMap';
import 'rxjs/add/operator/delay';
import "rxjs/add/operator/takeUntil";
import { Subject } from 'rxjs/Subject';
import { Location } from '@angular/common';
import { Observable } from "rxjs/Observable";
import { Message } from 'primeng/components/common/api';
@Component({
    //moduleId: module.id,
    selector: 'court-edit',
    templateUrl: 'court-edit.component.html'
})

export class CourtEditComponent implements OnInit, OnDestroy {

    private ngUnsubscribe: Subject<void> = new Subject<void>();
    private courtEditForm: FormGroup;
    public court: ICourts;
    errorMessage: string;
    msgs: Message[] = [];
    Id: number;
    city: ICity[];
    //selectedCity: ICity;
    constructor(private route: ActivatedRoute,
        private router: Router,
        private fb: FormBuilder,
        private location: Location,
        private courtService: CourtsService, private cityService: CityService) {

    }

    ngOnInit() {

        this.cityService.getCity().takeUntil(this.ngUnsubscribe).subscribe(x => {
            this.city = x;
        }, error => this.errorMessage = <any>error);

        this.route.queryParams.subscribe(params => {
            this.courtService.getCourtById(Number.parseInt(params['Id'])).takeUntil(this.ngUnsubscribe)
                .subscribe(court => {
                    this.court = court;
                    this.buildForm();

                });

        });
    }
    buildForm(): void {
        this.courtEditForm = this.fb.group({
            courtId: this.court.courtId,
            courtName: [this.court.courtName, [Validators.required, Validators.minLength(3)]],
            courtCityId: [this.court.courtCityId]
        });
    }
    ngOnDestroy() {
        // If subscribed, we must unsubscribe before Angular destroys the component.
        // Failure to do so could create a memory leak.
        this.ngUnsubscribe.next();
        this.ngUnsubscribe.complete();
    }

    save(): void {

        const formModel = this.courtEditForm.value;
        this.courtService.updateCourt(formModel as ICourts).takeUntil(this.ngUnsubscribe).subscribe(court => {
            this.msgs = [];
            this.msgs.push({ severity: 'success', summary: 'Courts:', detail: 'Your data has been successfully saved' });
            //this.court = court;
        },
            error => {
                this.errorMessage = <any>error;
                this.msgs = [];
                this.msgs.push({ severity: 'error', summary: 'Courts:', detail: this.errorMessage });

            });
    }

    setSelectedCity(optionOne, optionTwo): boolean {
        return optionOne === optionTwo;
    }

    goBack(): void {
        this.location.back();
    }
}