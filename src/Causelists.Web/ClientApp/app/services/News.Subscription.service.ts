import { Injectable } from '@angular/core';
import { HttpClient, HttpErrorResponse, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs/Observable';
import 'rxjs/add/observable/throw';
import 'rxjs/add/operator/catch';
import 'rxjs/add/operator/do';
import 'rxjs/add/operator/map';
import { INewsLetterSubscription } from './interfaces';
import { NotificationService } from './notification.service';
import { Configuration } from './app.constants';
@Injectable()
export class NewsSubscriptionService
{
    private actionUrl: string;
    constructor(private _http: HttpClient, private _configuration: Configuration,
        private notificationService: NotificationService)
    {
           this.actionUrl = this._configuration.ServerWithApiUrl + 'NewsLettersSubscription/';
    }
    getNewsLetterSubscription(): Observable<INewsLetterSubscription[]> {

        this.notificationService.printSuccessMessage('loading news subscriptions ....');
        return this._http.get<INewsLetterSubscription[]>(this.actionUrl)
            //.do(data => console.log('All: ' + JSON.stringify(data)))
            .catch(this.handleError);
    }

    getNewsSubById(Id: any): Observable<INewsLetterSubscription> {

        //this.authenticationService.login('0763414956', 'tagga1234').subscribe();

        this.notificationService.printSuccessMessage('loading news letter subscription ....');
        //console.log(Id);
        return this._http.get<INewsLetterSubscription>(this.actionUrl + Id)
            //.do(data => console.log('All: ' + JSON.stringify(data)))
            .catch(this.handleError);
    }

    updateNewsSub(news: INewsLetterSubscription): Observable<INewsLetterSubscription> {
        return this._http.put<INewsLetterSubscription>(this.actionUrl, news);
    }
    //public
    public createNewsSubscription(news: INewsLetterSubscription): Observable<INewsLetterSubscription> {
        //const headers = new HttpHeaders().set('Content-Type', 'application/json; charset=utf-8');
        //console.log(news);
        return this._http.post<INewsLetterSubscription>(this.actionUrl, news);
    }

    public deleteNewsSubscription(id: any): Observable<INewsLetterSubscription[]> {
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


/* 
const headers = new HttpHeaders()
        .set('Content-Type', 'application/x-www-form-urlencoded')
        .set('Authorization', 'Basic loremlorem');


*/