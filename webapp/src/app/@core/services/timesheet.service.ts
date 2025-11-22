import { HttpResponse } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { ApiService } from './api.service';
import { TimesheetInfo } from '../models/ui-models/timesheet-info';

@Injectable({
  providedIn: 'root',
})
export class TimesheetService {

  apiUrl: string = `${environment.TaiaApiUrl}/Timesheets`;
  constructor(private _apiService: ApiService) { }

  getAllTimesheets(): Observable<TimesheetInfo[]> {
    return this._apiService.get<TimesheetInfo[]>(this.apiUrl + '/GetAllData');
  }

  generatePdf(customerId: number , periodStart: string, periodEnd: string): Observable<HttpResponse<Blob>> {
    const url = `${this.apiUrl}/GetPdf?&customerId=${customerId}&startDate=${periodStart}&endDate=${periodEnd}`;
    return this._apiService.getPdf(url);
  }

  deleteTimesheet(id: number): Observable<void> {
    return this._apiService.delete<void>(`${this.apiUrl}/${id}`);
  }

}
