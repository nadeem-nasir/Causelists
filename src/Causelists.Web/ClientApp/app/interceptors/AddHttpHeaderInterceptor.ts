import
{
    HttpEvent, HttpInterceptor, HttpHandler, HttpRequest, HttpErrorResponse,
    HttpSentEvent, HttpHeaderResponse, HttpProgressEvent, HttpResponse, HttpUserEvent
} from '@angular/common/http';
import { Observable } from "rxjs/Observable";
import 'rxjs/add/operator/switchMap';
import { Injectable, Injector } from '@angular/core';
import { CurrentUserService } from '../services/CurrentUser.service';
import { Subject } from 'rxjs/Subject';
import { BehaviorSubject } from 'rxjs/BehaviorSubject';
import 'rxjs/add/operator/filter';
import 'rxjs/add/operator/take';
import 'rxjs/add/operator/mergeMap';
@Injectable()
export class AddHttpHeaderInterceptor implements HttpInterceptor
{
    private ngUnsubscribe: Subject<void> = new Subject<void>();
    currentUserService: CurrentUserService;
    isRefreshingToken: boolean = false;
    tokenSubject: BehaviorSubject<string> = new BehaviorSubject<string>(null);
    constructor(private injector: Injector)
    {
        //this.currentUserService = this.injector.get(CurrentUserService);
    }

    intercept(req: HttpRequest<any>, next: HttpHandler): Observable<HttpEvent<any>> {
        // Get the auth header from the service.
        let currentUserToken = JSON.parse(localStorage.getItem('currentUserToken'));
        //todo: check current usser 
        //console.log(currentUserToken.access_token);
        if (currentUserToken && currentUserToken.access_token)
        {
            const authHeader = currentUserToken.access_token;
            //console.log(authHeader);
            const clonedReq = req.clone({
                headers: req.headers.set('Authorization', 'Bearer ' + authHeader)
                    .set('Content-Type', 'application/json; charset=utf-8')
            });
            return next.handle(clonedReq);
        }
        else {
            return next.handle(req);
        }
    }
}


    //addToken(req: HttpRequest<any>): HttpRequest<any> {

    //    let currentUserToken = JSON.parse(localStorage.getItem('currentUserToken'));
    //    if (currentUserToken && currentUserToken.access_token) {

    //        //console.log(currentUserToken.access_token);
    //        //return currentUserToken.access_token;

    //        return req.clone({
    //            headers: req.headers.set('Authorization', 'Bearer ' + currentUserToken.access_token)
    //                .set('Content-Type', 'application/json; charset=utf-8')
    //        });
    //    }

       
    //}

    /*
    intercept(req: HttpRequest<any>, next: HttpHandler): Observable<HttpEvent<any>> {
        console.log('*An intercepted httpRequest*', req, 'st');
        //const authReq = this.authenticateRequest(req);
        //console.log('*Updated httpRequest*', authReq);
        return next.handle(this.addToken(req))
            .map((event: HttpEvent<any>) => {
                if (event instanceof HttpResponse) {
                    console.log('*An intercepted httpResponse*', event);
                    return event;
                }
            })
            .catch((error: any) => {
                if (error instanceof HttpErrorResponse) {
                    console.log(error.url);
                    console.log(error.status);
                    this.currentUserService = this.injector.get(CurrentUserService);

                    console.log(error.url.slice(- 13));
                    if (error.status === 401 || error.status === 403 && (error.url.slice(- 13) !== "Account/Token")) { //error.url !== environment.authEndpoint
                        this.currentUserService.refreshToken()
                            .flatMap((tokenResponse) => {
                                if (tokenResponse && tokenResponse.message === "OK") {
                                    localStorage.setItem('currentUserToken', JSON.stringify(tokenResponse.data));
                                    const authReqRepeat = this.addToken(req);


                                    console.log('*Repeating httpRequest*', authReqRepeat);
                                    return next.handle(authReqRepeat);

                                }


                            });
                    }
                } else {
                    return Observable.throw(error);
                }
            });

    }
    */
    //intercept(req: HttpRequest<any>, next: HttpHandler): Observable<HttpEvent<any>> {
    //    // Get the auth header from the service.
    //    let currentUserToken = JSON.parse(localStorage.getItem('currentUserToken'));
    //    //todo: check current usser 
    //    //console.log(currentUserToken.access_token);
    //    if (currentUserToken && currentUserToken.access_token) {
    //        const authHeader = currentUserToken.access_token;
    //        const clonedReq = req.clone({
    //            headers: req.headers.set('Authorization', 'Bearer ' + authHeader)
    //                .set('Content-Type', 'application/json; charset=utf-8')
    //        });
    //        return next.handle(clonedReq);
    //    }
    //    else {
    //        return next.handle(req);
    //    }
    //}   
