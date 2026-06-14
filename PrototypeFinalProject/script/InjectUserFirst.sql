USE master;

CREATE TABLE Users (
user_id INT PRIMARY KEY IDENTITY(1,1), 
username VARCHAR(50) NOT NULL,         
password_hash VARCHAR(255) NOT NULL,   
user_type VARCHAR(20) NOT NULL,        
CONSTRAINT chk_user_type CHECK (user_type IN ('Admin', 'Employee', 'Staff', 'Manager', 'BOD')) 
);

CREATE TABLE UserActivityLogs (
log_id INT PRIMARY KEY IDENTITY(1,1),
timestamp DATETIME NOT NULL DEFAULT GETDATE(),
user_id INT NOT NULL,
username VARCHAR(100),
action_type VARCHAR(10)NOT NULL,
entity_type VARCHAR(100) NOT NULL, -- e.g., 'homeowner', 'property', 'payment'
entity_id VARCHAR(100) NOT NULL, -- The specific ID of the entity affected
database_name VARCHAR(100) NOT NULL, -- Name of the database table
machine_name VARCHAR(100) NOT NULL, -- Name of the machine performing the action
usertype VARCHAR(10) NOT NULL, 
);



-- Insert default admin user
INSERT INTO Users (username, password_hash, user_type) 
VALUES ('[username]', '[password]', 'admin');

GO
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
END;


GO
CREATE PROCEDURE CheckUsersTableExistence
AS
BEGIN
-- Declare variables to store the result
DECLARE @TableExists BIT;
DECLARE @HasRecords BIT;

-- Check if the Users table exists
IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'Users')
BEGIN
    -- If the table exists, set @TableExists to TRUE
    SET @TableExists = 1;

    -- Check if there are any records in the Users table
    IF EXISTS (SELECT 1 FROM Users)
    BEGIN
        -- If there are records, set @HasRecords to TRUE
        SET @HasRecords = 1;
    END
    ELSE
    BEGIN
        -- If there are no records, set @HasRecords to FALSE
        SET @HasRecords = 0;
    END
END
ELSE
BEGIN
    -- If the table doesn't exist, set @TableExists to FALSE
    SET @TableExists = 0;
END

-- Return the result based on the checks
IF @TableExists = 0
BEGIN
    PRINT 'Table does not exist';
    SELECT 0 AS Result;  -- Use SELECT to return the result
END
ELSE IF @HasRecords = 1
BEGIN
    PRINT 'Table exists and has records';
    SELECT 1 AS Result;  -- Use SELECT to return the result
END
ELSE
BEGIN
    PRINT 'Table exists but has no records';
    SELECT 0 AS Result;  -- Use SELECT to return the result
END
END


GO
CREATE PROCEDURE GetDatabaseList
AS
BEGIN
SELECT name 
FROM sys.databases
WHERE name NOT IN ('master', 'tempdb', 'model', 'msdb')
END

GO
CREATE PROCEDURE FetchAllTablesData
@DatabaseName NVARCHAR(128)  -- Parameter for the database name
AS
BEGIN
SET NOCOUNT ON;

-- Validate the database name to avoid SQL injection (optional but recommended)
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = @DatabaseName)
BEGIN
    PRINT 'Invalid database name!';
    RETURN;
END

-- Declare a variable to hold the dynamic SQL query
DECLARE @SQLQuery NVARCHAR(MAX);

-- Construct the dynamic SQL query to fetch all table names in the given database
SET @SQLQuery = 'USE ' + QUOTENAME(@DatabaseName) + ';
                    SELECT TABLE_NAME 
                    FROM INFORMATION_SCHEMA.TABLES
                    WHERE TABLE_TYPE = ''BASE TABLE'';';

-- Execute the dynamic SQL to get all tables in the specified database
EXEC sp_executesql @SQLQuery;
END;



GO
CREATE PROCEDURE FetchAllDataFromTable
@DatabaseName NVARCHAR(128), -- Parameter for the database name
@TableName NVARCHAR(128)     -- Parameter for the table name
AS
BEGIN
SET NOCOUNT ON;

-- Validate database and table name to avoid SQL injection (optional but recommended)
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = @DatabaseName)
BEGIN
    PRINT 'Invalid database name!';
    RETURN;
