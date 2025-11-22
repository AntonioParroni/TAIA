CREATE TABLE Timesheets (
  ID INT PRIMARY KEY AUTO_INCREMENT,
  CustomerID INT NOT NULL,
  TimesheetName VARCHAR(128),
  TimesheetDate DATETIME,
  DownloadLink VARCHAR(256),
  PeriodStart DATE,
  PeriodEnd Date,
  FOREIGN KEY (CustomerID) REFERENCES Customers (ID),
  IsDeleted BOOLEAN DEFAULT false
)