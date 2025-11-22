import { HttpResponse } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { ApiService } from './api.service';
import { InvoiceInfo } from '../models/ui-models/invoice-info';
import { InvoiceCustomerCounters } from '../models/ui-models/invoice-customer-counters';

@Injectable({
  providedIn: 'root',
})

export class InvoiceService {
  apiUrl: string = `${environment.TaiaApiUrl}/Invoices`;
  constructor(private _apiService: ApiService) { }

  getInvoicesInfoData(): Observable<InvoiceInfo[]> {
    return this._apiService.get<InvoiceInfo[]>(`${this.apiUrl}/GetInvoiceInfoData`);
  }

  getInvoicesCustomerCountersData(): Observable<InvoiceCustomerCounters[]> {
    return this._apiService.get<InvoiceCustomerCounters[]>(`${this.apiUrl}/GetInvoiceCustomerCountData`);
  }
  deleteInvoice(id: number): Observable<void> {
    return this._apiService.delete<void>(`${this.apiUrl}/${id}`);
  }
  generatePdf(customerId: number, invoiceNumber: number, invoiceDate: string , periodStart: string, periodEnd: string): Observable<HttpResponse<Blob>> {
    const url = `${this.apiUrl}/GetPdf?&customerId=${customerId}&invoiceNumber=${invoiceNumber}&invoiceDate=${invoiceDate}&startDate=${periodStart}&endDate=${periodEnd}`;
    return this._apiService.getPdf(url);
  }
}