END

-- Check if the table exists in the specified database
IF OBJECT_ID(QUOTENAME(@DatabaseName) + '.' + QUOTENAME(SCHEMA_NAME()) + '.' + QUOTENAME(@TableName)) IS NULL
BEGIN
    PRINT 'Invalid table name in the specified database!';
    RETURN;
END

-- Variable to hold the dynamic SQL query
DECLARE @SQLQuery NVARCHAR(MAX);

-- Construct the dynamic SQL query to fetch all data from the table
SET @SQLQuery = 'USE ' + QUOTENAME(@DatabaseName) + '; SELECT * FROM ' + QUOTENAME(@TableName);

-- Execute the dynamic SQL
EXEC sp_executesql @SQLQuery;
END;

GO
CREATE PROCEDURE CheckIfHomeownerExists
@DatabaseName NVARCHAR(100),
@homeowner_name VARCHAR(255),
@homeowner_id INT OUTPUT
AS
BEGIN
SET NOCOUNT ON;

-- Declare the dynamic SQL query and parameter mapping
DECLARE @SQL NVARCHAR(MAX);
DECLARE @Params NVARCHAR(MAX);

-- Build the dynamic SQL for checking if the homeowner exists in the specified database
SET @SQL = 'SELECT @HomeownerId = homeowner_id ' +
            'FROM [' + @DatabaseName + '].dbo.Homeowners ' +
            'WHERE name = @HomeownerName;';

-- Define parameter mapping for dynamic SQL execution
SET @Params = N'@HomeownerName VARCHAR(255), @HomeownerId INT OUTPUT';

-- Execute the dynamic SQL
EXEC sp_executesql @SQL, @Params, 
    @HomeownerName = @homeowner_name, 
    @HomeownerId = @homeowner_id OUTPUT;

-- If no homeowner is found, set @homeowner_id to -1
IF @homeowner_id IS NULL
BEGIN
    SET @homeowner_id = -1;
END
END;
GO


GO
CREATE PROCEDURE INSERTHomeowner
@DatabaseName NVARCHAR(100),
@Name NVARCHAR(100),
@ContactNo NVARCHAR(20),
@Email NVARCHAR(100)
AS
BEGIN
-- Begin the transaction
BEGIN TRY
    BEGIN TRANSACTION;

    -- Build dynamic SQL for inserting into the Homeowners table in the specified database
    DECLARE @SQL NVARCHAR(MAX);

    SET @SQL = 'INSERT INTO [' + @DatabaseName + '].dbo.Homeowners (name, contact_no, email) ' +
                'VALUES (@Name, @ContactNo, @Email); ' +
                'SELECT SCOPE_IDENTITY() AS HomeownerId;';

    -- Execute the dynamic SQL
    DECLARE @Params NVARCHAR(MAX);
    SET @Params = N'@Name NVARCHAR(100), @ContactNo NVARCHAR(20), @Email NVARCHAR(100)';

    EXEC sp_executesql @SQL, @Params, @Name, @ContactNo, @Email;

    -- Commit the transaction
    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    -- Rollback if an error occurs
    ROLLBACK TRANSACTION;
    THROW;
END CATCH
END;

GO
CREATE PROCEDURE INSERTProperty
@DatabaseName NVARCHAR(100),
@HomeownerId INT,
@Block NVARCHAR(50),
@Lot NVARCHAR(50),
@LotSize FLOAT,
@Street NVARCHAR(100),
@DateOfTurnOver DATETIME
AS
BEGIN
-- Begin the transaction
BEGIN TRY
    BEGIN TRANSACTION;

    -- Build dynamic SQL for inserting into the Properties table in the specified database
    DECLARE @SQL NVARCHAR(MAX);

    SET @SQL = 'INSERT INTO [' + @DatabaseName + '].dbo.Properties ' +
                '(homeowner_id, block, lot, lot_size, street, date_of_turn_over) ' +
                'VALUES (@HomeownerId, @Block, @Lot, @LotSize, @Street, @DateOfTurnOver);';

    -- Define parameter mapping for dynamic SQL execution
    DECLARE @Params NVARCHAR(MAX);
    SET @Params = N'@HomeownerId INT, @Block NVARCHAR(50), @Lot NVARCHAR(50), ' +
                    N'@LotSize FLOAT, @Street NVARCHAR(100), @DateOfTurnOver DATETIME';

    -- Execute the dynamic SQL
    EXEC sp_executesql @SQL, @Params, 
        @HomeownerId, @Block, @Lot, @LotSize, @Street, @DateOfTurnOver;

    -- Commit the transaction
    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    -- Rollback if an error occurs
    ROLLBACK TRANSACTION;
    THROW;
