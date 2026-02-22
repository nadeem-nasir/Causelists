import { NgModule } from '@angular/core';
//import { BrowserModule } from '@angular/platform-browser';
import { NoopAnimationsModule } from '@angular/platform-browser/animations';
import { AppModuleShared } from './app.module.shared';
import { AppComponent } from './components/app/app.component';
import { HTTP_INTERCEPTORS, HttpClientModule } from '@angular/common/http';
import { AddHttpHeaderInterceptor } from './interceptors/AddHttpHeaderInterceptor';
import { RefreshTokenInterceptor } from './interceptors/RefreshTokenInterceptor';
@NgModule({
    bootstrap: [ AppComponent ],
    imports: [
        /*BrowserModule*/
        NoopAnimationsModule,
        AppModuleShared
    ],
    providers: [
        { provide: 'ORIGIN_URL', useValue: location.origin },
        {
            provide: HTTP_INTERCEPTORS,  useClass: AddHttpHeaderInterceptor,    multi: true,
        },
        {
            provide: HTTP_INTERCEPTORS, useClass: RefreshTokenInterceptor, multi: true
        }
    ]
})
export class AppModule {
}

/* Error: BrowserModule has already been loaded. If you need access to common directives such as NgIf and NgFor from a lazy loaded module, import 
https://stackoverflow.com/questions/39286667/browsermodule-has-already-been-loaded-error

*/