--SET XACT_ABORT ON;

--BEGIN TRY

--    BEGIN TRANSACTION;

--    IF COL_LENGTH('dbo.UsersTbl', 'UserName') IS NOT NULL
--    BEGIN
--        RAISERROR('UserName already exists.', 16, 1);
--    END


--    -- Add UserName column

--    ALTER TABLE dbo.UsersTbl
--    ADD UserName NVARCHAR(50) NULL;


--    -- Give existing users temporary usernames

--    EXEC sp_executesql N'
--        UPDATE dbo.UsersTbl
--        SET UserName = ''user'' + CAST(Id AS NVARCHAR(20));
--    ';


--    -- Make UserName required

--    EXEC sp_executesql N'
--        ALTER TABLE dbo.UsersTbl
--        ALTER COLUMN UserName NVARCHAR(50) NOT NULL;
--    ';


--    -- Prevent duplicate usernames

--    EXEC sp_executesql N'
--        ALTER TABLE dbo.UsersTbl
--        ADD CONSTRAINT UQ_Users_UserName UNIQUE (UserName);
--    ';


--    -- Prevent empty usernames

--    EXEC sp_executesql N'
--        ALTER TABLE dbo.UsersTbl
--        ADD CONSTRAINT CK_Users_UserName
--        CHECK (LEN(LTRIM(RTRIM(UserName))) > 0);
--    ';


--    COMMIT TRANSACTION;

--    PRINT 'UserName added successfully';

--END TRY

--BEGIN CATCH

--    IF @@TRANCOUNT > 0
--        ROLLBACK TRANSACTION;

--    DECLARE @ErrorMessage NVARCHAR(4000);

--    SET @ErrorMessage = ERROR_MESSAGE();

--    RAISERROR('%s', 16, 1, @ErrorMessage);

--END CATCH
SELECT Id, UserName, Role
FROM UsersTbl
ORDER BY Id;