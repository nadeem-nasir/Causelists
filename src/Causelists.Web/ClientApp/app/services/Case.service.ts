import { Injectable } from '@angular/core';
import { HttpClient, HttpErrorResponse, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs/Observable';
import 'rxjs/add/observable/throw';
import 'rxjs/add/operator/catch';
import 'rxjs/add/operator/do';
import 'rxjs/add/operator/map';
import 'rxjs/add/operator/toPromise';
import { ICase, ICauseList, ICaseChangeCourt, IClientsWithPendingAmount, ICaseNotes } from './interfaces';
import { NotificationService } from './notification.service';
import { Configuration } from './app.constants';
import { CurrentUserService } from './CurrentUser.service';

import * as Moment from "moment";
import { HttpRequest } from "@angular/common/http";
import { HttpEventType } from "@angular/common/http";
import { HttpResponse } from "@angular/common/http";
import { Http, RequestOptions, Headers } from '@angular/http';
//import { applyOperation } from 'fast-json-patch'
//var jsonpatch = require('fast-json-patch');
@Injectable()
export class CaseService {
    uploadProgress: number;
  
    private actionUrl: string;
    private   actionUrlNote:string;
    constructor(private _http: HttpClient, private _configuration: Configuration,
        private notificationService: NotificationService, private currentUserService: CurrentUserService) {
        this.actionUrl = this._configuration.ServerWithApiUrl + 'Case/';
        this.actionUrlNote = this._configuration.ServerWithApiUrl + 'CaseNote/';
    }

    getCase(): Observable<ICase[]> {
        
        return this._http.get<ICase[]>(this.actionUrl)
            .catch(this.handleError);
    }

    getCasePageList(pageNumber: number, pageSize: number): Observable<ICase[]>
    {     
        return this._http.get<ICase[]>(this.actionUrl+pageNumber +'/'+pageSize)
            .catch(this.handleError);
    }

    getCauseList(): Observable<ICauseList[]>
    {
        //var nextDate = new Date();
       // console.log(new Date());
        return this._http.get<ICauseList[]>(this.actionUrl + 'causelist'+'/'+new Date().toISOString())
            .catch(this.handleError);
    }

    getPendingCaseList(): Observable<ICauseList[]> {
        
        return this._http.get<ICauseList[]>(this.actionUrl + 'casePendingNextDate' + '/' + new Date().toISOString())
            .catch(this.handleError);
    }

    getCaseByCourtId(courtId: number): Observable<ICase[]>
    {
        return this._http.get<ICase[]>(this.actionUrl +'Court/'+ courtId)
            .catch(this.handleError);
    }


    getCaseById(caseId: number): Observable<ICase> {
        return this._http.get<ICase>(this.actionUrl + caseId)
            .catch(this.handleError);
    }

    public createCase(caseinfo: ICase): Observable<ICase> {
       
        return this._http.post<ICase>(this.actionUrl, caseinfo)
            .catch(this.handleError);
    }

    //update full case 
    updateCaseInfo(caseinfo: ICase): Observable<number>
    {
        return this._http.put(this.actionUrl, caseinfo)
            .catch(this.handleError);
    }

    changeCaseCourt(caseinfo: ICaseChangeCourt): Observable<number>
    {
        return this._http.put(this.actionUrl +'Court/', caseinfo)
            .catch(this.handleError);
    }
    updateProceedingAndNextDate(causeListinfo: ICauseList): Observable<number>
    {

        var patchDocument = [
            { op: "replace", path: "/caseNextDate", value: causeListinfo.caseNewNextDate?Moment(causeListinfo.caseNewNextDate).format("YYYY-MM-DDTHH:mm:ss.SSS[Z]"):null},
                             { op: "replace", path: "/caseProceeding", value: causeListinfo.caseProceeding}
                            ];

        
        return this._http.patch(this.actionUrl +'PatchCaseHearing/'+ causeListinfo.caseId, patchDocument)
            .catch(this.handleError);
    }

    getClientsWithPendingAmount(): Observable<IClientsWithPendingAmount[]>
    {
        return this._http.get<IClientsWithPendingAmount>(this.actionUrl + 'Client/')
            .catch(this.handleError);
    }

    UpdateCaseWithPendingAmount(causeinfo: IClientsWithPendingAmount): Observable<number>
    {
        return this._http.put(this.actionUrl + 'Client/', causeinfo)
            .catch(this.handleError);
    }


    markCaseASClose(causeinfo: ICauseList): Observable<number>
    {
       
        return this._http.put(this.actionUrl + 'MarkCaseClose/', causeinfo)
            .catch(this.handleError);
    }


    public deleteCase(id: any): Observable<number>
    {
        return this._http.delete(this.actionUrl + id)
            .catch(this.handleError);
    }

    

    /*method for notes  */

    public createCaseNotes(caseNotes: ICaseNotes): Observable<ICaseNotes> {
        
        return this._http.post<ICaseNotes>(this.actionUrlNote, caseNotes, )
        .catch(this.handleError);
    }

    public getCaseNotes(caseId:number): Observable<ICaseNotes[]>
    {
        return this._http.get<ICaseNotes[]>(this.actionUrlNote + 'Case/'+ caseId)
            .catch(this.handleError);
    }

    public deleteCaseNotes(id: any): Observable<number> {
        return this._http.delete(this.actionUrlNote + id)
            .catch(this.handleError);
    }

    NotifyCaseStatusByCaseId(caseId: number): Observable<void> {
        return this._http.get<void>(this.actionUrl + 'NotificationByCase/' + caseId)
            .catch(this.handleError);
    }

    NotifyCaseStatusByClientId(clientId: number): Observable<void>
    {
        return this._http.get<void>(this.actionUrl + 'NotificationByClient/' +clientId)
            .catch(this.handleError);
    }


    /*end for methods notes  */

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


//let formData: FormData = new FormData();
        //caseNotes.files = new FormData();
        //if (caseNotes.noteFiles.length > 0) {
        //    caseNotes.noteFiles.forEach(file => {
        //        console.log(file);
        //        caseNotes.files.append('files', file, file.name);
        //    });


        //}

//let input = new FormData();
        //input.append("noteId", caseNotes.noteId.toString());
        //input.append("caseId", caseNotes.caseId.toString());
        //input.append("noteDescriptions", caseNotes.noteDescriptions);
        //input.append("noteFiles", caseNotes.noteFiles[0]);
        //caseNotes.noteFiles.forEach(item => {
        //    input.append("noteFiles", item);
        //});
       /* 
        for (let file of event.files) {
            this.fileList.push(file);
            this.uploadedFiles.push(file);
        }
        */
        //for (let i = 0; i < caseNotes.noteFiles.length; i++) {
        //    -            formData.append(this.name, this.files[i], this.files[i].name);
        //const formData = new FormData();

        //for (let file of caseNotes.noteFiles)
        //    formData.append("file", file, file.name);

        //const req = new HttpRequest('POST', this.actionUrlNote, formData, {
        //    reportProgress: true,
        //});

        //this._http.request(req).subscribe(event => {
        //    if (event.type === HttpEventType.UploadProgress)
        //        this.uploadProgress = Math.round(100 * event.loaded / event.total);
        //    else if (event instanceof HttpResponse)
        //        console.log('Files uploaded!');
        //});
        //return null;