END CATCH
END;
GO

GO
CREATE PROCEDURE INSERTPropertyStatus
@DatabaseName NVARCHAR(100),
@property_id INT,
@remarks_status VARCHAR(100),
@issues_and_concerns TEXT,
@tie_up_centralized VARCHAR(100),
@remarks_renter_assume VARCHAR(100)
AS
BEGIN
-- Begin the transaction
BEGIN TRY
    BEGIN TRANSACTION;

    -- Build dynamic SQL for inserting into the Property_Status table in the specified database
    DECLARE @SQL NVARCHAR(MAX);

    SET @SQL = 'INSERT INTO [' + @DatabaseName + '].dbo.Property_Status ' +
                '(property_id, remarks_status, issues_and_concerns, tie_up_centralized, remarks_renter_assume) ' +
                'VALUES (@PropertyId, @RemarksStatus, @IssuesAndConcerns, @TieUpCentralized, @RemarksRenterAssume);';

    -- Define parameter mapping for dynamic SQL execution
    DECLARE @Params NVARCHAR(MAX);
    SET @Params = N'@PropertyId INT, @RemarksStatus VARCHAR(100), @IssuesAndConcerns TEXT, ' +
                    N'@TieUpCentralized VARCHAR(100), @RemarksRenterAssume VARCHAR(100)';

    -- Execute the dynamic SQL
    EXEC sp_executesql @SQL, @Params, 
        @PropertyId = @property_id, 
        @RemarksStatus = @remarks_status, 
        @IssuesAndConcerns = @issues_and_concerns, 
        @TieUpCentralized = @tie_up_centralized, 
        @RemarksRenterAssume = @remarks_renter_assume;

    -- Commit the transaction
    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    -- Rollback if an error occurs
    ROLLBACK TRANSACTION;
    THROW;
END CATCH
END;
GO

GO
CREATE PROCEDURE UPDATEHomeowner
@DatabaseName NVARCHAR(100),
@HomeownerId INT,  -- HomeownerId to identify the homeowner
@Name NVARCHAR(100),
@ContactNo NVARCHAR(20),
@Email NVARCHAR(100)
AS
BEGIN
-- Begin the transaction
BEGIN TRY
    BEGIN TRANSACTION;

    -- Build dynamic SQL for updating the Homeowners table in the specified database
    DECLARE @SQL NVARCHAR(MAX);

    SET @SQL = 'UPDATE [' + @DatabaseName + '].dbo.Homeowners ' +
                'SET name = @Name, contact_no = @ContactNo, email = @Email ' +
                'WHERE homeowner_id = @HomeownerId;';

    -- Define parameter mapping for dynamic SQL execution
    DECLARE @Params NVARCHAR(MAX);
    SET @Params = N'@HomeownerId INT, @Name NVARCHAR(100), @ContactNo NVARCHAR(20), @Email NVARCHAR(100)';

    -- Execute the dynamic SQL
    EXEC sp_executesql @SQL, @Params, 
        @HomeownerId, @Name, @ContactNo, @Email;

    -- Commit the transaction
    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    -- Rollback if an error occurs
    ROLLBACK TRANSACTION;
    THROW;
END CATCH
END;
GO


