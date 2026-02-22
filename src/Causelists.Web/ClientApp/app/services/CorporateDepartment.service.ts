import { Injectable } from '@angular/core';
import { HttpClient, HttpErrorResponse, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs/Observable';
import 'rxjs/add/observable/throw';
import 'rxjs/add/operator/catch';
import 'rxjs/add/operator/do';
import 'rxjs/add/operator/map';
import 'rxjs/add/operator/toPromise';
import { ICorporateDepartment, ICorporateDepartmentContact, ICase } from './interfaces';
import { NotificationService } from './notification.service';
import { Configuration } from './app.constants';

import { CurrentUserService } from './CurrentUser.service';

@Injectable()
export class CorporateDepartmentService
{
    private actionUrl: string;
    constructor(private _http: HttpClient, private _configuration: Configuration,
        private notificationService: NotificationService, private currentUserService: CurrentUserService)
    {
        this.actionUrl = this._configuration.ServerWithApiUrl + 'CorporateDepartments/';
    }
    getCorporateDepartmentAndContact(): Observable<ICorporateDepartment[]>
    {

        //this.authenticationService.login('0763414956', 'tagga1234').subscribe();

        this.notificationService.printSuccessMessage('loading departments ....');
       
        return this._http.get<ICorporateDepartment[]>(this.actionUrl)
            //.do(data => console.log('All: ' + JSON.stringify(data)))
            .catch(this.handleError);
    }

    getCorporateDepartment(): Observable<ICorporateDepartment[]> {     
        return this._http.get<ICorporateDepartment[]>(this.actionUrl +'Department/')
            .catch(this.handleError);
    }

    getCorporateDepartmentById(Id: any): Observable<ICorporateDepartment> {

        //this.authenticationService.login('0763414956', 'tagga1234').subscribe();

        //this.notificationService.printSuccessMessage('loading department ....');
        //console.log(Id);
        return this._http.get<ICorporateDepartment>(this.actionUrl + Id)
            //.do(data => console.log('All: ' + JSON.stringify(data)))
            .catch(this.handleError);
    }

    getCorporateDepartmentByTypeId(Id: number):Observable<ICorporateDepartment[]>
    {
        return this._http.get<ICorporateDepartment[]>(this.actionUrl + Id)
            .catch(this.handleError);
    }
    

    public createDepartment(department: ICorporateDepartment): Observable<ICorporateDepartment> {
        
        return this._http.post<ICorporateDepartment>(this.actionUrl, department).catch(this.handleError);;
    }

    // Observable or Promise

    public updateCorporateDepartment(department: ICorporateDepartment): Observable<ICorporateDepartment> {

        return this._http.put<ICorporateDepartment>(this.actionUrl, department).catch(this.handleError);;
    }

    public deleteCorporateDepartment(id: any): Observable<ICorporateDepartment[]> {
        return this._http.delete(this.actionUrl + id)
            .catch(this.handleError);
    }

    getCorporateDepartmentsCases(pageNumber: number, pageSize: number, departmentId:number): Observable<ICase[]>
    {
        return this._http.get<ICase[]>(this.actionUrl + pageNumber + '/' + pageSize + '/' + departmentId)
            .catch(this.handleError);
    }


    /* ICorporateDepartmentDepartment*/
    //public getCorporateDepartmentContactById(departmentId: number): Observable<ICorporateDepartmentContact[]>
    //{
    //    return this._http.get<ICorporateDepartmentContact[]>(this.actionUrl + 'CorporateDepartmentContact/' + departmentId)
    //        .catch(this.handleError);
    //}
    /* ICorporateDepartmentDepartment*/
    private handleError(err: HttpErrorResponse) {
        // in a real world app, we may send the server to some remote logging infrastructure
        // instead of just logging it to the console
        let errorMessage = '';
        if (err.error instanceof Error) {
            // A department-side or network error occurred. Handle it accordingly.
            errorMessage = `An error occurred: ${err.error.message}`;
        } else {
            // The backend returned an unsuccessful response code.
            // The response body may contain clues as to what went wrong,
            errorMessage = `Server returned code: ${err.status}, error message is: ${err.message}`;
        }
       
        return Observable.throw(errorMessage);
    }
}