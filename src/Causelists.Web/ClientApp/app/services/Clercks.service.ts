import { Injectable } from '@angular/core';
import { HttpClient, HttpErrorResponse, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs/Observable';
import 'rxjs/add/observable/throw';
import 'rxjs/add/operator/catch';
import 'rxjs/add/operator/do';
import 'rxjs/add/operator/map';
import 'rxjs/add/operator/toPromise';
import { IClerck, IClerckResetPassword } from './interfaces';
import { NotificationService } from './notification.service';
import { Configuration } from './app.constants';

import { CurrentUserService } from './CurrentUser.service';

@Injectable()
export class ClerckService
{
    private actionUrl: string;
    constructor(private _http: HttpClient, private _configuration: Configuration,
        private notificationService: NotificationService, private currentUserService: CurrentUserService)
    {
        this.actionUrl = this._configuration.ServerWithApiUrl + 'Clerck/';
    }
    getClerck(): Observable<IClerck[]>
    {

        //this.authenticationService.login('0763414956', 'tagga1234').subscribe();

        this.notificationService.printSuccessMessage('loading clerks ....');
       
        return this._http.get<IClerck[]>(this.actionUrl)
            //.do(data => console.log('All: ' + JSON.stringify(data)))
            .catch(this.handleError);
    }

    getClerckById(Id: any): Observable<IClerck> {

        //this.authenticationService.login('0763414956', 'tagga1234').subscribe();

        this.notificationService.printSuccessMessage('loading clerk ....');
        //console.log(Id);
        return this._http.get<IClerck>(this.actionUrl + Id)
            //.do(data => console.log('All: ' + JSON.stringify(data)))
            .catch(this.handleError);
    }

    // Observable or Promise

    public createClerck(clerck: IClerck): Observable<IClerck> {
        //const headers = new HttpHeaders().set('Content-Type', 'application/json; charset=utf-8');
        return this._http.post<IClerck>(this.actionUrl, clerck).catch(this.handleError);;
    }

    public updateClerck(clerck: IClerck): Observable<IClerck> {
        //const headers = new HttpHeaders().set('Content-Type', 'application/json; charset=utf-8');
        return this._http.put<IClerck>(this.actionUrl, clerck).catch(this.handleError);;
    }

    public resetPasswordClerck(clerck: IClerckResetPassword): Observable<IClerckResetPassword>
    {
        return this._http.put<IClerckResetPassword>(this.actionUrl +'Password/', clerck).catch(this.handleError);;
    }

    public deleteClerck(id: any): Observable<IClerck[]> {
        return this._http.delete(this.actionUrl + id)
                        .catch(this.handleError);
    }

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
        
        return Observable.throw(errorMessage);
    }
}