GO
CREATE PROCEDURE INSERTPayment
@DatabaseName NVARCHAR(100),
@homeowner_id INT,
@property_id INT,
@recent_payment VARCHAR(40) = NULL,
@membership_fee DECIMAL(10, 2),
@hoa_monthly DECIMAL(10, 2),
@balance DECIMAL(10, 2),
@no_of_months INT,
@last_payment DATETIME 
AS
BEGIN
-- Begin the transaction
BEGIN TRY
    BEGIN TRANSACTION;

    -- Build dynamic SQL for inserting into the Payments table in the specified database
    DECLARE @SQL NVARCHAR(MAX);

    SET @SQL = 'INSERT INTO [' + @DatabaseName + '].dbo.Payments ' +
                '(homeowner_id, property_id, recent_payment, membership_fee, hoa_monthly, balance, no_of_months, last_payment) ' +
                'VALUES (@HomeownerId, @PropertyId, @RecentPayment, @MembershipFee, @HoaMonthly, @Balance, @NoOfMonths, @LastPayment);';

    -- Define parameter mapping for dynamic SQL execution
    DECLARE @Params NVARCHAR(MAX);
    SET @Params = N'@HomeownerId INT, @PropertyId INT, @RecentPayment VARCHAR(40), ' +
                    N'@MembershipFee DECIMAL(10, 2), @HoaMonthly DECIMAL(10, 2), @Balance DECIMAL(10, 2), ' +
                    N'@NoOfMonths INT, @LastPayment DATE';

    -- Execute the dynamic SQL
    EXEC sp_executesql @SQL, @Params, 
        @HomeownerId = @homeowner_id, 
        @PropertyId = @property_id, 
        @RecentPayment = @recent_payment, 
        @MembershipFee = @membership_fee, 
        @HoaMonthly = @hoa_monthly, 
        @Balance = @balance, 
        @NoOfMonths = @no_of_months, 
        @LastPayment = @last_payment;

    -- Commit the transaction
    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    -- Rollback if an error occurs
    ROLLBACK TRANSACTION;
    THROW;
END CATCH
END;
GO

GO
CREATE PROCEDURE FetchPropertyId
@DatabaseName NVARCHAR(100),
@homeowner_id INT,
@property_id INT OUTPUT
AS
BEGIN
SET NOCOUNT ON;

-- Declare the SQL query to be executed dynamically
DECLARE @SQL NVARCHAR(MAX);
DECLARE @Params NVARCHAR(MAX);

-- Build the dynamic SQL for fetching the property_id from the specified database
SET @SQL = 'SELECT @PropertyId = property_id ' +
            'FROM [' + @DatabaseName + '].dbo.Properties ' +
            'WHERE homeowner_id = @HomeownerId;';

-- Define parameter mapping for dynamic SQL execution
SET @Params = N'@HomeownerId INT, @PropertyId INT OUTPUT';

-- Execute the dynamic SQL
EXEC sp_executesql @SQL, @Params, 
    @HomeownerId = @homeowner_id, 
    @PropertyId = @property_id OUTPUT;

-- Check if the property_id is found
IF @property_id IS NULL
BEGIN
    RAISERROR ('HomeownerId not found or no property associated with this homeowner.', 16, 1);
END
END;
GO

GO
CREATE PROCEDURE UPDATEProperty
@DatabaseName NVARCHAR(100),
@PropertyId INT,   -- PropertyId to identify the property
@Block NVARCHAR(50),
@Lot NVARCHAR(50),
@LotSize FLOAT,
@Street NVARCHAR(100),
@DateOfTurnOver DATETIME
AS
BEGIN
-- Begin the transaction
BEGIN TRY
    BEGIN TRANSACTION;

    -- Build dynamic SQL for updating the Properties table in the specified database
    DECLARE @SQL NVARCHAR(MAX);

    SET @SQL = 'UPDATE [' + @DatabaseName + '].dbo.Properties ' +
                'SET block = @Block, lot = @Lot, lot_size = @LotSize, street = @Street, date_of_turn_over = @DateOfTurnOver ' +
                'WHERE property_id = @PropertyId;';

    -- Define parameter mapping for dynamic SQL execution
    DECLARE @Params NVARCHAR(MAX);
    SET @Params = N'@PropertyId INT, @Block NVARCHAR(50), @Lot NVARCHAR(50), @LotSize FLOAT, @Street NVARCHAR(100), @DateOfTurnOver DATETIME';

    -- Execute the dynamic SQL
    EXEC sp_executesql @SQL, @Params, 
        @PropertyId, @Block, @Lot, @LotSize, @Street, @DateOfTurnOver;

    -- Commit the transaction
    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    -- Rollback if an error occurs
    ROLLBACK TRANSACTION;
    THROW;
