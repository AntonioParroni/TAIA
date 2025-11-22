export interface Timesheet {
  id: number;
  customerID: number;
  timesheetName: string;
  timesheetDate: Date;
  downloadLink: string;
  periodStart: Date;
  periodEnd: Date;
}
