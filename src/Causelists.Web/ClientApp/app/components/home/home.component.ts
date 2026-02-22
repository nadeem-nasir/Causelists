import { Component, OnDestroy, OnInit } from '@angular/core';
import "rxjs/add/operator/takeUntil";
import { Subject } from 'rxjs/Subject';
import { Location } from '@angular/common'; 
import { ActivatedRoute, Router } from '@angular/router';
import { ICurrentUserInfo } from '../../services/interfaces';
import { CurrentUserService } from '../../services/CurrentUser.service';
import { Message } from 'primeng/components/common/api';
@Component({
    selector: 'home',
    templateUrl: './home.component.html'
})
export class HomeComponent
{
    private ngUnsubscribe: Subject<void> = new Subject<void>();
    errorMessage: string;
    msgs: Message[] = [];
    constructor(private router: Router, private _currentUserService: CurrentUserService)
    {   
        var currentUserInfo = JSON.parse(localStorage.getItem('currentUserInfo')) as ICurrentUserInfo;
        if (currentUserInfo.isCurrentUserCorporateClient)
        {
            //console.log('redirect');
            this.router.navigate(['/clients-home']); 
        }
    }

    //logout(): void
    //{
    //    console.log('logout');
    //    this._currentUserService.logout().takeUntil(this.ngUnsubscribe).subscribe(d => {

    //    // remove user from local storage to log user out
    //    localStorage.removeItem('currentUserToken');
    //    localStorage.removeItem('currentUserInfo');
    //    window.location.href = "/Account/Login";

    //    }, error => {
    //        this.errorMessage = <any>error
    //        //this.msgs = [];
    //        //this.msgs.push({ severity: 'error', summary: 'Courts:', detail: this.errorMessage });
    //    });
    //}

    //goBack(): void
    //{
    //    console.log('goback');
    //}
}
