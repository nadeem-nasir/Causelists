
import { Component, OnDestroy, OnInit } from '@angular/core';
import { ICourts, ICity } from '../../services/interfaces';
import { CourtsService } from '../../services/Courts.service';
import { CityService} from '../../services/City.service';
import { FormGroup, FormBuilder, Validators, AbstractControl, ValidatorFn, FormArray  } from "@angular/forms";
import { ActivatedRoute, Router } from '@angular/router';
import 'rxjs/add/operator/map';
import 'rxjs/add/operator/switchMap';
import 'rxjs/add/operator/delay';
import "rxjs/add/operator/takeUntil";
import { Observable } from "rxjs/Observable";
import { Subject } from 'rxjs/Subject';
import { Location } from '@angular/common'; 
import { Message } from 'primeng/components/common/api';

@Component({
    selector: 'court-create',
    templateUrl: 'court-create.component.html'
})

export class CourtCreateComponent implements OnInit, OnDestroy {
    courtForm: FormGroup;
    private ngUnsubscribe: Subject<void> = new Subject<void>();
    public court: ICourts;
   errorMessage: string;
   msgs: Message[] = [];
   city: ICity[];
    constructor(private route: ActivatedRoute,
        private router: Router,
        private fb: FormBuilder,
        private location: Location,
        private courtService: CourtsService, private cityService: CityService)
    {
    }
    ngOnInit()
    {
       
        this.courtForm = this.fb.group({
            courtName: ['', [Validators.required, Validators.minLength(3)]],
            courtCityId: this.cityService.getCity().takeUntil(this.ngUnsubscribe).subscribe(x =>
            {
                this.city = x; }, error => this.errorMessage = <any>error)
            });
    }
    ngOnDestroy()
    {
        // If subscribed, we must unsubscribe before Angular destroys the component.
        // Failure to do so could create a memory leak.
        this.ngUnsubscribe.next();
        this.ngUnsubscribe.complete(); 
    }
    //cancel()
    //{
    //    this.router.navigate(['/home']);
    //}

    save(): void
    { 
        this.court = this.courtForm.value as ICourts;
        this.court.courtCityId = +this.court.courtCityId; //pare to int 
        if (Number.isNaN(this.court.courtCityId) || this.court.courtCityId <= 0)
        {
            this.court.courtCityId = null;
        }           
        this.courtService.createCourt(this.court).takeUntil(this.ngUnsubscribe).subscribe(court =>
        {
            //this.court = court;
            this.msgs = [];
            this.msgs.push({ severity: 'success', summary: 'Courts:', detail: 'Your data has been successfully saved' });
            this.courtForm.reset();
        },
            error => {
            this.errorMessage = <any>error;
            this.msgs = [];
            this.msgs.push({ severity: 'error', summary: 'Courts:', detail: this.errorMessage });
            });
    }
    goBack(): void
    {
        this.location.back(); 
    }
}