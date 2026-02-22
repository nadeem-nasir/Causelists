import { Injectable, Inject , PLATFORM_ID } from '@angular/core';

@Injectable()
export class Configuration
{
    /* Local*/       
    public Server = 'http://localhost:58443/';
    public ApiUrl = 'api/';
    public ApiVersion = 'V1';
    public ServerWithApiUrl = this.Server + this.ApiUrl;  

    /*staging*/
    //public Server = 'http://www.test.causelist.info/';
    //public ApiUrl = 'api/';
    //public ApiVersion = 'V1';
    //public ServerWithApiUrl = this.Server + this.ApiUrl;


    /* Production*/
    //public Server = 'https://www.causelist.info/';
    //public ApiUrl = 'api/';
    //public ApiVersion = 'V1';
    //public ServerWithApiUrl = this.Server + this.ApiUrl;


    //http://www.test.causelist.info/dashboard
    //public Server = 'http://causelist.info/';
    //public ApiUrl = 'api/';
    //public ApiVersion = 'V1';
    //public ServerWithApiUrl = this.Server + this.ApiUrl;
    
    /*
    window.location.hostname;
    maybe use this instead of url
    only use name and method, short url . no need to use the host name like: http://causelist.info/
   */

    //import { HttpClient, HttpHeaders } from '@angular/common/http';
//import { isBrowser } from 'angular2-universal';
//import { isPlatformBrowser, isPlatformServer } from '@angular/common';
//import { Observable } from 'rxjs/Observable';
    /*
    constructor( @Inject(PLATFORM_ID) private platformId: Object) { }
    public getHttpHeaders(): HttpHeaders
    {
        if (isPlatformBrowser(this.platformId))
        {
            let currentUserToken = JSON.parse(localStorage.getItem('currentUserToken'));
            //todo: check current usser 
            console.log(currentUserToken.access_token);
            if (currentUserToken && currentUserToken.access_token) {
                const headers = new HttpHeaders().set('Content-Type', 'application/json; charset=utf-8')
                                                 .set('Authorization', 'Bearer ' + currentUserToken.access_token);
                
                console.log(headers);
                return headers;
            }
        }
    }
    */
}

