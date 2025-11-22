CREATE TABLE TimeReports (
  TimeReportID INT PRIMARY KEY AUTO_INCREMENT,
  FileName VARCHAR(128),
  FormatType VARCHAR(32),
  UploadDate DATETIME,
  UploadedBy VARCHAR(64) NOT NULL,
  FOREIGN KEY (UploadedBy) REFERENCES AppUsers (Login)                      
)