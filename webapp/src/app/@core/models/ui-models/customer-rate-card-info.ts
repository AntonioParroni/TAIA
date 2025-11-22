export interface CustomerRateCardInfo {
    id: number;
    customerName: string;
    projectID: number;
    agreementType: string;
    positionID: number;
    positionName: string;
    rate: number;
    signoffDate: Date;
    currency: string;
  }