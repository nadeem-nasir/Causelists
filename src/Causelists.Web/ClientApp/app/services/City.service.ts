import { Injectable } from '@angular/core';
import { HttpClient, HttpErrorResponse, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs/Observable';
import 'rxjs/add/observable/throw';
import 'rxjs/add/operator/catch';
import 'rxjs/add/operator/do';
import 'rxjs/add/operator/map';
import 'rxjs/add/operator/toPromise';
import { ICity } from './interfaces';
import { NotificationService } from './notification.service';
import { Configuration } from './app.constants';
import { CurrentUserService } from './CurrentUser.service';

@Injectable()
export class CityService
{
    private actionUrl: string;
    constructor(private _http: HttpClient, private _configuration: Configuration,
        private notificationService: NotificationService, private currentUserService: CurrentUserService)
    {
        this.actionUrl = this._configuration.ServerWithApiUrl + 'City/';
    }
    getCity(): Observable<ICity[]>
    {

        //this.authenticationService.login('0763414956', 'tagga1234').subscribe();

        this.notificationService.printSuccessMessage('loading cities ....');
       
        return this._http.get<ICity[]>(this.actionUrl)
            //.do(data => console.log('All: ' + JSON.stringify(data)))
            .catch(this.handleError);
    }
    getCityById(Id:any): Observable<ICity> {

        //this.authenticationService.login('0763414956', 'tagga1234').subscribe();

        this.notificationService.printSuccessMessage('loading city ....');
        //console.log(Id);
        return this._http.get<ICity>(this.actionUrl+Id)
            //.do(data => console.log('All: ' + JSON.stringify(data)))
            .catch(this.handleError);
    }

    public updateCity(city: ICity): Observable<ICity>
    { 
        return this._http.put<ICity>(this.actionUrl, city);
    }

    // Observable or Promise

    public createCity(city: ICity): Observable<ICity> {
        //const headers = new HttpHeaders().set('Content-Type', 'application/json; charset=utf-8');
        return this._http.post<ICity>(this.actionUrl, city);
    }

    public deleteCity(id: any): Observable<ICity[]> {
        return this._http.delete(this.actionUrl+id)
            .map(this.extractData)
            .catch(this.handleError);
    }

    private extractData(res: Response) {
        let body = res.json();
        return body || {};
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