END CATCH
END;
GO


GO
CREATE PROCEDURE UPDATEPropertyStatus
@DatabaseName NVARCHAR(100),
@PropertyId INT,   -- PropertyId to identify the property
@RemarksStatus VARCHAR(100),
@issues_and_concerns TEXT,
@TieUpCentralized VARCHAR(100),
@RemarksRenterAssume VARCHAR(100)
AS
BEGIN
-- Begin the transaction
BEGIN TRY
    BEGIN TRANSACTION;

    -- Build dynamic SQL for updating the Property_Status table in the specified database
    DECLARE @SQL NVARCHAR(MAX);

    SET @SQL = 'UPDATE [' + @DatabaseName + '].dbo.Property_Status ' +
                'SET remarks_status = @RemarksStatus, issues_and_concerns = @issues_and_concerns, ' +
                'tie_up_centralized = @TieUpCentralized, remarks_renter_assume = @RemarksRenterAssume ' +
                'WHERE property_id = @PropertyId;';

    -- Define parameter mapping for dynamic SQL execution
    DECLARE @Params NVARCHAR(MAX);
    SET @Params = N'@PropertyId INT, @RemarksStatus VARCHAR(100), @issues_and_concerns TEXT, ' +
                    N'@TieUpCentralized VARCHAR(100), @RemarksRenterAssume VARCHAR(100)';

    -- Execute the dynamic SQL
    EXEC sp_executesql @SQL, @Params, 
        @PropertyId = @PropertyId, 
        @RemarksStatus = @RemarksStatus, 
        @issues_and_concerns = @issues_and_concerns, 
        @TieUpCentralized = @TieUpCentralized, 
        @RemarksRenterAssume = @RemarksRenterAssume;

    -- Commit the transaction
    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    -- Rollback if an error occurs
    ROLLBACK TRANSACTION;
    THROW;
END CATCH
END;
GO



GO
CREATE PROCEDURE UPDATEPayment
@DatabaseName NVARCHAR(100),
@HomeownerId INT,  -- HomeownerId to identify the homeowner's payment record
@PropertyId INT,   -- PropertyId to identify the specific payment record for the property
@RecentPayment VARCHAR(40) = NULL,
@MembershipFee DECIMAL(10, 2),
@HoaMonthly DECIMAL(10, 2),
@Balance DECIMAL(10, 2),
@NoOfMonths INT,
@LastPayment DATETIME
AS
BEGIN
-- Begin the transaction
BEGIN TRY
    BEGIN TRANSACTION;

    -- Build dynamic SQL for updating the Payments table in the specified database
    DECLARE @SQL NVARCHAR(MAX);

    SET @SQL = 'UPDATE [' + @DatabaseName + '].dbo.Payments ' +
                'SET recent_payment = @RecentPayment, membership_fee = @MembershipFee, hoa_monthly = @HoaMonthly, ' +
                'balance = @Balance, no_of_months = @NoOfMonths, last_payment = @LastPayment ' +
                'WHERE homeowner_id = @HomeownerId AND property_id = @PropertyId;';

    -- Define parameter mapping for dynamic SQL execution
    DECLARE @Params NVARCHAR(MAX);
    SET @Params = N'@HomeownerId INT, @PropertyId INT, @RecentPayment VARCHAR(40), ' +
                    N'@MembershipFee DECIMAL(10, 2), @HoaMonthly DECIMAL(10, 2), @Balance DECIMAL(10, 2), ' +
                    N'@NoOfMonths INT, @LastPayment DATETIME';

    -- Execute the dynamic SQL
    EXEC sp_executesql @SQL, @Params, 
        @HomeownerId = @HomeownerId, 
        @PropertyId = @PropertyId, 
        @RecentPayment = @RecentPayment, 
        @MembershipFee = @MembershipFee, 
        @HoaMonthly = @HoaMonthly, 
        @Balance = @Balance, 
        @NoOfMonths = @NoOfMonths, 
        @LastPayment = @LastPayment;

    -- Commit the transaction
    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    -- Rollback if an error occurs
    ROLLBACK TRANSACTION;
    THROW;
