import { Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';
import { Customer } from '../models/customer.interface';
import {ApiService} from './api.service';
import {Observable} from 'rxjs';
import { Country } from '../models/country.interface';
import { CustomerInfo } from '../models/ui-models/customer-info';

@Injectable({
  providedIn: 'root',
})
export class CustomerService {

  apiUrl: string = `${environment.TaiaApiUrl}/Customers`;
  constructor(private apiService: ApiService) { }

  getAllCustomers(): Observable<CustomerInfo[]> {
    return this.apiService.get<CustomerInfo[]>(`${this.apiUrl}/GetAllData`);
  }

  removeById(id: number): Observable<void> {
    return this.apiService.delete<void>(`${this.apiUrl}/${id}`);
  }

  add(customer: Customer): Observable<void> {
    customer.id = 0;
    return this.apiService.post(`${this.apiUrl}`, customer);
  }

  update(customer: Customer): Observable<void> {
    return this.apiService.put(`${this.apiUrl}/${customer.id}`, customer);
  }

}