//}
        //this.currentUserService = this.injector.get(CurrentUserService); 
        //let currentUserToken = JSON.parse(localStorage.getItem('currentUserToken'));
        //if (currentUserToken && currentUserToken.access_token) {
        //    return next.handle(this.addToken(req, this.currentUserService.getAuthToken()));
        //}

        //return next.handle(this.addToken(req, this.currentUserService.getAuthToken()));//.do((event: HttpEvent<any>) => {
        //    if (event instanceof HttpResponse) {
        //        // do stuff with response if you want
        //    }
        //}, (err: any) => {
        //    if (err instanceof HttpErrorResponse)
        //    {       
        //        if (err.status === 401)
        //        {
        //            this.currentUserService.collectFailedRequest(req);
        //            next.handle(null);
        //            var token =  this.currentUserService.refreshToken(); //.subscribe(token =>
        //            //{
        //                var collectRequest = this.currentUserService.cachedRequests[0];
        //                console.log(this.currentUserService.getAuthToken());
        //                console.log(collectRequest);
        //                console.log(token);
        //                return next.handle(this.addToken(collectRequest, this.currentUserService.getAuthToken()));

        //            //});
        //        }
        //    }
        //    });

    //}

    /*
    addToken(req: HttpRequest<any>, token: string): HttpRequest<any> {
        return req.clone({
            headers: req.headers.set('Authorization', 'Bearer ' + token)
                .set('Content-Type', 'application/json; charset=utf-8')
        });
    }

    handle400Error(error) {
        if (error && error.status === 400 && error.error && error.error.error === 'invalid_grant') {
            // If we get a 400 and the error message is 'invalid_grant', the token is no longer valid so logout.
            return this.currentUserService.logout();
        }
        return Observable.throw(error);
    }

    handle401Error(req: HttpRequest<any>, next: HttpHandler)
    {
        if (!this.isRefreshingToken)
        {
            this.isRefreshingToken = true;
            // Reset here so that the following requests wait until the token
            // comes back from the refreshToken call.
            this.tokenSubject.next(null);

            return this.currentUserService.refreshToken().do(
                 newToken =>
                {
                    if (newToken) {
                        this.tokenSubject.next(newToken);
                        return next.handle(this.addToken(req, newToken));
                    }
                    // If we don't get a new token, we are in trouble so logout.
                    return this.currentUserService.logout();;
                })
                //.catch(error => {
                //    // If there is an exception calling 'refreshToken', bad news so logout.
                //    return this.currentUserService.logout();;
                //})
                //.finally(() => {
                //    this.isRefreshingToken = false;
                //});
        } else {
            return this.tokenSubject
                .filter(token => token != null)
                .take(1)
                .switchMap(token => {
                    return next.handle(this.addToken(req, token));
                });
        }
    }
    intercept(req: HttpRequest<any>, next: HttpHandler): Observable<HttpSentEvent | HttpHeaderResponse | HttpProgressEvent | HttpResponse<any> | HttpUserEvent<any>> {
        // Get the auth header from the service.
        //let currentUserToken = JSON.parse(localStorage.getItem('currentUserToken'));
        //todo: check current usser 
        //console.log(currentUserToken.access_token);
        this.currentUserService = this.injector.get(CurrentUserService);
        return next.handle(this.addToken(req, this.currentUserService.getAuthToken()))
            .do((event: HttpEvent<any>) => {
                if (event instanceof HttpResponse) {
                    // do stuff with response if you want
                }
            }, (err: any) => {
                if (err instanceof HttpErrorResponse) {
                    if (err.status === 400) {
                        return this.handle400Error(err);
                    }
                    if (err.status === 401) {
                        return this.handle401Error(req, next);
                    }
                }
            });
            //.catch((error:any) => {
            //    if (error instanceof HttpErrorResponse) {
            //        switch ((<HttpErrorResponse>error).status) 
            //    {
            //            case 400:
            //                return this.handle400Error(error);
            //            case 401:
            //                return this.handle401Error(req, next);
            //        }
            //    } else {
            //        return Observable.throw(error);
            //    }
            //});

        /* New token method */

        /*end new token method  */

