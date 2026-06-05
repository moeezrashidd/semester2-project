-- SmartEnergyApp Database Schema for MySQL 8.0
-- Generated based on ER Diagram

CREATE DATABASE IF NOT EXISTS smartenergy;
USE smartenergy;

-- 1. User
CREATE TABLE IF NOT EXISTS User (
    idUser INT AUTO_INCREMENT PRIMARY KEY,
    Name VARCHAR(45) NOT NULL,
    Email VARCHAR(45) NOT NULL UNIQUE,
    PasswordHash VARCHAR(45) NOT NULL,
    PhoneNumber VARCHAR(45)
);

-- 2. TariffTypes (Fixed typo from TraiffTypes)
CREATE TABLE IF NOT EXISTS TariffTypes (
    idTariffTypes INT AUTO_INCREMENT PRIMARY KEY,
    Name VARCHAR(45) NOT NULL,
    Description VARCHAR(45)
);

-- 3. TariffSlabs (Fixed typo from TraiffSlabs)
CREATE TABLE IF NOT EXISTS TariffSlabs (
    idTariffSlabs INT AUTO_INCREMENT PRIMARY KEY,
    UnitFrom INT NOT NULL,
    RatePerUnit DECIMAL(10, 2) NOT NULL,
    UnitTo INT,
    TariffTypes_idTariffTypes INT NOT NULL,
    FOREIGN KEY (TariffTypes_idTariffTypes) REFERENCES TariffTypes(idTariffTypes) ON DELETE CASCADE
);

-- 4. applianceCategories
CREATE TABLE IF NOT EXISTS applianceCategories (
    idapplianceCategories INT AUTO_INCREMENT PRIMARY KEY,
    categoryName VARCHAR(45) NOT NULL
);

-- 5. Houses
CREATE TABLE IF NOT EXISTS Houses (
    idHouses INT AUTO_INCREMENT PRIMARY KEY,
    HouseName VARCHAR(45) NOT NULL,
    MeterNumber VARCHAR(45) NOT NULL,
    address VARCHAR(45),
    User_idUser INT NOT NULL,
    TariffTypes_idTariffTypes INT NOT NULL,
    FOREIGN KEY (User_idUser) REFERENCES User(idUser) ON DELETE CASCADE,
    FOREIGN KEY (TariffTypes_idTariffTypes) REFERENCES TariffTypes(idTariffTypes)
);

-- 6. appliances
CREATE TABLE IF NOT EXISTS appliances (
    idappliances INT AUTO_INCREMENT PRIMARY KEY,
    Name VARCHAR(45) NOT NULL,
    Quantity INT NOT NULL DEFAULT 1,
    PowerWatts INT NOT NULL,
    applianceCategories_idapplianceCategories INT NOT NULL,
    Houses_idHouses INT NOT NULL,
    FOREIGN KEY (applianceCategories_idapplianceCategories) REFERENCES applianceCategories(idapplianceCategories),
    FOREIGN KEY (Houses_idHouses) REFERENCES Houses(idHouses) ON DELETE CASCADE
);

-- 7. UsageLogs
CREATE TABLE IF NOT EXISTS UsageLogs (
    idUsageLogs INT AUTO_INCREMENT PRIMARY KEY,
    UsageDate DATE NOT NULL,
    HoursUsed FLOAT NOT NULL,
    UnitsConsumed FLOAT NOT NULL,
    appliances_idappliances INT NOT NULL,
    FOREIGN KEY (appliances_idappliances) REFERENCES appliances(idappliances) ON DELETE CASCADE
);

-- 8. Bills
CREATE TABLE IF NOT EXISTS Bills (
    idBills INT AUTO_INCREMENT PRIMARY KEY,
    Month INT NOT NULL,
    Year INT NOT NULL,
    TotalUnits FLOAT NOT NULL,
    Amount FLOAT NOT NULL,
    Houses_idHouses INT NOT NULL,
    FOREIGN KEY (Houses_idHouses) REFERENCES Houses(idHouses) ON DELETE CASCADE
);

-- 9. predictions
CREATE TABLE IF NOT EXISTS predictions (
    idpredictions INT AUTO_INCREMENT PRIMARY KEY,
    Month INT NOT NULL,
    Year INT NOT NULL,
    PredictedUnits FLOAT NOT NULL,
    predictedAmount FLOAT NOT NULL,
    Houses_idHouses INT NOT NULL,
    FOREIGN KEY (Houses_idHouses) REFERENCES Houses(idHouses) ON DELETE CASCADE
);

-- 10. Recommendations
CREATE TABLE IF NOT EXISTS Recommendations (
    idRecommendations INT AUTO_INCREMENT PRIMARY KEY,
    message VARCHAR(100) NOT NULL,
    priority VARCHAR(45),
    DateCreated DATE NOT NULL,
    Houses_idHouses INT NOT NULL,
    FOREIGN KEY (Houses_idHouses) REFERENCES Houses(idHouses) ON DELETE CASCADE
);

-- Optional: Seed Data for testing
INSERT INTO User (Name, Email, PasswordHash, PhoneNumber) VALUES
('Test User', 'test@example.com', 'hashed_password_here', '1234567890');

INSERT INTO TariffTypes (Name, Description) VALUES
('Residential', 'Standard residential tariff'),
('Commercial', 'Standard commercial tariff');

INSERT INTO TariffSlabs (UnitFrom, RatePerUnit, UnitTo, TariffTypes_idTariffTypes) VALUES
(0, 3.95, 50, 1),
(51, 7.74, 100, 1),
(101, 10.06, 200, 1),
(201, 14.63, NULL, 1);

INSERT INTO applianceCategories (categoryName) VALUES
('Air Conditioner'), ('Refrigerator'), ('Heater'), ('Television'), ('Washer');

INSERT INTO Houses (HouseName, MeterNumber, address, User_idUser, TariffTypes_idTariffTypes) VALUES
('Main Residence', 'MTR-12345', '123 Main St', 1, 1);

INSERT INTO appliances (Name, Quantity, PowerWatts, applianceCategories_idapplianceCategories, Houses_idHouses) VALUES
('Living Room AC', 1, 1500, 1, 1),
('Kitchen Refrigerator', 1, 400, 2, 1);
