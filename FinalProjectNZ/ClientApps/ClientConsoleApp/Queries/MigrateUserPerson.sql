--SET XACT_ABORT ON;

--BEGIN TRY

--    BEGIN TRANSACTION;

--    IF COL_LENGTH('dbo.UsersTbl', 'PersonId') IS NOT NULL
--        RAISERROR('Migration already applied.', 16, 1);

--    DECLARE @UserCount INT;

--    SELECT @UserCount = COUNT(*)
--    FROM dbo.UsersTbl;

--    -- Create the new users table

--    CREATE TABLE dbo.UsersTbl_New
--    (
--        Id INT IDENTITY(1,1) PRIMARY KEY,

--        PersonId INT NOT NULL UNIQUE,

--        UserName NVARCHAR(50) NOT NULL UNIQUE,

--        PasswordHash NVARCHAR(255) NOT NULL,

--        Role NVARCHAR(20) NOT NULL,

--        FOREIGN KEY (PersonId)
--            REFERENCES dbo.PersonTbl(Id),

--        CHECK (Role IN ('Admin', 'Trainer', 'Trainee'))
--    );

--    -- Preserve existing users and their IDs

--    SET IDENTITY_INSERT dbo.UsersTbl_New ON;

--    INSERT INTO dbo.UsersTbl_New
--    (
--        Id,
--        PersonId,
--        UserName,
--        PasswordHash,
--        Role
--    )
--    SELECT
--        Id,
--        Id,
--        UserName,
--        PasswordHash,
--        Role
--    FROM dbo.UsersTbl;

--    SET IDENTITY_INSERT dbo.UsersTbl_New OFF;

--    -- Verify the copied data

--    IF (SELECT COUNT(*) FROM dbo.UsersTbl_New) <> @UserCount
--        RAISERROR('User count mismatch.', 16, 1);

--    IF EXISTS
--    (
--        SELECT Id, Id, UserName, PasswordHash, Role
--        FROM dbo.UsersTbl

--        EXCEPT

--        SELECT Id, PersonId, UserName, PasswordHash, Role
--        FROM dbo.UsersTbl_New
--    )
--        RAISERROR('User data mismatch.', 16, 1);

--    -- Remove foreign keys referencing the old users table

--    DECLARE @DropSql NVARCHAR(MAX) = N'';

--    SELECT @DropSql = @DropSql +
--        N'ALTER TABLE ' +
--        QUOTENAME(OBJECT_SCHEMA_NAME(parent_object_id)) +
--        N'.' +
--        QUOTENAME(OBJECT_NAME(parent_object_id)) +
--        N' DROP CONSTRAINT ' +
--        QUOTENAME(name) + N';'
--    FROM sys.foreign_keys
--    WHERE referenced_object_id = OBJECT_ID('dbo.UsersTbl');

--    EXEC sp_executesql @DropSql;

--    -- Replace the old users table

--    DROP TABLE dbo.UsersTbl;

--    EXEC sp_rename
--        'dbo.UsersTbl_New',
--        'UsersTbl';

--    -- Restore foreign keys

--    ALTER TABLE dbo.WorkoutsTbl
--    ADD FOREIGN KEY (CreatedByUserId)
--        REFERENCES dbo.UsersTbl(Id);

--    ALTER TABLE dbo.WorkoutsTbl
--    ADD FOREIGN KEY (AssignedTraineeId)
--        REFERENCES dbo.TraineeTbl(Id);

--    ALTER TABLE dbo.WorkoutSessionsTbl
--    ADD FOREIGN KEY (TraineeId)
--        REFERENCES dbo.TraineeTbl(Id);

--    ALTER TABLE dbo.WeeklySchedulesTbl
--    ADD FOREIGN KEY (TraineeId)
--        REFERENCES dbo.TraineeTbl(Id);

--    ALTER TABLE dbo.TrainerCommentsTbl
--    ADD FOREIGN KEY (TrainerId)
--        REFERENCES dbo.TrainerTbl(Id);

--    ALTER TABLE dbo.TrainerCommentsTbl
--    ADD FOREIGN KEY (TraineeId)
--        REFERENCES dbo.TraineeTbl(Id);

--    ALTER TABLE dbo.FriendshipsTbl
--    ADD FOREIGN KEY (SenderId)
--        REFERENCES dbo.UsersTbl(Id);

--    ALTER TABLE dbo.FriendshipsTbl
--    ADD FOREIGN KEY (ReceiverId)
--        REFERENCES dbo.UsersTbl(Id);

--    ALTER TABLE dbo.WorkoutLikesTbl
--    ADD FOREIGN KEY (UserId)
--        REFERENCES dbo.UsersTbl(Id);

--    ALTER TABLE dbo.WorkoutCommentsTbl
--    ADD FOREIGN KEY (UserId)
--        REFERENCES dbo.UsersTbl(Id);

--    COMMIT TRANSACTION;

--    PRINT 'Migration completed successfully';

--END TRY
--BEGIN CATCH

--    IF @@TRANCOUNT > 0
--        ROLLBACK TRANSACTION;

--    PRINT ERROR_MESSAGE();

--END CATCH;
SELECT Id, PersonId, UserName, Role
FROM UsersTbl
ORDER BY Id;

SELECT * FROM TrainerTbl;

SELECT * FROM TraineeTbl;

SELECT COUNT(*) AS Workouts
FROM WorkoutsTbl;

SELECT COUNT(*) AS Sessions
FROM WorkoutSessionsTbl;