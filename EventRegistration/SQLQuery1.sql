CREATE Database EventRegistrationDB;
USE EventRegistrationDB;

CREATE TABLE Users (
    Id        INT IDENTITY(1,1) PRIMARY KEY,
    Username  NVARCHAR(50)  NOT NULL UNIQUE,
    Password  NVARCHAR(100) NOT NULL,
    Role      NVARCHAR(20)  NOT NULL,
    FirstName NVARCHAR(50)  NOT NULL DEFAULT '',
    LastName  NVARCHAR(50)  NOT NULL DEFAULT '',
    Birthdate DATE          NOT NULL DEFAULT '0001-01-01'
);

SELECT * FROM Users;

CREATE TABLE Events (
    Id        INT IDENTITY(1,1) PRIMARY KEY,
    Name      NVARCHAR(100) NOT NULL UNIQUE,
    StartDate DATE          NOT NULL,
    EndDate   DATE          NOT NULL,
    Spots     INT           NOT NULL
);

SELECT * FROM Events;

CREATE TABLE Registrations (
    Id        INT IDENTITY(1,1) PRIMARY KEY,
    Fname     NVARCHAR(50)  NOT NULL,
    Lname     NVARCHAR(50)  NOT NULL,
    EventName NVARCHAR(100) NOT NULL,
    RegDate   NVARCHAR(10)  NOT NULL
);

INSERT INTO Users (Username, Password, Role, FirstName, LastName)
VALUES ('Admin', 'admin123', 'Admin', 'Default', 'Admin');

drop table registrations;

SELECT name FROM sys.databases;
