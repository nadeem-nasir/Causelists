import { Component, OnDestroy, OnInit, ElementRef, ViewChild } from '@angular/core';
import { HttpClient, HttpHandler, HttpHeaders, HttpParams } from '@angular/common/http';
import { FormGroup, FormBuilder, Validators, AbstractControl, ValidatorFn, FormArray } from "@angular/forms";
import { ActivatedRoute, Router } from '@angular/router';
import { Observable } from "rxjs/Observable";
import { Subject } from 'rxjs/Subject';
import { Location } from '@angular/common';
import 'rxjs/add/operator/map';
import 'rxjs/add/operator/switchMap';
import 'rxjs/add/operator/delay';
import "rxjs/add/operator/takeUntil";
import { ReplaySubject } from "rxjs/ReplaySubject";
import { ICaseNotes } from '../../services/interfaces';
import { CaseService } from '../../services/Case.service';
import { Message } from 'primeng/components/common/api';
import { Configuration } from '../../services/app.constants';

@Component({
    selector: 'case-notes-create',
    templateUrl: './case-notes-create.component.html'
})
export class CaseNotesCreateComponent {

    private ngUnsubscribe: Subject<void> = new Subject<void>();
    caseNoteForm: FormGroup;
    errorMessage: string;
    msgs: Message[] = [];
    progressValue: number = -1;
    filesToUpload: Array<File>;
    selectedFileNames: string[] = [];
    caseNotesModel: ICaseNotes;
    caseId: number;

    image: any;
    @ViewChild('caseInfoFile') caseInfoFile;
    constructor(private location: Location,
        private fb: FormBuilder,
        private router: Router,
        private caseService: CaseService,
        private _configuration: Configuration,
        private route: ActivatedRoute, private http: HttpClient) {
        this.filesToUpload = [];
        this.selectedFileNames = [];

    }
    ngOnInit() {
        this.route.queryParams.subscribe(params => {
            this.caseId = Number.parseInt(params['Id']);
        });
        this.caseNoteForm = this.fb.group({
            noteDescriptions: '',
        });
    }
    ngOnDestroy() {
        // If subscribed, we must unsubscribe before Angular destroys the component.
        // Failure to do so could create a memory leak.
        this.ngUnsubscribe.next();
        this.ngUnsubscribe.complete();
    }

    goBack(): void {
        this.location.back();
    }

    /* New code */
    save(): void {
        const formModel = this.caseNoteForm.value;
        this.caseNotesModel = this.caseNoteForm.value as ICaseNotes;
        this.caseNotesModel.caseId = this.caseId;
        this.caseNotesModel.noteId = 0;
        const fileBrowser = this.caseInfoFile.nativeElement;
        let currentUserToken = JSON.parse(localStorage.getItem('currentUserToken'));
        if (fileBrowser.files) {
            const formData = new FormData();
            this.progressValue = 10;
            for (var i = 0; i < this.filesToUpload.length; i++) {
                formData.append('noteFiles', this.filesToUpload[i], this.filesToUpload[i].name);
            }
            formData.append('noteDescriptions', this.caseNotesModel.noteDescriptions);
            formData.append('caseId', this.caseNotesModel.caseId.toString());
            formData.append('noteId', this.caseNotesModel.noteId.toString());
            const xhr = new XMLHttpRequest();
            xhr.open('POST', this._configuration.ServerWithApiUrl + 'CaseNote/', true);
            xhr.setRequestHeader('Authorization', 'Bearer ' + currentUserToken.access_token);
            xhr.upload.onprogress = (e) => {
                var percentComplete = Math.ceil((e.loaded / e.total) * 100);
                this.progressValue = percentComplete

            };
            xhr.onload = () => {
                if (xhr.status === 201 || xhr.status === 200) {
                    this.msgs = [];
                    this.msgs.push({ severity: 'success', summary: 'Notes:', detail: 'Your data has been successfully saved' });
                    this.caseInfoFile.nativeElement.value = "";
                    this.selectedFileNames = [];
                    this.filesToUpload = [];
                    this.progressValue = -1;
                    this.caseNoteForm.reset();
                } else {
                    var resp = JSON.parse(xhr.response);
                    //console.log(xhr.response);
                    this.msgs = [];
                    this.msgs.push({ severity: 'error', summary: 'upload files :', detail: resp.message });
                    this.progressValue = -1;
                }
            };
            xhr.onerror = () => {
                var resp = JSON.parse(xhr.response);
                this.msgs = [];
                this.msgs.push({ severity: 'error', summary: 'upload files :', detail: resp.message });
                this.progressValue = -1;
            };
            xhr.send(formData);
        }
        else {
            this.msgs = [];
            this.msgs.push({ severity: 'error', summary: 'upload files :', detail: 'please select valid file' });
        }
    }

    fileChangeEvent(fileInput: any) {
        //Clear Uploaded Files result message      
        this.filesToUpload = <Array<File>>fileInput.target.files;
        for (let i = 0; i < this.filesToUpload.length; i++) {
            this.selectedFileNames.push(this.filesToUpload[i].name);
        }
    }

    cancelUpload() {
        this.filesToUpload = [];
        this.caseInfoFile.nativeElement.value = "";
        this.selectedFileNames = [];
    }
}
/*end new code  */


