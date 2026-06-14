 USE [DatabaseName];

GO
-- InsertHomeowner procedure
CREATE PROCEDURE InsertHomeowner
    @name VARCHAR(100),
    @contact_no VARCHAR(15),
    @email VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    -- Check if a homeowner with the same details already exists
    IF NOT EXISTS (
        SELECT 1
        FROM Homeowners
        WHERE name = @name AND contact_no = @contact_no AND email = @email
    )
    BEGIN
        -- Insert the new record if no duplicate exists
        INSERT INTO Homeowners (name, contact_no, email)
        VALUES (@name, @contact_no, @email);
    END
END;

GO

-- InsertProperty procedure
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

-- CheckIfHomeownerExists procedure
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
    @homeowner_id INT,
    @property_id INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    -- Select the property_id where homeowner_id matches
    SELECT @property_id = property_id
    FROM Properties
    WHERE homeowner_id = @homeowner_id;

    -- Check if the property_id is found
    IF @property_id IS NULL
    BEGIN
        RAISERROR ('HomeownerId not found or no property associated with this homeowner.', 16, 1);
    END
END;



GO
CREATE PROCEDURE InsertPropertyStatus
    @property_id INT,
    @remarks_status VARCHAR(100),
    @issues_and_concerns TEXT,
    @tie_up_centralized VARCHAR(100),
    @remarks_renter_assume VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    -- Insert into Property_Status table
    INSERT INTO Property_Status (property_id, remarks_status, issues_and_concerns, tie_up_centralized, remarks_renter_assume)
    VALUES (@property_id, @remarks_status, @issues_and_concerns, @tie_up_centralized, @remarks_renter_assume);
END;

GO

CREATE PROCEDURE InsertPayment
    @homeowner_id INT,
    @property_id INT,
    @recent_payment VARCHAR(40) = NULL,
    @membership_fee DECIMAL(10, 2),
    @hoa_monthly DECIMAL(10, 2),
    @balance DECIMAL(10, 2),
    @no_of_months INT,
    @last_payment DATE = NULL  -- Default value for nullable parameter
AS
BEGIN
    -- Insert payment record into the Payments table
    INSERT INTO Payments 
    (
        homeowner_id, 
        property_id, 
        recent_payment, 
        membership_fee, 
        hoa_monthly, 
        balance, 
        no_of_months, 
        last_payment
    )
    VALUES 
    (
        @homeowner_id, 
        @property_id, 
        @recent_payment, 
        @membership_fee, 
        @hoa_monthly, 
        @balance, 
        @no_of_months, 
        @last_payment -- Use the passed last_payment value or NULL
    );
END;