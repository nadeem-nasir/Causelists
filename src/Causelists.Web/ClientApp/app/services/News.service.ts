import { Injectable } from '@angular/core';
import { HttpClient, HttpErrorResponse, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs/Observable';
import 'rxjs/add/observable/throw';
import 'rxjs/add/operator/catch';
import 'rxjs/add/operator/do';
import 'rxjs/add/operator/map';
import 'rxjs/add/operator/toPromise';
import { INews } from './interfaces';
import { NotificationService } from './notification.service';
import { Configuration } from './app.constants';
import { CurrentUserService } from './CurrentUser.service';

@Injectable()
export class NewsService
{
    private actionUrl: string;
    constructor(private _http: HttpClient, private _configuration: Configuration,
        private notificationService: NotificationService, private currentUserService: CurrentUserService)
    {
        this.actionUrl = this._configuration.ServerWithApiUrl + 'News/';
    }
    getNews(): Observable<INews[]>
    {

        //this.authenticationService.login('0763414956', 'tagga1234').subscribe();

        this.notificationService.printSuccessMessage('loading news ....');
       
        return this._http.get<INews[]>(this.actionUrl)
            //.do(data => console.log('All: ' + JSON.stringify(data)))
            .catch(this.handleError);
    }

    getNewsById(Id: any): Observable<INews>
    {

        //this.authenticationService.login('0763414956', 'tagga1234').subscribe();

        this.notificationService.printSuccessMessage('loading news ....');
        console.log(Id);
        return this._http.get<INews>(this.actionUrl + Id)
            //.do(data => console.log('All: ' + JSON.stringify(data)))
            .catch(this.handleError);
    }


    // Observable or Promise

    public createNews(news: INews): Observable<INews> {

        //const headers = new HttpHeaders().set('Content-Type', 'application/json; charset=utf-8');
        //{ headers: headers } 
        return this._http.post<INews>(this.actionUrl, news );
    }

    public updateNews(news: INews): Observable<INews> {

        //const headers = new HttpHeaders().set('Content-Type', 'application/json; charset=utf-8');
        //{ headers: headers } 
        return this._http.put<INews>(this.actionUrl, news);
    }


    public deleteNews(id: any): Observable<INews[]> {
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



 //createNews(news: INews): Observable<INews>
    //{

    //    //let headers = new Headers({ 'Content-Type': 'application/json' });
    //    //let options = new RequestOptions({ headers: headers });

    //    //return this._http.post(this.actionUrl, news)
    //    //    //.map(this.extractData)
    //    //    //.toPromise()
    //    //    //.then(response => response as INews)
    //    //    .catch(this.handleError);
    // }


/* 

this.http.get('https://jsonplaceholder.typicode.com/posts/1')
     .map(res => res.json()).subscribe(res => {
        this.person = res;
     });
*/

//http://lightswitchhelpwebsite.com/Blog/tabid/61/EntryId/4312/An-Angular-4-DotNetCore-2-0-Example-With-Application-Shell-and-Authentication.aspx
//const body =
        //    {
        //        NewsTitle: "News from postman",
        //        NewsShort: "Short news from postmen",
        //        newsFull: "NewsFull from post man",
        //        newsPublished: "True",
        //        newsCreatedOnUtc: "2017-10-01T22:00:00.000Z",
        //        NewsStartDateUtc: "2017-10-01T22:00:00.000Z",
        //        NewsEndDateUtc: "2017-10-01T22:00:00.000Z"

        //    }