import { HttpInterceptor, HttpHandler, HttpRequest, HttpEvent, HttpResponse, HttpErrorResponse } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Router } from '@angular/router';
import { Observable, of, Subject } from 'rxjs';
import { catchError, switchMap, take, finalize, filter } from 'rxjs/operators';
import { environment } from '../../../environments/environment';
import { AuthenticationService } from '../services/auth.service';

@Injectable()
export class AuthHandler implements HttpInterceptor {
    isRefreshingToken: boolean;
    tokenSubject$: any = new Subject();
    constructor(private authService: AuthenticationService) {}

intercept(
    request: HttpRequest<any>,
    next: HttpHandler,
    ): Observable<HttpEvent<any>> {

        if (this.isRequestAllowed(request)) {
            return next.handle(request);
        }

        if (!this.authService.isAuthenticated() && this.authService.isNotLoggedOut()) {
            return this.refreshToken(request, next);
        }
      
        return next.handle(this.setHeaders(request));
    }
      
    private refreshToken(req: HttpRequest<any>, next: HttpHandler): Observable<any>  {
        if (!this.isRefreshingToken) {
            this.isRefreshingToken = true;
            this.tokenSubject$.next(null);
    
            return this.authService.updateToken().pipe(
                take(1),
                switchMap((res: boolean) => {
                if (res) {
                  this.tokenSubject$.next(true);
                  return next.handle(this.setHeaders(req));
                }
                    this.authService.redirectToLogin();
                    return of(null);
                }),
                catchError(() => {
                    return of(null);
                }),
                finalize(() => this.isRefreshingToken = false));
        }
      
        return this.tokenSubject$.pipe(
            filter((res: boolean) => res !== null),
            take(1),
            switchMap(() => {
              return next.handle(this.setHeaders(req));
        }));
    }
      
    private isRequestAllowed(request: HttpRequest<any>): boolean {
        return request.url.startsWith(environment.CognitoUrl);
    }


    private setHeaders(req: HttpRequest<any>){
        const token = localStorage.getItem("taia_id_token");
            req = req.clone({
                headers: req.headers.set(
                'authorization', `Bearer ${token}`
                )
            });
        return req;
    }

}