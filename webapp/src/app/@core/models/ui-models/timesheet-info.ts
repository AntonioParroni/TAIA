export interface TimesheetInfo {
    id: number;
    customerID: number;
    customerName: string;
    timesheetName: string;
    timesheetDate: Date;
    downloadLink: string;
    periodStart: Date;
    periodEnd: Date;
  }
