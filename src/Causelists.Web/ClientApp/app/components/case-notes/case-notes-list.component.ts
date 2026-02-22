import { Component, OnInit, OnDestroy, ViewChild } from '@angular/core';
import { ICaseNotes } from '../../services/interfaces';
import { CaseService } from '../../services/Case.service';
import "rxjs/add/operator/takeUntil";
import { Subject } from 'rxjs/Subject';
import { Location, DatePipe  } from '@angular/common';
import { PaginatorModule, Paginator } from 'primeng/components/paginator/paginator';
import { DataTableModule, DataTable } from 'primeng/components/datatable/datatable';
import { LazyLoadEvent } from 'primeng/components/common/lazyloadevent';
import { ButtonModule, DialogModule, Dialog } from 'primeng/primeng';
import { ActivatedRoute, Router } from '@angular/router';
import { DomSanitizer } from '@angular/platform-browser';
import { Message } from 'primeng/components/common/api';
@Component({
    selector: 'case-notes-list',
    templateUrl: './case-notes-list.component.html',
})
export class CaseNotesListComponent implements OnInit {
    errorMessage: string;
    caseNotes: ICaseNotes[] = [];
    private ngUnsubscribe: Subject<void> = new Subject<void>();
    @ViewChild('dataTable') dataTable: DataTable;
    @ViewChild('paginator') paginator: Paginator;
    display: boolean = false;
    caseId: number;
    msgs: Message[] = [];
    constructor(private _caseService: CaseService,
        private location: Location, private route: ActivatedRoute,
        private domSanitizer: DomSanitizer)
    {
        //debugger;
    }
        
    ngOnInit(): void {
        this.route.queryParams.subscribe(params => {
            this.caseId = Number.parseInt(params['Id']);
            this._caseService.getCaseNotes(this.caseId).takeUntil(this.ngUnsubscribe)
                .subscribe(caseNotes => {
                    this.caseNotes = caseNotes;
                    //console.log(this.caseNotes);
                },
                error => this.errorMessage = <any>error);
        });    
    }

    ngOnDestroy()
    {
        // If subscribed, we must unsubscribe before Angular destroys the component.
        // Failure to do so could create a memory leak.
        this.ngUnsubscribe.next();
        this.ngUnsubscribe.complete();
    }

    goBack(): void
    {
        this.location.back();
    }

    downloadBase64(contentType, url, pictureFilename)
    {
        console.log(url);
        let baseImage = new Image;
        baseImage.setAttribute('crossOrigin', 'anonymous');
        baseImage.src = url

        var canvas = document.createElement("canvas");
        canvas.width = baseImage.width;
        canvas.height = baseImage.height;
        var ctx = canvas.getContext("2d");
        ctx.drawImage(baseImage, 0, 0);
        var dataURL = canvas.toDataURL();
        console.log(dataURL);

        var b64toBlob = require('b64-to-blob');
        var base64result = dataURL.split(',')[1];
        var blob = b64toBlob(base64result, contentType);
        var blobUrl = URL.createObjectURL(blob);
        // Make the download process
        let a = window.document.createElement("a");
        a.href = blobUrl;
        a.download = pictureFilename;
        document.body.appendChild(a);
        a.click()
        document.body.removeChild(a);      
    }

    ngOnDelete(id: any): void {
        this._caseService.deleteCaseNotes(id).takeUntil(this.ngUnsubscribe).subscribe(caseinfo => {
            this.caseNotes = this.caseNotes.filter(item => item.noteId != id);
            this.msgs = [];
            this.msgs.push({ severity: 'success', summary: 'Courts:', detail: 'Your data has been successfully deleted' });
        }, error => {
            this.errorMessage = <any>error
            this.msgs = [];
            this.msgs.push({ severity: 'error', summary: 'Courts:', detail: this.errorMessage });
        });
    }
}

//http://brianflove.com/2017/07/21/migrating-to-http-client/