END CATCH
END;


GO
CREATE PROCEDURE GetHomeownerPropertyDetails
@homeowner_id INT = NULL,  -- Homeowner ID, required
@property_id INT = NULL,   -- Property ID, optional
@database_name NVARCHAR(128)  -- Database Name (passed dynamically)
AS
BEGIN
DECLARE @SQL NVARCHAR(MAX);
    
-- If homeowner_id is provided, we proceed to fetch the associated property_id(s)
IF @homeowner_id IS NOT NULL
BEGIN
    -- Fetch the details for the homeowner and associated properties (if any)
    SET @SQL = '
        SELECT 
            h.homeowner_id,
            h.name,
            h.contact_no,
            h.email,
            p.block,
            p.lot_size,
            p.street,
            p.date_of_turn_over,
            p.lot,
            p.property_id,  -- Property ID from Properties table
            ps.remarks_status,  -- Property status from Property_Status table
            ps.issues_and_concerns, 
            ps.tie_up_centralized, 
            ps.remarks_renter_assume,
            pay.membership_fee,  -- Payment details from Payment table
            pay.hoa_monthly, 
            pay.balance, 
            pay.no_of_months, 
            pay.last_payment,
			pay.recent_payment
        FROM 
            [' + @database_name + '].dbo.Homeowners h
        LEFT JOIN  -- Use LEFT JOIN to ensure homeowner info is fetched even if no property exists
            [' + @database_name + '].dbo.Properties p ON h.homeowner_id = p.homeowner_id
        LEFT JOIN  -- Join Property_Status to get the property status information
            [' + @database_name + '].dbo.Property_Status ps ON p.property_id = ps.property_id
        LEFT JOIN  -- Join Payment to get payment information for the property
            [' + @database_name + '].dbo.Payments pay ON p.property_id = pay.property_id
        WHERE 
            h.homeowner_id = @homeowner_id;';
END
ELSE IF @property_id IS NOT NULL
BEGIN
    -- If a specific property_id is provided, fetch details for that specific property
    SET @SQL = '
        SELECT 
            h.homeowner_id,
            h.name,
            h.contact_no,
            h.email,
            p.block,
            p.lot_size,
            p.street,
            p.date_of_turn_over,
            p.lot,
            p.property_id,  -- Property ID from Properties table
            ps.remarks_status,  -- Property status from Property_Status table
            ps.issues_and_concerns, 
            ps.tie_up_centralized, 
            ps.remarks_renter_assume,
            pay.membership_fee,  -- Payment details from Payment table
            pay.hoa_monthly, 
            pay.balance, 
            pay.no_of_months, 
            pay.last_payment,
			pay.recent_payment
        FROM 
            [' + @database_name + '].dbo.Homeowners h
        JOIN 
            [' + @database_name + '].dbo.Properties p ON h.homeowner_id = p.homeowner_id
        LEFT JOIN 
            [' + @database_name + '].dbo.Property_Status ps ON p.property_id = ps.property_id
        LEFT JOIN 
            [' + @database_name + '].dbo.Payments pay ON p.property_id = pay.property_id
        WHERE 
            p.property_id = @property_id;';
END
ELSE
BEGIN
    -- If neither homeowner_id nor property_id is provided, return an error
    PRINT 'Error: Either homeowner_id or property_id must be provided.';
    RETURN;
END

-- Execute the dynamic SQL query
EXEC sp_executesql @SQL, N'@homeowner_id INT, @property_id INT', @homeowner_id, @property_id;
END

GO
CREATE PROCEDURE GetPropertyOfHomeowner
@DatabaseName NVARCHAR(128),
@HomeownerId INT
AS
BEGIN
DECLARE @SqlQuery NVARCHAR(MAX);

-- Construct the dynamic SQL query with columns in the specified order
SET @SqlQuery = N'USE ' + QUOTENAME(@DatabaseName) + '; ' +
                N'SELECT p.property_id, p.block, p.lot, p.lot_size, p.street, p.date_of_turn_over, ' +
                N'ps.remarks_status, ps.issues_and_concerns, ps.tie_up_centralized, ps.remarks_renter_assume ' +
                N'FROM dbo.Properties p ' +
                N'INNER JOIN dbo.Property_Status ps ON p.property_id = ps.property_id ' +
                N'WHERE p.homeowner_id = @HomeownerId';

