import { Injectable } from '@angular/core';
import { HttpClient, HttpErrorResponse, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs/Observable';
import 'rxjs/add/observable/throw';
import 'rxjs/add/operator/catch';
import 'rxjs/add/operator/do';
import 'rxjs/add/operator/map';
import 'rxjs/add/operator/toPromise';
import { IClient, IClientDepartment } from './interfaces';
import { NotificationService } from './notification.service';
import { Configuration } from './app.constants';

import { CurrentUserService } from './CurrentUser.service';

@Injectable()
export class ClientService
{
    private actionUrl: string;
    constructor(private _http: HttpClient, private _configuration: Configuration,
        private notificationService: NotificationService, private currentUserService: CurrentUserService)
    {
        this.actionUrl = this._configuration.ServerWithApiUrl + 'Client/';
    }
    getClient(): Observable<IClient[]>
    {

        //this.authenticationService.login('0763414956', 'tagga1234').subscribe();

        this.notificationService.printSuccessMessage('loading clients ....');
       
        return this._http.get<IClient[]>(this.actionUrl)
            //.do(data => console.log('All: ' + JSON.stringify(data)))
            .catch(this.handleError);
    }

    getClientById(Id: any): Observable<IClient> {

        //this.authenticationService.login('0763414956', 'tagga1234').subscribe();

        this.notificationService.printSuccessMessage('loading client ....');
        //console.log(Id);
        return this._http.get<IClient>(this.actionUrl + Id)
            //.do(data => console.log('All: ' + JSON.stringify(data)))
            .catch(this.handleError);
    }

    getClientByTypeId(clientTypeId: number):Observable<IClient[]>
    {
        return this._http.get<IClient[]>(this.actionUrl +'ClientType/'+ clientTypeId)
            .catch(this.handleError);
    }
    

    public createClient(client: IClient): Observable<IClient> {
        
        return this._http.post<IClient>(this.actionUrl, client).catch(this.handleError).catch(this.handleError);;;
    }

    // Observable or Promise

    public updateClient(client: IClient): Observable<IClient> {

        return this._http.put<IClient>(this.actionUrl, client).catch(this.handleError).catch(this.handleError);;;
    }

    public deleteClient(id: any): Observable<IClient[]> {
        return this._http.delete(this.actionUrl + id)
            .catch(this.handleError);
    }
    
    /* IClientDepartment*/
    public getClientDepartmentByClientId(clientId: number): Observable<IClientDepartment[]>
    {
        return this._http.get<IClientDepartment[]>(this.actionUrl + 'ClientDepartment/' + clientId)
            .catch(this.handleError);
    }
    public createClientDepartment(clientDepartment: IClientDepartment): Observable<IClientDepartment>
    {
        return this._http.post<IClientDepartment>(this.actionUrl + 'ClientDepartment/', clientDepartment).catch(this.handleError);;
    }
    /* IClientDepartment*/

    getClientPageList(pageNumber: number, pageSize: number): Observable<IClient[]>
    {
        return this._http.get<IClient[]>(this.actionUrl + pageNumber + '/' + pageSize)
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