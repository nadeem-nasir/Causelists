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
    selector: 'todo-edit',
    templateUrl: 'todo-list-edit.component.html'
})

export class ToDoListEditComponent implements OnInit, OnDestroy {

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
        this.route.queryParams.subscribe(params => {
            this.toDoListService.getToDoListById(Number.parseInt(params['Id']))
                .subscribe(todoList => {
                    this.todoList = todoList;
                    this.buildForm();
                });
        });
    }

    buildForm(): void {
        this.todoListForm = this.fb.group({
            toDoListId: this.todoList.toDoListId,
            toDoListName: [this.todoList.toDoListName, [Validators.required, Validators.minLength(3)]],
            toDoListDescriptions: this.todoList.toDoListDescriptions,
            toDoListReminderDateTime: this.todoList.toDoListReminderDateTime? Moment(this.todoList.toDoListReminderDateTime).toDate():'', 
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
        this.toDoListService.updateToDoList(formModel as IToDoList).subscribe(todoList => {
            this.msgs = [];
            this.msgs.push({ severity: 'success', summary: 'ToDoList:', detail: 'Your data has been successfully saved' });
            //this.todoList = todoList;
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