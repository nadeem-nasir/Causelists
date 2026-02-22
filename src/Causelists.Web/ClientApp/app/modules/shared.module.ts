/*
The SharedModule should contain common components/ pipes / directives 
and also export commonly used Angular modules (like "CommonModule" from "@angular/common" for *ngIf directive).
You should have "dumb components" in SharedModule.
*/
//import { RouterModule } from '@angular/router';
import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule } from '@angular/forms';
import { FormsModule } from '@angular/forms';
//import { LawyerProfileComponent } from '../components/lawyer-profile/lawyer-profile.component'

@NgModule({
    imports: [
        CommonModule,
        ReactiveFormsModule,  
    ],
    declarations: [
        //LawyerProfileComponent
    ],
    exports: [
        CommonModule,
        ReactiveFormsModule,
        FormsModule,
        //LawyerProfileComponent, 
    ]
})
export class SharedModule { }

//RouterModule.forRoot([
        //    { path: 'lawyer-profile', component: LawyerProfileComponent },
        //    { path: '**', redirectTo: 'home' }
        //])
////import { StarComponent } from './star.component';
//StarComponent
//StarComponent,
//LawyerProfileComponent