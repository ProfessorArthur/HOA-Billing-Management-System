use HomeownerDatabase;




CREATE TABLE Users (
    user_id INT PRIMARY KEY IDENTITY(1,1), 
    username VARCHAR(50) NOT NULL,         
    password_hash VARCHAR(255) NOT NULL,   
    user_type VARCHAR(20) NOT NULL,        
    CONSTRAINT chk_user_type CHECK (user_type IN ('user', 'admin')) 
);

Go
CREATE PROCEDURE ValidateUserLogin
    @Username VARCHAR(50),
    @Password VARCHAR(255),
    @IsValid BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    -- Hash the entered password (make sure you use the same hashing algorithm as in your application)
    DECLARE @HashedPassword VARCHAR(255);
    
    -- Here we use the HASHBYTES function to hash the password, using SHA-256
    SET @HashedPassword = CONVERT(VARCHAR(255), HASHBYTES('SHA2_256', CONVERT(VARCHAR(255), @Password)), 2);

    -- Check if the user exists and the hashed password matches
    IF EXISTS (SELECT 1 FROM Users WHERE username = @Username AND password_hash = @HashedPassword)
    BEGIN
        SET @IsValid = 1;  -- Login successful
    END
    ELSE
    BEGIN
        SET @IsValid = 0;  -- Invalid username or password
    END
END

Go


-- Homeowners table
CREATE TABLE Homeowners (
    homeowner_id INT IDENTITY(1,1) PRIMARY KEY, -- Set homeowner_id as an identity column
    name VARCHAR(100),
    contact_no VARCHAR(15),
    email VARCHAR(100)
);

-- Properties table
CREATE TABLE Properties (
    property_id INT IDENTITY(1,1) PRIMARY KEY, -- Added identity for property_id
    homeowner_id INT,
    block VARCHAR(50),
    lot VARCHAR(50),
    lot_size DECIMAL(10, 2),
    street VARCHAR(100),
    date_of_turn_over DATE,
    FOREIGN KEY (homeowner_id) REFERENCES Homeowners(homeowner_id)
);

-- Payments table
CREATE TABLE Payments (
    payment_id INT IDENTITY(1,1) PRIMARY KEY, -- Unique ID for each payment
    homeowner_id INT,
    property_id INT, -- Add this column to specify the property being paid for
    recent_payment DECIMAL(10, 2),
    membership_fee DECIMAL(10, 2),
    hoa_monthly DECIMAL(10, 2),
    balance DECIMAL(10, 2),
    no_of_months INT,
    last_payment DATE,
    FOREIGN KEY (homeowner_id) REFERENCES Homeowners(homeowner_id),
    FOREIGN KEY (property_id) REFERENCES Properties(property_id) -- Connect payment to a specific property
);


-- Property_Status table
CREATE TABLE Property_Status (
    status_id INT IDENTITY(1,1) PRIMARY KEY, -- Added identity for status_id
    property_id INT,
    remarks_status VARCHAR(100),
    issues_and_concerns TEXT,
    tie_up_centralized VARCHAR(100),
    remarks_renter_assume VARCHAR(100),
    FOREIGN KEY (property_id) REFERENCES Properties(property_id)
);

----------------- PROCEDURE -------------------
GO
CREATE PROCEDURE InsertHomeowner
    @name VARCHAR(100),
    @contact_no VARCHAR(15),
    @email VARCHAR(100)
AS
BEGIN
    -- Insert statement to add data to the Homeowners table
    INSERT INTO Homeowners (name, contact_no, email)
    VALUES (@name, @contact_no, @email);

    -- Return the newly inserted homeowner_id
    DECLARE @InsertedHomeownerID INT;
    SELECT @InsertedHomeownerID = SCOPE_IDENTITY(); -- Get the ID of the newly inserted record

END;
GO

CREATE PROCEDURE InsertProperty
    @homeowner_id INT,
    @block VARCHAR(10),
    @lot VARCHAR(10),
    @lot_size FLOAT,
    @street VARCHAR(100),
    @date_of_turn_over DATE
AS
BEGIN
    -- Insert data into the Property table
    INSERT INTO Properties (homeowner_id, block, lot, lot_size, street, date_of_turn_over)
    VALUES (@homeowner_id, @block, @lot, @lot_size, @street, @date_of_turn_over);
    
 
END;
GO

CREATE PROCEDURE CheckIfHomeownerExists
    @homeowner_name VARCHAR(255),
    @homeowner_id INT OUTPUT
AS
BEGIN
    -- Check if the homeowner exists by name
    SELECT @homeowner_id = homeowner_id 
    FROM Homeowners 
    WHERE name = @homeowner_name;

    -- If no homeowner is found, set @homeowner_id to -1
    IF @homeowner_id IS NULL
    BEGIN
        SET @homeowner_id = -1;
    END
END;

GO
CREATE PROCEDURE FetchPropertyId
    @rowNumber INT,
    @property_id INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT @property_id = property_id
    FROM (
        SELECT property_id,
               ROW_NUMBER() OVER (ORDER BY property_id) AS RowNum
        FROM Properties
    ) AS NumberedRows
    WHERE RowNum = @rowNumber;

    IF @property_id IS NULL
    BEGIN
        RAISERROR ('Row number out of range.', 16, 1);
    END
END;

INSERT INTO Users (username, password_hash, user_type) 
VALUES ('admin', '8c6976e5b5410415bde908bd4dee15dfb167a9c873fc4bb8a81f6f2ab448a918', 'admin');

