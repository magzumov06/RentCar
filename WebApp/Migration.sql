
CREATE DATABASE RentCatr_DB;


CREATE TABLE Cars
(
    Id SERIAL PRIMARY KEY,
    Model VARCHAR(100) NOT NULL,
    Manufacturer VARCHAR(100),
    Year INT,
    PricePerDay DECIMAL(10,2),
    CreatedDate date,
    UpdatedDate date
);

CREATE TABLE Customers
(
    Id SERIAL PRIMARY KEY,
    FullName VARCHAR(150) NOT NULL,
    Phone VARCHAR(20) UNIQUE NOT NULL,
    Email VARCHAR(150) UNIQUE NOT NULL,
    CreatedDate date,
    UpdatedDate date
);


CREATE TABLE Rentals
(
    Id SERIAL PRIMARY KEY,
    CarId INT NOT NULL REFERENCES Cars(Id),
    CustomerId INT NOT NULL REFERENCES Customers(Id),
    StartDate DATE NOT NULL,
    EndDate DATE NOT NULL,
    TotalCost DECIMAL(10,2),
    CreatedDate date,
    UpdatedDate date
);


CREATE TABLE Locations
(
    Id SERIAL PRIMARY KEY,
    City VARCHAR(100) NOT NULL,
    Address VARCHAR(200) NOT NULL,
    CreatedDate date,
    UpdatedDate date
);


CREATE TABLE CarLocations
(
    CarId INT NOT NULL REFERENCES Cars(Id) ON DELETE CASCADE,
    LocationId INT NOT NULL REFERENCES Locations(Id) ON DELETE CASCADE
);