import { Injectable } from '@angular/core';
import { HttpClient, HttpErrorResponse, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs/Observable';
import 'rxjs/add/observable/throw';
import 'rxjs/add/operator/catch';
import 'rxjs/add/operator/do';
import 'rxjs/add/operator/map';
import 'rxjs/add/operator/toPromise';
import { ICaseSchedule, ICaseScheduleType } from './interfaces';
import { NotificationService } from './notification.service';
import { Configuration } from './app.constants';
import { CurrentUserService } from './CurrentUser.service';

import * as Moment from "moment";
import { HttpRequest } from "@angular/common/http";
import { HttpEventType } from "@angular/common/http";
import { HttpResponse } from "@angular/common/http";
@Injectable()
export class CaseScheduleService
{
    private actionUrl: string;
   
    constructor(private _http: HttpClient, private _configuration: Configuration,
        private notificationService: NotificationService, private currentUserService: CurrentUserService) {
        this.actionUrl = this._configuration.ServerWithApiUrl + 'CaseSchedule/';
        
    }
    
    getCaseSchedule(): Observable<ICaseSchedule[]>
    {

        return this._http.get<ICaseSchedule[]>(this.actionUrl)
            .catch(this.handleError);
    }

    getCaseScheduleType(): Observable<ICaseScheduleType[]>
    {

        return this._http.get<ICaseScheduleType[]>(this.actionUrl +'CaseScheduleType/')
            .catch(this.handleError);
    }

    getCaseScheduleByClientId(clientId: number): Observable<ICaseSchedule[]>
    {

        return this._http.get<ICaseSchedule[]>(this.actionUrl + 'ClientSchedule/' + clientId)
            .catch(this.handleError);
    }

    public createCaseSchedule(caseinfo: ICaseSchedule[]): Observable<ICaseSchedule>
    {

        return this._http.post<ICaseSchedule>(this.actionUrl, caseinfo)
            .catch(this.handleError);
    }

    //update full case 
    updateCaseScheduleInfo(caseinfo: ICaseSchedule): Observable<number>
    {
        return this._http.put(this.actionUrl, caseinfo)
            .catch(this.handleError);
    }

    public deleteCaseSchedule(id: any): Observable<ICaseSchedule[]>
    {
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