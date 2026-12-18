CREATE DATABASE EventRegistrationDB;

USE EventRegistrationDB;


CREATE TABLE Users (
    Id        INT IDENTITY(1,1) PRIMARY KEY,
    Username  NVARCHAR(50)  NOT NULL UNIQUE,
    Password  NVARCHAR(100) NOT NULL,
    Role      NVARCHAR(20)  NOT NULL CHECK (Role IN ('Admin', 'Staff')),
    FirstName NVARCHAR(50)  NOT NULL DEFAULT '',
    LastName  NVARCHAR(50)  NOT NULL DEFAULT '',
    Birthdate DATE          NOT NULL DEFAULT '0001-01-01'
);

CREATE TABLE Events (
    Id        INT IDENTITY(1,1) PRIMARY KEY,
    Name      NVARCHAR(100) NOT NULL UNIQUE,
    StartDate DATE          NOT NULL,
    EndDate   DATE          NOT NULL,
    Spots     INT           NOT NULL CHECK (Spots > 0),
    CHECK (EndDate >= StartDate)
);

CREATE TABLE Registrations (
    Id      INT IDENTITY(1,1) PRIMARY KEY,
    EventId INT          NOT NULL REFERENCES Events(Id),
    Fname   NVARCHAR(50) NOT NULL,
    Lname   NVARCHAR(50) NOT NULL,
    RegDate DATE         NOT NULL DEFAULT (CAST(GETDATE() AS DATE)),
    UNIQUE (EventId, Fname, Lname)
);
GO

INSERT INTO Users (Username, Password, Role, FirstName, LastName)
VALUES ('Admin', 'admin123', 'Admin', 'Default', 'Admin');

INSERT INTO Events (Name, StartDate, EndDate, Spots) VALUES
('Tech Expo',   DATEADD(day, 7,  CAST(GETDATE() AS DATE)), DATEADD(day, 8,  CAST(GETDATE() AS DATE)), 100),
('Art Exhibit', DATEADD(day, 14, CAST(GETDATE() AS DATE)), DATEADD(day, 16, CAST(GETDATE() AS DATE)), 50),
('Seminar',     DATEADD(day, 21, CAST(GETDATE() AS DATE)), DATEADD(day, 21, CAST(GETDATE() AS DATE)), 30);
GO

