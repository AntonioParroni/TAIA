CREATE TABLE Invoices (
  ID INT PRIMARY KEY AUTO_INCREMENT,
  CustomerID INT NOT NULL,
  InvoiceName VARCHAR(128),
  InvoiceDate DATE,
  CreatedDate DATETIME,
  DownloadLink VARCHAR(256),
  PeriodStart DATE,
  PeriodEnd Date,
  FOREIGN KEY (CustomerID) REFERENCES Customers (ID),
  IsDeleted BOOLEAN DEFAULT false
)