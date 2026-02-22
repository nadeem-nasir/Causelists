import { Component, OnInit } from '@angular/core';
import { CurrentUserService } from '../../../services/CurrentUser.service';
import { ICurrentUserInfo } from '../../../services/interfaces';
import "rxjs/add/operator/takeUntil";
import { Subject } from 'rxjs/Subject';

@Component({
    selector: 'shared-header',
    templateUrl: './header.component.html'
})
export class HeaderComponent implements OnInit
{
    errorMessage: string;
    currentUserInfo: ICurrentUserInfo;
    private ngUnsubscribe: Subject<void> = new Subject<void>();
    constructor(private _currentUserService: CurrentUserService )
    {
        
    }
    ngOnInit(): void
    {
        
        this.currentUserInfo = JSON.parse(localStorage.getItem('currentUserInfo')) as ICurrentUserInfo;
    }

    logout(): void {
        console.log('logout');
        this._currentUserService.logout().takeUntil(this.ngUnsubscribe).subscribe(d => {

            // remove user from local storage to log user out
            localStorage.removeItem('currentUserToken');
            localStorage.removeItem('currentUserInfo');
            window.location.href = "/Account/Login";

        }, error => {
            this.errorMessage = <any>error
            //this.msgs = [];
            //this.msgs.push({ severity: 'error', summary: 'Courts:', detail: this.errorMessage });
        });
    } 
}

//logout()
    //{
    //    console.log('11');
    //    // Prevents browser following the link
    //    //event.preventDefault(); 
    //    //this._CurrentUserService.logout();
    //}
//getCurrentUserInfo
//this._CurrentUserService.getCurrentUserInfo()
        //    .subscribe(currentUserInfo =>
        //    {
        //        localStorage.removeItem('currentUserInfo');
        //        this.currentUserInfo = currentUserInfo;
        //        //console.log(currentUserInfo);     
        //        localStorage.setItem('currentUserInfo', JSON.stringify(this.currentUserInfo));
        //    },
        //    error => this.errorMessage = <any>error);