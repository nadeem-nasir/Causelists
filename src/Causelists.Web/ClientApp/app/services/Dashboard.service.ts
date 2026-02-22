import { Injectable } from '@angular/core';
import { HttpClient, HttpErrorResponse, HttpHeaders, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs/Observable';
import 'rxjs/add/observable/throw';
import 'rxjs/add/operator/catch';
import 'rxjs/add/operator/do';
import 'rxjs/add/operator/map';
import 'rxjs/add/operator/toPromise';
import { ICase, ICauseList, IClient, ICaseCount, IClientsWithPendingAmount } from './interfaces';
import { NotificationService } from './notification.service';
import { Configuration } from './app.constants';
import { CurrentUserService } from './CurrentUser.service';

@Injectable()
export class DashboardService {
    private actionUrl: string;
    constructor(private _http: HttpClient, private _configuration: Configuration,
        private notificationService: NotificationService, private currentUserService: CurrentUserService) {
        this.actionUrl = this._configuration.ServerWithApiUrl + 'dashboard/';
    }
    getCasesCount(): Observable<ICaseCount[]> {
        return this._http.get<ICaseCount[]>(this.actionUrl + 'count')
            .catch(this.handleError);
    }
    getCase(caseDate:string): Observable<ICase[]> {
        //var options = ;

        return this._http.get<ICase[]>(this.actionUrl+caseDate)
            .catch(this.handleError);
    }

    getCauseList(): Observable<ICauseList[]> {
        
        return this._http.get<ICauseList[]>(this.actionUrl+'causelist')
            .catch(this.handleError);
    }

    getCaseSensitive(): Observable<ICase[]>{
    return this._http.get<ICase[]>(this.actionUrl + 'sensitive');
    }
    getCaseLatest(): Observable<ICase[]> {
        return this._http.get<ICase[]>(this.actionUrl + 'latest');
    }
    getCaseFilter(firstDate: string, pageNumber:string, pageSize:string): Observable<ICase[]> {
        var params = new HttpParams();
        params = params.append("caseDateFirst", firstDate);//.append("caseDateLast", lastDate);
        params = params.append("page", pageNumber);
        params = params.append("size", pageSize);
        return this._http.get<ICase[]>(this.actionUrl + 'casefilter', {params:params});
    }
    getCaseById(caseId: number): Observable<ICase> {
        return this._http.get<ICase>(this.actionUrl + caseId)
            .catch(this.handleError);
    }

    getClients(clientTypeId: number): Observable<IClient[]> {
        return this._http.get<IClient>(this.actionUrl + clientTypeId)
            .catch(this.handleError);
    }

    getClientsWithPendingAmount(): Observable<IClientsWithPendingAmount[]> {
        return this._http.get<IClientsWithPendingAmount>(this.actionUrl + 'clientswithpendingamount')
            .catch(this.handleError);
    }
    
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
