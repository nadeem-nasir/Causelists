import { Injectable } from '@angular/core';
import { HttpClient, HttpErrorResponse, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs/Observable';
import 'rxjs/add/observable/throw';
import 'rxjs/add/operator/catch';
import 'rxjs/add/operator/do';
import 'rxjs/add/operator/map';
import 'rxjs/add/operator/toPromise';
import { IOrganization } from './interfaces';
import { NotificationService } from './notification.service';
import { Configuration } from './app.constants';
import { CurrentUserService } from './CurrentUser.service';

@Injectable()
export class OrganizationService {
    private actionUrl: string;
    constructor(private _http: HttpClient, private _configuration: Configuration,
        private notificationService: NotificationService, private currentUserService: CurrentUserService) {
        this.actionUrl = this._configuration.ServerWithApiUrl + 'organizations/';
    }
    getOrganization(): Observable<IOrganization[]> {

        //this.authenticationService.login('0763414956', 'tagga1234').subscribe();

        this.notificationService.printSuccessMessage('loading cities ....');

        return this._http.get<IOrganization[]>(this.actionUrl)
            //.do(data => console.log('All: ' + JSON.stringify(data)))
            .catch(this.handleError);
    }
    getOrganizationById(Id: any): Observable<IOrganization> {

        //this.authenticationService.login('0763414956', 'tagga1234').subscribe();

        this.notificationService.printSuccessMessage('loading city ....');
        //console.log(Id);
        return this._http.get<IOrganization>(this.actionUrl + Id)
            //.do(data => console.log('All: ' + JSON.stringify(data)))
            .catch(this.handleError);
    }

    public updateOrganization(organization: IOrganization): Observable<IOrganization> {
        return this._http.put<IOrganization>(this.actionUrl, organization).catch(this.handleError);;
    }

    // Observable or Promise

    public createOrganization(organization: IOrganization): Observable<IOrganization> {
        //const headers = new HttpHeaders().set('Content-Type', 'application/json; charset=utf-8');
        return this._http.post<IOrganization>(this.actionUrl, organization).catch(this.handleError);;
    }

    public deleteOrganization(id: any): Observable<IOrganization[]> {
        return this._http.delete(this.actionUrl + id)
            .map(this.extractData)
            .catch(this.handleError);
    }

    private extractData(res: Response) {
        let body = res.json();
        return body || {};
    }

    public joinOrganization(organization: IOrganization): Observable<number> {
        return this._http.put<number>(this.actionUrl + 'JoinOrganization/', organization).catch(this.handleError);;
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