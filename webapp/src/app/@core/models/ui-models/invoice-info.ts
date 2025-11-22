export interface InvoiceInfo {
    id: number;
    customerID: number;
    customerName: string;
    invoiceName: string;
    invoiceDate: Date;
    createdDate: Date;
    downloadLink: string;
    periodStart: Date;
    periodEnd: Date;
  }