//}

//}

//https://www.intertech.com/Blog/angular-4-tutorial-handling-refresh-token-with-new-httpinterceptor/

//if (currentUserToken && currentUserToken.access_token)
        //{
        //    const authHeader = currentUserToken.access_token;
        //    const clonedReq = req.clone({
        //        headers: req.headers.set('Authorization', 'Bearer ' + authHeader)
        //            .set('Content-Type', 'application/json; charset=utf-8')
        //    }); 


/*
        
                .catch(error => {
                    if (error instanceof HttpErrorResponse) {

                        this.currentUserService = this.injector.get(CurrentUserService); // get it here within intercept
                        
                        if ((<HttpErrorResponse>error).status == 400 || (<HttpErrorResponse>error).status == 401 || (<HttpErrorResponse>error).status == 403)
                        {
                            //this.currentUserService.logout(); //Need to change later??


                                //case 400:
                                    //this.currentUserService.logout();
                                    console.log(error);
                                    //return this.handle400Error(error);
                                //case 401:
                                //    {
                                        //this.currentUserService.logout();
                                        this.currentUserService.refreshToken().takeUntil(this.ngUnsubscribe).subscribe(tokenResponse =>
                                        {
                                            console.log(tokenResponse);
                                            if (tokenResponse && tokenResponse.message === "OK")
                                            {
                                                localStorage.setItem('currentUserToken', JSON.stringify(tokenResponse.data));
        
                                                const authHeader = JSON.parse(JSON.stringify(tokenResponse.data));
                                                console.log(authHeader);
                                                console.log(authHeader.access_token);
                                                const clonedRequestRepeat = req.clone({
                                                    headers: req.headers.set('Authorization', 'Bearer ' + authHeader.access_token)
                                                        .set('Content-Type', 'application/json; charset=utf-8')
                                                });
                                                console.log(clonedRequestRepeat);
                                                return next.handle(clonedRequestRepeat);
                                            }                                
                                        },
                                            error =>
                                            {
                                                //console.log(<any>error);
                                              
                                                //this.currentUserService.logout();
                                                return Observable.throw(error);
                                                //llogout
                                                //this.errorMessage = <any>error
                                                //this.msgs = [];
                                                //this.msgs.push({ severity: 'error', summary: 'City:', detail: this.errorMessage });
                                            });
                                        //return this.handle401Error(req, next);
                                    //}
                            }//if error 
                            }
                            else  {
                            return Observable.throw(error);
                            }
                            
                    

                });//catch 
        
        */
            
       // }
        //else
        //{
        //    return next.handle (req);
        //}
    //}
//}

//https://www.code-sample.com/2017/08/angular-4-2-interceptors-set-http.html
//const headers = new HttpHeaders().set('Content-Type', 'application/json; charset=utf-8')
//    .set('Authorization', 'Bearer ' + currentUserToken.access_token);