-- Execute the dynamic SQL with the parameter
EXEC sp_executesql @SqlQuery, N'@HomeownerId INT', @HomeownerId;
END;



GO
CREATE PROCEDURE GetPaymentOfProperty
    @DatabaseName NVARCHAR(128),    -- Database name parameter
    @property_id INT
AS
BEGIN
    DECLARE @SqlQuery NVARCHAR(MAX);
    
    -- Build the dynamic query using fully qualified table names
    SET @SqlQuery = '
        SELECT payment_id, property_id, recent_payment, membership_fee, hoa_monthly, balance, no_of_months, last_payment
        FROM ' + QUOTENAME(@DatabaseName) + '.dbo.Payments  -- Use fully qualified table name
        WHERE property_id = @property_id;';
    
    -- Print the dynamic SQL for debugging
    PRINT @SqlQuery;
    
    -- Execute the query to fetch payment details
    EXEC sp_executesql @SqlQuery, 
                        N'@property_id INT',  -- Specify the parameter type
                        @property_id;  -- Pass the actual value for the parameter
END;

GO
CREATE PROCEDURE InsertUserActivity
    @username VARCHAR(100),
    @action_type VARCHAR(10), -- LOGIN, CREATE, READ, UPDATE, DELETE
    @entity_type VARCHAR(100), -- e.g., 'homeowner', 'property', 'payment'
    @entity_id VARCHAR(100), -- ID of the entity affected
    @database_name VARCHAR(100), -- Name of the database affected
    @machine_name VARCHAR(100), -- Name of the machine performing the action
    @user_type VARCHAR(20) -- Type of the user (e.g., 'Admin', 'Regular User', 'Guest')
AS
BEGIN
    SET NOCOUNT ON;

    -- Retrieve the user_id based on the provided username
    DECLARE @user_id INT;

    SELECT @user_id = user_id
    FROM Users
    WHERE username = @username;

    -- Check if the user was found
    IF @user_id IS NULL
    BEGIN
        RAISERROR('User not found.', 16, 1);
        RETURN;
    END

    -- Insert into UserActivityLogs table
    INSERT INTO UserActivityLogs (user_id, username, action_type, entity_type, entity_id, database_name, machine_name, usertype)
    VALUES (@user_id, @username, @action_type, @entity_type, @entity_id, @database_name, @machine_name, @user_type);
END;

GO   -- Create a stored procedure to insert user data securely
CREATE PROCEDURE InsertUser
@username VARCHAR(50),
@password_hash VARCHAR(255), -- Assuming the password is already hashed
@user_type VARCHAR(20) -- 'admin' or 'user'
AS
BEGIN
SET NOCOUNT ON;

-- Check if the username already exists to avoid duplicates
IF EXISTS (SELECT 1 FROM Users WHERE username = @username)
BEGIN
    RAISERROR('Username already exists.', 16, 1);
    RETURN;
END

-- Insert the new user data into the Users table
INSERT INTO Users (username, password_hash, user_type)
VALUES (@username, @password_hash, @user_type);
    
END;



GO
CREATE PROCEDURE SearchHomeowners
@SearchTerm NVARCHAR(100),
@DatabaseName NVARCHAR(100),
@TableName NVARCHAR(100)
AS
BEGIN
    DECLARE @SqlQuery NVARCHAR(MAX);

    -- Construct dynamic SQL query
    SET @SqlQuery = '
    USE ' + QUOTENAME(@DatabaseName) + ';  -- Switch to the specified database

    SELECT 
        homeowner_id,
        name,
        contact_no,
        email
    FROM ' + QUOTENAME(@TableName) + ' -- Homeowners table
    WHERE name LIKE ''%' + @SearchTerm + '%''  -- Search for the term in the homeowner name
    ';

    -- Execute the dynamically constructed SQL query
    EXEC sp_executesql @SqlQuery;
END
GO
