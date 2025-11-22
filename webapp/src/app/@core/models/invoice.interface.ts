export interface Invoice {
  customerID: number;
  invoiceName: string;
  invoiceDate: Date;
  downloadLink: string;
  periodStart: Date;
  periodEnd: Date;
  isDeleted: boolean;
  id: number;
}
