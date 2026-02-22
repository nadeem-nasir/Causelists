import { Component, OnInit, OnDestroy} from '@angular/core';
import { DomSanitizer } from '@angular/platform-browser';
import { FormGroup, FormBuilder, Validators, AbstractControl, ValidatorFn, FormArray } from "@angular/forms";
import { Message } from 'primeng/components/common/api';
import { CurrentUserService } from '../../services/CurrentUser.service';
import { ILawyerProfile } from '../../services/interfaces';

//import { SelectItem } from 'primeng/components/common/selectitem';

//import { INews } from '../../services/interfaces';
//import { NewsService } from '../../services/News.service';
import "rxjs/add/operator/takeUntil";
import { Subject } from 'rxjs/Subject';
import { Location } from '@angular/common'; 

@Component({
    selector: 'lawyer-profile',
    templateUrl: './lawyer-profile.component.html',
})
export class LawyerProfileComponent implements OnInit {
    errorMessage: string;
    profileInfo: ILawyerProfile;

    lawyerProfilForm: FormGroup;
    uploadedFiles: any[] = [];
    msgs: Message[];
    private ngUnsubscribe: Subject<void> = new Subject<void>();
    //cities: SelectItem[];

    //selectedCities: string[];

    constructor(private fb: FormBuilder, private currentUserService: CurrentUserService, private domSanitizer: DomSanitizer,
        private location: Location)
    {
        //debugger;

        //this.cities = [];
        //this.cities.push({ label: 'New York', value: 'New York' });
        //this.cities.push({ label: 'Rome', value: 'Rome' });
        //this.cities.push({ label: 'London', value: 'London' });
        //this.cities.push({ label: 'Istanbul', value: 'Istanbul' });
        //this.cities.push({ label: 'Paris', value: 'Paris' });
    }
    ngOnInit(): void
    {
         /* 
        get profile info
        */

        this.currentUserService.getLawyerProfileInfo().takeUntil(this.ngUnsubscribe)
            .subscribe(profileInfo => {
                this.profileInfo = profileInfo;
                console.log(this.profileInfo);
                this.buildForm();  
                this.profileInfo.selectedLawyerCity = this.profileInfo.selectedLawyerCity.map(({ value }) => value);
               
            },
            error => this.errorMessage = <any>error);   
    }

    buildForm(): void {
        this.lawyerProfilForm = this.fb.group({
            lawyerName: '',
            lawyerQualifications:  '',
            lawyerServices:  '',
            lawyerExperience:  '',
            lawyerFBUrl:  '',
            lawyerTwitter:  '',
            lawyerEmail:  '',
            lawyerPhone:  '',
            addressCompleteDetail:  '',
            addressSpecialInfo: '',
            selectedLawyerCity:  '',
        });  
    }
    ngOnDestroy() {
        // If subscribed, we must unsubscribe before Angular destroys the component.
        // Failure to do so could create a memory leak.
        this.ngUnsubscribe.next();
        this.ngUnsubscribe.complete();
    }
    save(): void
    {
       //Get select city from id
        let selectedCity = this.profileInfo.availableCity.filter(item =>
                           this.profileInfo.selectedLawyerCity.indexOf(item.value) >= 0);

        //console.log(selectedCity);
        
        //remove, empty array
        this.profileInfo.selectedLawyerCity = [];

        //again push in selected city..In ECMAScript 6, you can use the spread operator
        this.profileInfo.selectedLawyerCity.push(...selectedCity);

        this.currentUserService.updateLawyerProfileInfo(this.profileInfo)
            .subscribe(profileInfo =>
            {
                this.msgs = [];
                this.msgs.push({ severity: 'success', summary: 'Profile:', detail: 'Your data has been successfully saved' });         
                this.profileInfo.selectedLawyerCity = this.profileInfo.selectedLawyerCity.map(({ value }) => value);
            },
            error =>{
                this.errorMessage = <any>error
                this.msgs = [];
                this.msgs.push({ severity: 'error', summary: 'Profile:', detail: this.errorMessage });
            });  
    }

     onBasicUploadAuto(event) {
        this.msgs = [];
        this.msgs.push({ severity: 'info', summary: 'Success', detail: 'File Uploaded with Auto Mode' });
        //console.log(this.msgs);   
    }

    onBeforeSend(event)
    {
        let currentUserToken = JSON.parse(localStorage.getItem('currentUserToken'));
        if (currentUserToken && currentUserToken.access_token)
        {
            const authHeader = currentUserToken.access_token;
            event.xhr.setRequestHeader("Authorization", "Bearer " + authHeader);
        }
     }

    goBack(): void {
        this.location.back();
    }
}

//getLawyerProfileInfo
/* 
https://stackoverflow.com/questions/45082603/p-fileupload-does-not-work-more-than-once-primeng
http://lightswitchhelpwebsite.com/Blog/tabid/61/EntryId/4305/Implementing-PrimeNG-FileUpload-in-a-Net-Core-Application.aspx
*/

/* 
 buildForm(): void {
        this.lawyerProfilForm = this.fb.group({
            lawyerName: this.profileInfo? this.profileInfo.lawyerName:'',
            lawyerQualifications: this.profileInfo ? this.profileInfo.lawyerQualifications : '',
            lawyerServices: this.profileInfo ? this.profileInfo.lawyerServices : '',
            lawyerExperience: this.profileInfo ? this.profileInfo.lawyerExperience : '',
            lawyerFBUrl: this.profileInfo ? this.profileInfo.lawyerFBUrl : '',
            lawyerTwitter: this.profileInfo ? this.profileInfo.lawyerTwitter: '',
            lawyerEmail: this.profileInfo ? this.profileInfo.lawyerEmail : '',
            lawyerPhone: this.profileInfo ? this.profileInfo.lawyerPhone: '',
            addressCompleteDetail:  '',
            addressSpecialInfo: '',
            selectedLawyerCity: this.profileInfo ? this.profileInfo.selectedLawyerCity : '',
        });
*/