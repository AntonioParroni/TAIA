export interface ProjectInfo {
    id: number;
    customerId: number;
    customerName: string;
    agreementType: string;
    agreementDate: Date;
    paidInDays: number;
    requiresInvoices: boolean;
    requiresTimesheets: boolean;
  }
