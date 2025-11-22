import {HttpClient, HttpHeaders, HttpResponse} from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import {tap} from 'rxjs/operators';

@Injectable({
  providedIn: 'root',
})
export class ApiService {

  constructor(private _http: HttpClient) { }

  get<Type>(apiUrl: string): Observable<Type> {
    return this._http.get<Type>(apiUrl);
  }

  delete<Type>(apiUrl: string): Observable<Type> {
    const headers = new HttpHeaders()
      .set('Content-Type', 'application/json')
      .set('Accept', '*/*');
    return this._http.delete<Type>(apiUrl, {headers: headers});
  }

  getPdf(apiUrl: string): Observable<HttpResponse<Blob>> {
    const headers = new HttpHeaders()
      .set('Content-Type', 'application/json')
      .set('Accept', 'application/pdf');
    return this._http.get<Blob>(apiUrl, {headers: headers, observe: 'response', responseType: 'blob' as 'json' })
      .pipe(tap(
      data => {
        let fileName: string = 'report.pdf';
        const contentDisposition: string = data.headers.get('Content-Disposition');
        if (contentDisposition) {
          const fileNameRegex: RegExp = /filename[^;=\n]*=((['"]).*?\2|[^;\n]*)/;
          const matches: RegExpExecArray = fileNameRegex.exec(contentDisposition);
          if (matches != null && matches[1]) {
            fileName = matches[1].replace(/['"]/g, '');
          }
        }
        const downloadURL = window.URL.createObjectURL(data.body);
        const link = document.createElement('a');
        link.href = downloadURL;
        link.download = fileName;
        link.click();
      },
    ));
  }

  post<Type>(apiUrl: string, entity: any): Observable<Type> {
    const headers = new HttpHeaders()
      .set('Content-Type', 'application/json')
      .set('Accept', '*/*');
    return this._http.post<Type>(apiUrl, entity, {headers: headers});
  }
  put<Type>(apiUrl: string, entity: any): Observable<Type> {
    const headers = new HttpHeaders()
      .set('Content-Type', 'application/json')
      .set('Accept', '*/*');
    return this._http.put<Type>(apiUrl, entity, {headers: headers});
  }
}
