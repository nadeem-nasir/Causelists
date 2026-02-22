import { Injectable } from '@angular/core';
import { HttpClient, HttpErrorResponse, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs/Observable';
import 'rxjs/add/observable/throw';
import 'rxjs/add/operator/catch';
import 'rxjs/add/operator/do';
import 'rxjs/add/operator/map';
import 'rxjs/add/operator/toPromise';
import { ICaseHearingHistory} from './interfaces';
import { NotificationService } from './notification.service';
import { Configuration } from './app.constants';
import { CurrentUserService } from './CurrentUser.service';

//import { applyOperation } from 'fast-json-patch'
//var jsonpatch = require('fast-json-patch');
@Injectable()
export class CaseHearingHistoryService {
    private actionUrl: string;

    constructor(private _http: HttpClient, private _configuration: Configuration,
        private notificationService: NotificationService, private currentUserService: CurrentUserService) {
        this.actionUrl = this._configuration.ServerWithApiUrl + 'CaseHearingHistory/';
    }

    gtCaseHistoryPageList(caseId: number, pageNumber: number, pageSize: number): Observable<ICaseHearingHistory[]>
    {
        return this._http.get<ICaseHearingHistory[]>(this.actionUrl+caseId +'/'+ pageNumber + '/' + pageSize)
            .catch(this.handleError);
    }
        
    //update full case 
    updateHistoryInfo(caseHearingHistory: ICaseHearingHistory): Observable<number>
    {
        return this._http.put(this.actionUrl, caseHearingHistory)
            .catch(this.handleError);
    }

    public deleteHistory(id: any): Observable<ICaseHearingHistory>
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
