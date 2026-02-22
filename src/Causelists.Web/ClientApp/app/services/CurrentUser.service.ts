import { Injectable } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
//import { Http, Headers, Response } from '@angular/http';
import { HttpClient, HttpErrorResponse, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs/Observable';
import 'rxjs/add/operator/map';
import { Configuration } from './app.constants';
import { Location } from '@angular/common';
import 'rxjs/add/observable/of';
import 'rxjs/add/operator/delay';
import { Subject } from 'rxjs/Subject';
import { ICurrentUserInfo, ILawyerProfile, IUpdateUserPurchaseInfo, IUserTokenResponse, IUserRefreshToken  } from './interfaces';
import { HttpRequest } from "@angular/common/http";
//import { NotificationService } from './notification.service';
 


@Injectable()
export class CurrentUserService
{
    /*
    private _http: HttpClient, private _configuration: Configuration
    */
    private actionUrl: string;
    //public authTokenNew: string = 'new_auth_token';
    private ngUnsubscribe: Subject<void> = new Subject<void>();
    constructor(private _http: HttpClient,
                private router: Router,
                private _configuration: Configuration, private location: Location,)
    {

        this.actionUrl = this._configuration.ServerWithApiUrl + 'Account/';
    }

    //cachedRequests: Array<HttpRequest<any>> = [];

    //public collectFailedRequest(request): void {
    //    this.cachedRequests.push(request);
    //}

    //public retryFailedRequests(): void {
    //    // retry the requests. this method can
    //    // be called after the token is refreshed
    //}

    getCurrentUserInfo(): Observable<ICurrentUserInfo>
    {  
        return this._http.get<ICurrentUserInfo>(this.actionUrl)
            //.do(data => console.log('All: ' + JSON.stringify(data)))
            .catch(this.handleError);
    }

    
    /* Lawyer profile*/

    getLawyerProfileInfo(): Observable<ILawyerProfile>
    {
        let url = this._configuration.ServerWithApiUrl + 'lawyers/'
        return this._http.get<ILawyerProfile>(url)
                .catch(this.handleError);
    }

    updateLawyerProfileInfo(lawyerProfile: ILawyerProfile):Observable<void>
    {
        let url = this._configuration.ServerWithApiUrl + 'lawyers/'
        return this._http.put(url, lawyerProfile)
            .catch(this.handleError);

    }
    /*end Lawyer profile */

    updateUserPurchaseInfo(userPurchaseInfo: IUpdateUserPurchaseInfo): Observable<void>
    {
        let url = this._configuration.ServerWithApiUrl + 'Account/'
        return this._http.post(url, userPurchaseInfo)
            .catch(this.handleError);
    }
    logout(): Observable<void>
    {
        let url = this._configuration.Server + 'Account/Logout'
        console.log(url);
        return this._http.get(url)
            .catch(this.handleError);   
    }

    // remove user from local storage to log user out
        //localStorage.removeItem('currentUserToken');
        //localStorage.removeItem('currentUserInfo');
        //window.location.href = "/Account/Login";
    //refreshToken(): Observable<IUserTokenResponse>
    //{      
    //    let currentUserToken = JSON.parse(localStorage.getItem('currentUserToken'));
    //    var refreshTokenRequest =
    //        {
    //        grantType: "refresh_token", refreshToken: currentUserToken.refresh_token
    //        };

    //    let url = 'Account/Token'
    //    return this._http.post<IUserTokenResponse>(url, refreshTokenRequest); //.takeUntil(this.ngUnsubscribe).subscribe(tokenResponse =>
        //{
        //    console.log(tokenResponse);
        //    if (tokenResponse && tokenResponse.message === "OK")
        //    {
        //        localStorage.setItem('currentUserToken', JSON.stringify(tokenResponse.data));
        //        this.authTokenNew = tokenResponse.data.access_token;
                
        //    }
        //    else
        //    {
        //        this.logout();

        //    }
        //},
        //    error =>
        //    {

        //        this.logout();


        //    });        
        //return Observable.of(this.authTokenNew).delay(200);     
    //}

    //getAuthToken()
    //{
    //    let currentUserToken = JSON.parse(localStorage.getItem('currentUserToken'));
    //    if (currentUserToken && currentUserToken.access_token)
    //    {
    //       return currentUserToken.access_token;
    //    }
    //}

    private handleError(err: HttpErrorResponse)
    {
        // in a real world app, we may send the server to some remote logging infrastructure
        // instead of just logging it to the console
        let errorMessage = '';
        if (err.error instanceof Error) {
            // A client-side or network error occurred. Handle it accordingly.
            errorMessage = `An error occurred: ${err.error.message}`;
        } else {
            // The backend returned an unsuccessful response code.
            // The response body may contain clues as to what went wrong,
            errorMessage = `Server returned code: ${err.status}, error message is: ${err.message}`;
        }
        
        return Observable.throw(errorMessage);
    }
 }

/* 
//const headers = this._configuration.getHttpHeaders();
        //const currentUserToken = JSON.parse(localStorage.getItem('currentUserToken'));
        //todo: check current usser
        //console.log(currentUserToken);
        //console.log(currentUserToken.access_token);

            //const headers = new HttpHeaders().set('Content-Type', 'application/json; charset=utf-8')
            //    .set('Authorization', 'Bearer ' + currentUserToken.access_token);
        //{ headers: headers }
          //  console.log(headers)

        //console.log(headers);

*/
    /*
    login(username: string, password: string)
    {
        return this._http.post(this._configuration.ServerWithApiUrl + 'Account/Token', { UserName: username, Password: password, GrantType: 'password', ClientId: 'causelistsListcauselistsListcauselistsListClientId', ClientSecret: 'causelistsListcauselistsListcauselistsListSecret' })
            .map((response: IUserTokenResponse) =>
            {             
                // login successful if there's a jwt token in the response
               // let user = response.json();
                if (response && response.Message === "OK")
                {
                    // store user details and jwt token in local storage to keep user logged in between page refreshes
                    localStorage.setItem('currentUser', JSON.stringify(response.Data));
                    console.log(response.Data);
                }
            }).catch(this.handleError);
    }
    */
    //logout()
    //{
        // remove user from local storage to log user out
        //localStorage.removeItem('currentUserToken');
       // console.log('logut');
        //this.router.navigate(['home']);
       // this.router.navigateByUrl(this._configuration.ServerWithApiUrl);
        /*
        Some other methods for routing...
         this.router.navigate(['login']);
         this._router.navigate(['Home']);   
         {queryParams: { returnUrl: state.url }});
        // get return url from route parameters or default to '/'
        //this.returnUrl = this.route.snapshot.queryParams['returnUrl'] || '/';
        //this.router.navigateByUrl(this.returnUrl);
        */

    //}
    /*
    private handleError(err: HttpErrorResponse) {
        // in a real world app, we may send the server to some remote logging infrastructure
        // instead of just logging it to the console
        let errorMessage = '';
        if (err.error instanceof Error) {
            // A client-side or network error occurred. Handle it accordingly.
            errorMessage = `An error occurred: ${err.error.message}`;
        } else {
            // The backend returned an unsuccessful response code.
            // The response body may contain clues as to what went wrong,
            errorMessage = `Server returned code: ${err.status}, error message is: ${err.message}`;
        }
        console.error(errorMessage);
        return Observable.throw(errorMessage);
    }
    */
//}
//this.router.navigate(['/login'], { queryParams: { returnUrl: state.url }});
//CurrentUserService