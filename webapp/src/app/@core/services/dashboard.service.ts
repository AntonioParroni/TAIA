import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { DashboardCustomer } from '../models/dashboard-models/dashboard-customer';
import { MonthlyProgressModel } from '../models/dashboard-models/monthly-progress-model';
import {ApiService} from './api.service';

@Injectable({
  providedIn: 'root',
})
export class DashboardService {

  apiUrl: string = `${environment.TaiaApiUrl}/Dashboard`;
  constructor(private _apiService: ApiService) { }

  getProgressInfo(): Observable<MonthlyProgressModel> {

    const url: string = `${this.apiUrl}/GetProgressInfo`;
    return this._apiService.get<MonthlyProgressModel>(url);
  }

  getTreeGridInfo(): Observable<DashboardCustomer[]> {
    const url: string = `${this.apiUrl}/GetCustomersAndDocuments`;
    return this._apiService.get<DashboardCustomer[]>(url);
  }

}
