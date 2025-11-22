import { HttpInterceptor, HttpHandler, HttpRequest, HttpEvent, HttpResponse, HttpErrorResponse } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable, of, throwError } from 'rxjs';
import { tap, catchError } from 'rxjs/operators';
import { NbToastrService } from '@nebular/theme';

@Injectable()
export class HttpReponseHandler implements HttpInterceptor {
    constructor(public toasterService: NbToastrService) {}
intercept(
    req: HttpRequest<any>,
    next: HttpHandler,
    ): Observable<HttpEvent<any>> {
        return next.handle(req).pipe(
            tap( evt => {
                if ( evt instanceof HttpResponse && evt.status === 200 && req.method !== 'GET' ) {
                    this.toasterService.success('Operation successful', 'Success');
                }
            }),
        );
    }
}
