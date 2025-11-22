import { DashboardInvoice } from './dasboard-invoice';
import { DashboardTimesheet } from './dasboard-timesheet';

export interface DashboardCustomer {
    customerID: number;
    customerName: string;
    timesheets: DashboardTimesheet [];
    invoices: DashboardInvoice [];
    timesheetsNumber: number;
    invoicesNumber: number;
}
