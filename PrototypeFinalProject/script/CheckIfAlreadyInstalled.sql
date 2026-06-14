USE master;
GO

CREATE PROCEDURE CheckIfAccountExists
    @AccountExists BIT OUTPUT
AS
BEGIN
    -- Check if there is at least one account in the Users table
    IF EXISTS (SELECT 1 FROM Users)
        SET @AccountExists = 1;  -- At least one account exists
    ELSE
        SET @AccountExists = 0;  -- No accounts exist
END;
GO