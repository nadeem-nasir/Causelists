//IToDoList
import { Component, OnDestroy, OnInit } from '@angular/core';
import { IToDoList } from '../../services/interfaces';
import { ToDoListService } from '../../services/ToDoList.service';
import { FormGroup, FormBuilder, Validators, AbstractControl, ValidatorFn, FormArray } from "@angular/forms";
import { ActivatedRoute, Router } from '@angular/router';
import 'rxjs/add/operator/map';
import 'rxjs/add/operator/switchMap';
import 'rxjs/add/operator/delay';
import "rxjs/add/operator/takeUntil";
import { Subject } from 'rxjs/Subject';
import { Location } from '@angular/common';

import { Message } from 'primeng/components/common/api';
import * as Moment from "moment";

@Component({
    selector: 'todo-create',
    templateUrl: 'todo-list-create.component.html'
})

export class ToDoListCreateComponent implements OnInit, OnDestroy {

    private ngUnsubscribe: Subject<void> = new Subject<void>();
    todoListForm: FormGroup;
    public todoList: IToDoList;
    errorMessage: string;
    msgs: Message[] = [];
    constructor(private route: ActivatedRoute,
        private router: Router,
        private fb: FormBuilder,
        private location: Location,
        private toDoListService: ToDoListService) {
    }
    ngOnInit() {
        this.todoListForm = this.fb.group({
            toDoListId: 0,
            toDoListName: ['', [Validators.required, Validators.minLength(3)]],
            toDoListDescriptions: '',
            toDoListReminderDateTime: '',
            toDoListDeletedDateTime: null,
        });
    }
    ngOnDestroy() {
        // If subscribed, we must unsubscribe before Angular destroys the component.
        // Failure to do so could create a memory leak.
        this.ngUnsubscribe.next();
        this.ngUnsubscribe.complete();
    }
   
    save(): void {
        const formModel = this.todoListForm.value; 

        if (formModel.toDoListReminderDateTime)
        {
            formModel.toDoListReminderDateTime = Moment(formModel.toDoListReminderDateTime).format("YYYY-MM-DDTHH:mm:ss.SSS[Z]");
        }
        if (formModel.toDoListId == null)
        {
            formModel.toDoListId = 0;
        }
        //console.log(formModel);
        this.toDoListService.createToDoList(formModel as IToDoList ).takeUntil(this.ngUnsubscribe).subscribe(todoList => {
            //this.todoList = todoList;
            this.msgs = [];
            this.msgs.push({ severity: 'success', summary: 'ToDoList:', detail: 'Your data has been successfully saved' });

            //clear the form
            this.todoListForm.reset();
        },
            error => {
                this.errorMessage = <any>error
                this.msgs = [];
                this.msgs.push({ severity: 'error', summary: 'ToDoList:', detail: this.errorMessage });
            });
    }
    goBack(): void {
        this.location.back();
    }
}

/*
//date formating
https://stackoverflow.com/questions/28277272/convert-system-date-to-iso-format-using-momentjs
 console.log(Moment(formModel.toDoListReminderDateTime).format("YYYY-MM-DDTHH:mm:ss.SSS[Z]"));
//console.log(formModel.toDoListReminderDateTime);
        //var isoDate = formModel.toDoListReminderDateTime as Date;

        //console.log(isoDate);
        //console.log(isoDate.toLocaleString());
        //console.log(isoDate.toISOString());
        //console.log(isoDate.toLocaleDateString());
formModel.toDoListReminderDateTime = Moment(formModel.toDoListReminderDateTime).format("YYYY-MM-DDTHH:mm:ss.SSS[Z]");
*/