import { Component, OnDestroy, OnInit } from '@angular/core';
import { ICurrentUserInfo } from '../../services/interfaces';
import { CurrentUserService } from '../../services/CurrentUser.service';
import { ActivatedRoute, Router } from '@angular/router';
@Component({
    selector: 'body',
    templateUrl: './app.component.html' 
})
export class AppComponent implements OnInit
{
    errorMessage: string;
    currentUserInfo: ICurrentUserInfo;
    isCurrentUserLawyersOrClerk: boolean = false;
    isCurrentUserCorporateClient: boolean = false;
    currentUserFullName: string = '';
    isDisplayPurchaseMessage: boolean = false;
    constructor(private _CurrentUserService: CurrentUserService,
        private router: Router)
    { 
    }
    ngOnInit(): void
    {
        this._CurrentUserService.getCurrentUserInfo()
            .subscribe(userInfo => {
                localStorage.removeItem('currentUserInfo');
                this.currentUserInfo = userInfo;
                this.isCurrentUserLawyersOrClerk = userInfo.isCurrentUserLawyersOrClerk;
                this.isCurrentUserCorporateClient = userInfo.isCurrentUserCorporateClient;
                this.currentUserFullName = userInfo.currentUserFullName;
                this.isDisplayPurchaseMessage = userInfo.isDisplayPurchaseMessage;
                localStorage.setItem('currentUserInfo', JSON.stringify(this.currentUserInfo));
            },
            error => this.errorMessage = <any>error);  

        

    }
}

//if (this.isCurrentUserCorporateClient)
        //{
        //    this.router.navigate(['/clients-home']); 
        //}
// remove user from local storage to log user out
        //localStorage.removeItem('currentUserToken');
       // console.log('logut');
        //this.router.navigate(['home']);
       // this.router.navigateByUrl(this._configuration.ServerWithApiUrl);