/* 
https://sudiptach.wordpress.com/2017/07/02/upload-multiple-files-using-angular-4-web-api-csharp/
*/

 //for (let file of this.filesToUpload)
            //{
            //    if (file)
            //    {
            //        formData.append('noteFiles', file);
            //    }
            //}








    //public readFile(fileToRead: File): Observable<MSBaseReader> {
    //    let base64Observable = new ReplaySubject<MSBaseReader>(1);

    //    let fileReader = new FileReader();
    //    fileReader.onload = event => {
    //        base64Observable.next(fileReader.result);
    //    };
    //    fileReader.readAsDataURL(fileToRead);

    //    return base64Observable;
    //}
    //base64Observable: ReplaySubject<MSBaseReader> = new ReplaySubject<MSBaseReader>(1);
    //onUpload(event) {
    //    for (let file of event.files)
    //    {          
    //        let contenido;
    //        let fr = new FileReader();
    //        fr.onload = (e) => {
    //            contenido = fr.result;
    //            console.log(contenido);
    //        };
    //        fr.readAsText(file);
    //        console.log(fr.result);
    //        //this.fileList.push(file[0]);
    //        this.uploadedFiles.push(file);
    //    }
    //}

    //onClear(event) {
    //    //this.uploadedFiles = this.uploadedFiles.filter(item => item.name !== event.file.name);
    //}
    //save(): void {
    //    //const formModel = this.caseNoteForm.value;
    //    this.caseNotesModel = this.caseNoteForm.value as ICaseNotes;
    //    this.caseNotesModel.noteId = 0;
    //    this.caseNotesModel.caseId = this.caseId;
    //    //this.caseNotesModel.noteFiles = [];
    //    //this.caseNotesModel.noteCreationDate = Date.UTC.toString();
    //    //this.caseNotesModel.noteFiles = this.fileList;
    //    //const formData = new FormData();
    //    //let body: FormData = new FormData();

    //    //let fileBrowser = this.fileInput.nativeElement;
    //    //let reader = new FileReader();
    //    //if (fileBrowser.files)
    //    //{
    //    //    for (let file of fileBrowser.files)
    //    //    {
    //    //        console.log(file);
    //    //        reader.readAsDataURL(file);
    //    //        console.log(reader.result.split(',')[1]);
    //    //        this.caseNotesModel.noteFiles.push(reader.result.split(',')[1]);
    //    //    }

    //    //}
    //    //console.log(this.fileInput.files);
    //    let reader = new FileReader();
    //    for (let file of this.fileInput.files)
    //    {
    //        //console.log(file);
    //        reader.readAsText(file);
    //        console.log(reader.result);
    //        //this.caseNotesModel.noteFiles.push(reader.result);
    //    }
    //    //    formData.append(file.name, file);

    //    //let fi = this.fileInput.nativeElement;
    //    //console.log(fi);
    //    //this.caseNotesModel.noteFiles.push(this.uploadedFiles);
    //    //console.log(formData);
    //    this.caseService.createCaseNotes(this.caseNotesModel).takeUntil(this.ngUnsubscribe).subscribe(caseNoteInfo => {

    //        this.msgs = [];
    //        this.msgs.push({ severity: 'success', summary: 'CaseNotes:', detail: 'Your data has been successfully saved' });
    //    },
    //        error => {
    //            this.errorMessage = <any>error;
    //            this.msgs = [];
    //            this.msgs.push({ severity: 'error', summary: 'CaseNotes:', detail: this.errorMessage });
    //        });
    //}
    //onChange($event): void {


    //    let fileList: FileList = $event.target.files;

    //    let file: File = fileList[0];
    //    let body: FormData = new FormData();

    //    body.append("caseId", this.caseId.toString());
    //    body.append("noteId", "0");
    //    body.append("noteDescriptions", this.caseNoteForm.controls["noteDescriptions"].value.toString());
    //    body.append("noteFiles", file, file.name);
    //    //files: FormData;
    //    //noteCreationDate: string;
    //    //noteFiles: string[];

    //    console.log(body);
    //    //body.append("UploadFile", file, "somename");

    //    let headers: HttpHeaders = new HttpHeaders();
    //    headers.delete("Content-Type");
    //    headers.append("enctype", "multipart/form-data");
    //    headers.append("Accept", "application/json");
    //    //let _options = { headers: new HttpHeaders({ 'Content-Type': 'application/json' }) };
    //    let _options = { headers: headers };
    //    this.http.post('http://localhost:51790/api/CaseNote/CreateNC', body, _options)
    //        //.map(res => res.json()).catch(error => Observable.throw(error))
    //            .subscribe(data=>console.log(data), error=>console.log(error))
    //}
    //onFileChange(event) {
    //    let reader = new FileReader();
    //    if (event.target.files && event.target.files.length > 0) {
    //        let file = event.target.files[0];
    //        reader.readAsDataURL(file);
    //        reader.onload = () => {
    //            this.caseNoteForm.get('noteFiles').setValue({
    //                filename: file.name,
    //                filetype: file.type,
    //                value: reader.result.split(',')[1]
    //            })
    //        };
    //    }
    //}



/* 
caseId: number;
    noteId: number;
    noteDescriptions: string;
    noteCreationDate: string;
    noteFiles: any[];
*/
//noteDescriptions: "test", notesFiles
    //onBeforeSend(event)
    //{
    //    let currentUserToken = JSON.parse(localStorage.getItem('currentUserToken'));
    //    if (currentUserToken && currentUserToken.access_token) {
    //        const authHeader = currentUserToken.access_token;
    //        event.xhr.setRequestHeader("Authorization", "Bearer " + authHeader);
    //    }
    //}
    //console.log(this.uploadedFiles);
        ////form.clear();