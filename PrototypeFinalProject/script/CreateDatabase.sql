DECLARE @DatabaseName NVARCHAR(128);
SET @DatabaseName = '[DatabaseName]';  -- This will be replaced with the actual database name

-- Check if the database exists
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = @DatabaseName)
BEGIN
    -- Create the database if it doesn't exist
    DECLARE @sql NVARCHAR(MAX);
    SET @sql = 'CREATE DATABASE ' + QUOTENAME(@DatabaseName);  -- Corrected SQL statement to create the database
    EXEC sp_executesql @sql;
    PRINT 'Database created successfully.';
END
ELSE
BEGIN
    PRINT 'Database already exists.';
END