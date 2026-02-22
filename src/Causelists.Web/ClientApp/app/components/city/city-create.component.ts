import { Component, OnDestroy, OnInit } from '@angular/core';
import { ICity } from '../../services/interfaces';
import { CityService } from '../../services/City.service';
import { FormGroup, FormBuilder, Validators, AbstractControl, ValidatorFn, FormArray } from "@angular/forms";
import { ActivatedRoute, Router } from '@angular/router';
import 'rxjs/add/operator/map';
import 'rxjs/add/operator/switchMap';
import 'rxjs/add/operator/delay';
import "rxjs/add/operator/takeUntil";
import { Subject } from 'rxjs/Subject';
import { Location } from '@angular/common';
import { Message } from 'primeng/components/common/api';

@Component({
    selector: 'city-create',
    templateUrl: 'city-create.component.html'
})

export class CityCreateComponent implements OnInit, OnDestroy {

    private ngUnsubscribe: Subject<void> = new Subject<void>();
    cityForm: FormGroup;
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
        this.cityForm = this.fb.group({
            cityName: ['', [Validators.required, Validators.minLength(3)]],
            citySortId: 0
        });


    }
    ngOnDestroy() {
        // If subscribed, we must unsubscribe before Angular destroys the component.
        // Failure to do so could create a memory leak.
        this.ngUnsubscribe.next();
        this.ngUnsubscribe.complete();
    }


    save(): void {
        const formModel = this.cityForm.value;
        this.cityService.createCity(formModel as ICity).takeUntil(this.ngUnsubscribe).subscribe(city => {

            this.city = city;
            //display message
            this.msgs = [];
            this.msgs.push({ severity: 'success', summary: 'City:', detail: 'Your data has been successfully saved' });

            //clear form 
            this.cityForm.reset();
        }, error => {
                this.errorMessage = <any>error;
                this.msgs = [];
                this.msgs.push({ severity: 'error', summary: 'City:', detail: this.errorMessage });
            });
    }
    goBack(): void {
        this.location.back();
    }
}