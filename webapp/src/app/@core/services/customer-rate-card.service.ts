import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { CustomerRateCard } from '../models/customer-rate-card.interface';
import { CustomerRateCardInfo } from '../models/ui-models/customer-rate-card-info';
import { ApiService } from './api.service';

@Injectable({
  providedIn: 'root',
})
export class CustomerRateCardService {

  apiUrl: string = `${environment.TaiaApiUrl}/CustomerRateCards`;
  constructor(private apiService: ApiService) { }

  getAllCustomersRateCards(): Observable<CustomerRateCardInfo[]> {
    return this.apiService.get<CustomerRateCardInfo[]>(`${this.apiUrl}/GetAllData`);
  }

  removeById(id: number): Observable<void> {
    return this.apiService.delete<void>(`${this.apiUrl}/${id}`);
  }

  add(customerRateCard: CustomerRateCard): Observable<void> {
    return this.apiService.post(`${this.apiUrl}`, customerRateCard);
  }

  update(customerRateCard: CustomerRateCard): Observable<void> {
    return this.apiService.put(`${this.apiUrl}/${customerRateCard.id}`, customerRateCard);
  }
}
