CREATE TABLE CustomerRateCards (
  ID INT PRIMARY KEY AUTO_INCREMENT,
  ProjectID INT NOT NULL,
  PositionID INT NOT NULL,
  Rate DOUBLE,
  SignoffDate DATE,
  FOREIGN KEY (ProjectID) REFERENCES Projects (ID),
  FOREIGN KEY (PositionID) REFERENCES Positions (ID),
  IsDeleted BOOLEAN DEFAULT false
)