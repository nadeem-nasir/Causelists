import { NgModule } from '@angular/core';
import { LawyerCasesModule } from './modules/lawyer.case.module';
import { CorporateClientsModule } from './modules/corporate.clients.module';
import { NotificationService } from './services/notification.service';
import { CurrentUserService } from './services/CurrentUser.service';
import { AppRoutingModule } from './modules/app-routing.module';
import { AppComponent } from './components/app/app.component';

@NgModule({
    declarations: [
        //LawyerCasesModule,
        //CorporateClientsModule, 
        //AppComponent
    ],
    providers: [
        NotificationService, CurrentUserService,
    ],
    imports: [    
        AppRoutingModule,
        LawyerCasesModule,   
        CorporateClientsModule,
    ],
    exports: []
})
export class AppModuleShared
{

}

//import { CalendarModule } from 'primeng/components/calendar/calendar';
//import { SharedModule } from 'primeng/primeng';
//import { BrowserAnimationsModule } from '@angular/platform-browser/animations';
//CoreModule,
        //RouterModule.forRoot([
        //    { path: '', redirectTo: 'home', pathMatch: 'full' },
        //    { path: 'home', component: HomeComponent },
        //    { path: 'dailycauselists', component: DailyCauselistsComponent },
        //    { path: 'news-list', component: NewsListComponent },
        //    { path: '**', redirectTo: 'home' }
        //])
//AppComponent,
        //HeaderComponent,
        //HomeComponent,
        //DailyCauselistsComponent, 
        //NewsListComponent
//const routes: Routes = [
//    { path: '', redirectTo: 'home', pathMatch: 'full' },
//    { path: 'home', component: HomeComponent},
//    { path: 'dailycauselists', component: DailyCauselistsComponent },
//    { path: '**', redirectTo: 'home' }
//];
//import { CommonModule } from '@angular/common';
//import { FormsModule } from '@angular/forms';
//import { HttpClientModule } from '@angular/common/http';
//import { RouterModule } from '@angular/router';

//import { AppComponent } from './components/app/app.component';

//import { HeaderComponent } from './components/shared/header/header.component';

//import { DailyCauselistsComponent } from './components/lawyer-case/dailyCauselists.component';

//import { HomeComponent } from './components/home/home.component';

//import { NewsListComponent } from './components/news/news-list.component';

//import { Configuration } from './services/app.constants';
////services 
//import { NewsService } from './services/News.service';

//Module 
//import { CoreModule } from './modules/core.module';

