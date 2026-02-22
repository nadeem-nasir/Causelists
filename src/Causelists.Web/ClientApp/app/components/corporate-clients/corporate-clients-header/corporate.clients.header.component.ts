import { Component, OnInit } from '@angular/core';
import { CurrentUserService } from '../../../services/CurrentUser.service';
import { ICurrentUserInfo } from '../../../services/interfaces';
@Component({
    selector: 'corporate-clients-shared-header',
    templateUrl: './corporate.clients.header.component.html'
})
export class CorporateClientsHeaderComponent implements OnInit {
    errorMessage: string;
    currentUserInfo: ICurrentUserInfo;
    constructor(private _CurrentUserService: CurrentUserService)
    {

    }
    ngOnInit(): void {

        this.currentUserInfo = JSON.parse(localStorage.getItem('currentUserInfo')) as ICurrentUserInfo;
    }

    logout(event: Event) {
        // Prevents browser following the link
        //event.preventDefault(); 
        this._CurrentUserService.logout();
    }
}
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