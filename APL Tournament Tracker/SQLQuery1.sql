CREATE TABLE Users (
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    Username VARCHAR(50) UNIQUE NOT NULL,
    Password VARCHAR(50) NOT NULL,
    Role VARCHAR(20) NOT NULL
);

INSERT INTO Users VALUES ('admin','123','Admin');
INSERT INTO Users VALUES ('manager','123','Manager');
INSERT INTO Users VALUES ('viewer','123','Viewer');


SELECT * FROM Users;