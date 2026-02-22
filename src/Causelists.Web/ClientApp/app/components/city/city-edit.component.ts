import { Component, OnDestroy, OnInit } from '@angular/core';
import { ICity } from '../../services/interfaces';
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

    selector: 'city-edit',
    templateUrl: 'city-edit.component.html'
})

export class CityEditComponent implements OnInit, OnDestroy {

    private ngUnsubscribe: Subject<void> = new Subject<void>();
    private cityEditForm: FormGroup;
    public city: ICity;
    msgs: Message[] = [];
    errorMessage: string;


    constructor(private route: ActivatedRoute,
        private router: Router,
        private fb: FormBuilder,
        private location: Location,
        private cityService: CityService) {
        

    }

    ngOnInit() {

        this.route.queryParams.subscribe(params => {
            this.cityService.getCityById(Number.parseInt(params['Id']))
                .subscribe(city => {
                    this.city = city;
                    this.buildForm();
                });
        });
    }

    buildForm(): void {
        this.cityEditForm = this.fb.group({
            cityId: this.city.cityId,
            cityName: this.city.cityName,
            citySortId: this.city.citySortId

        });

    }

    ngOnDestroy() {
        // If subscribed, we must unsubscribe before Angular destroys the component.
        // Failure to do so could create a memory leak.
        this.ngUnsubscribe.next();
        this.ngUnsubscribe.complete();
    }
    cancel() {
        this.router.navigate(['home']);
    }

    save(): void {

        const formModel = this.cityEditForm.value;
        this.cityService.updateCity(formModel as ICity).subscribe(city => {
            this.msgs = [];
            this.msgs.push({ severity: 'success', summary: 'City:', detail: 'Your data has been successfully saved' });
            //clear
            //this.cityEditForm.reset();
        },
            error => {
                this.errorMessage = <any>error

                this.msgs = [];
                this.msgs.push({ severity: 'error', summary: 'City:', detail: this.errorMessage });
            });
    }
    goBack(): void {
        this.location.back();
    }
}