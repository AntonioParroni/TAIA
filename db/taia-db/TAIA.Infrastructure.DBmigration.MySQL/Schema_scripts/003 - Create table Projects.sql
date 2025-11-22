CREATE TABLE Projects (
  ID INT PRIMARY KEY AUTO_INCREMENT,
  CustomerID INT NOT NULL,
  AgreementType VARCHAR(128),
  AgreementDate DATE,
  PaidInDays INT,
  RequiresInvoices BOOLEAN,
  RequiresTimesheets BOOLEAN,
  FOREIGN KEY (CustomerID) REFERENCES Customers (ID),
  IsDeleted BOOLEAN DEFAULT false
)