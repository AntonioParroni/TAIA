export interface Project {
  id?: number;
  customerID: number;
  agreementType: string;
  agreementDate: Date;
  paidInDays: number;
  requiresInvoices: boolean;
  requiresTimesheets: boolean;
}

