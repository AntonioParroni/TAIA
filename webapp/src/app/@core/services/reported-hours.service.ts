import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { ReportedHoursInfo } from '../models/ui-models/reported-hours-info';
import { ApiService } from './api.service';

@Injectable({
  providedIn: 'root'
})
export class ReportedHoursService {

  apiUrl: string = `${environment.TaiaApiUrl}/ReportedHours`;
  constructor(private apiService: ApiService) { }

  getAllReportedHours(dateStart?: string, dateEnd?: string): Observable<ReportedHoursInfo[]> {
    let queryString = `${this.apiUrl}/GetAllData?`;
    if(dateStart){
      queryString += `dateStart=${dateStart}`;
    }
    if(dateEnd){
      queryString += `&dateEnd=${dateEnd}`;
    }
    return this.apiService.get<ReportedHoursInfo[]>(queryString);
  }

}
