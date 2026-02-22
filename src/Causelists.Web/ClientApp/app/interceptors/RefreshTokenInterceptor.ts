import { Injectable, Injector } from '@angular/core';
import { HttpEvent, HttpInterceptor, HttpHandler, HttpRequest, HttpErrorResponse, HttpClient } from '@angular/common/http';
//import { environment } from './../../environments/environment';
import { Observable } from 'rxjs/Rx';

@Injectable()
export class RefreshTokenInterceptor implements HttpInterceptor {

    constructor(private injector: Injector) { }

    intercept(request: HttpRequest<any>, next: HttpHandler): Observable<HttpEvent<any>>
    {
        return next.handle(request).catch((errorResponse: HttpErrorResponse) => {
            const error = (typeof errorResponse.error !== 'object') ? JSON.parse(errorResponse.error) : errorResponse;

            if (errorResponse.status === 401) //&& error.error === 'token_expired'
            {
                //console.log(error);
                const http = this.injector.get(HttpClient);
                let currentUserToken = JSON.parse(localStorage.getItem('currentUserToken'));
                //console.log(currentUserToken);
                //console.log(currentUserToken.refresh_token);
                var refreshTokenRequest =
                    {
                        grantType: "refresh_token", refreshToken: currentUserToken.refresh_token
                    };
                let url = 'Account/Token'               
                return http.post<any>(url, refreshTokenRequest)
                    .flatMap(tokenResponse => {
                        //console.log(tokenResponse);
                        localStorage.setItem('currentUserToken', JSON.stringify(tokenResponse.data));
                        //const token = JSON.parse(tokenResponse.data); 
                        const authHeader = tokenResponse.data.access_token
                        //console.log(authHeader);
                        const cloneRequest = request.clone({ setHeaders: { 'Authorization': 'Bearer ' + authHeader  } });
                        return next.handle(cloneRequest);
                    });
            }
            return Observable.throw(errorResponse);
        });

    }
}