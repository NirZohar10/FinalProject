-- Run ONCE against the EXISTING GymTrackerDB.mdf, on a backed-up copy.
-- Do not run Create.sql or Insert.sql on that database.
SET XACT_ABORT ON;

IF OBJECT_ID(N'dbo.PersonTbl', N'U') IS NOT NULL
   OR OBJECT_ID(N'dbo.UsersTbl_New', N'U') IS NOT NULL
    THROW 50001, 'Migration already applied or incomplete. No changes made.', 1;

IF OBJECT_ID(N'dbo.UsersTbl', N'U') IS NULL
   OR COL_LENGTH(N'dbo.UsersTbl', N'FullName') IS NULL
   OR COL_LENGTH(N'dbo.UsersTbl', N'Email') IS NULL
   OR COLUMNPROPERTY(OBJECT_ID(N'dbo.UsersTbl'), 'Id', 'IsIdentity') <> 1
    THROW 50002, 'Unexpected schema. Open the original GymTrackerDB.', 1;

BEGIN TRY
    BEGIN TRANSACTION;

    -- Confirm the six external foreign keys match the original Create.sql.
    DECLARE @OldUsersId INT = OBJECT_ID(N'dbo.UsersTbl');
    DECLARE @UserCount INT = (SELECT COUNT(*) FROM dbo.UsersTbl);

    DECLARE @Expected TABLE (TableName SYSNAME, ColumnName SYSNAME);
    INSERT INTO @Expected VALUES
        ('WorkoutsTbl', 'CreatedByTrainerId'),
        ('WorkoutsTbl', 'AssignedTraineeId'),
        ('WorkoutSessionsTbl', 'TraineeId'),
        ('WeeklySchedulesTbl', 'TraineeId'),
        ('TrainerCommentsTbl', 'TrainerId'),
        ('TrainerCommentsTbl', 'TraineeId');

    DECLARE @Existing TABLE (TableName SYSNAME, ColumnName SYSNAME, ConstraintName SYSNAME);
    INSERT INTO @Existing
    SELECT OBJECT_NAME(fk.parent_object_id), pc.name, fk.name
    FROM sys.foreign_keys fk
    INNER JOIN sys.foreign_key_columns fkc ON fk.object_id = fkc.constraint_object_id
    INNER JOIN sys.columns pc ON pc.object_id = fkc.parent_object_id
        AND pc.column_id = fkc.parent_column_id
    WHERE fk.referenced_object_id = @OldUsersId
      AND fk.parent_object_id <> @OldUsersId;

    IF (SELECT COUNT(*) FROM @Existing) <> 6
       OR EXISTS (SELECT TableName, ColumnName FROM @Existing
                  EXCEPT SELECT TableName, ColumnName FROM @Expected)
       OR EXISTS (SELECT TableName, ColumnName FROM @Expected
                  EXCEPT SELECT TableName, ColumnName FROM @Existing)
        THROW 50003, 'Foreign keys differ from the expected schema. Migration cancelled.', 1;

    -- Parent: copy the original Ids exactly, not newly generated values.
    CREATE TABLE dbo.PersonTbl
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        FullName NVARCHAR(100) NOT NULL,
        Email NVARCHAR(100) NOT NULL UNIQUE
    );

    SET IDENTITY_INSERT dbo.PersonTbl ON;
    INSERT INTO dbo.PersonTbl (Id, FullName, Email)
    SELECT Id, FullName, Email FROM dbo.UsersTbl;
    SET IDENTITY_INSERT dbo.PersonTbl OFF;

    -- Child: no IDENTITY. The primary key references its parent.
    CREATE TABLE dbo.UsersTbl_New
    (
        Id INT PRIMARY KEY,
        PasswordHash NVARCHAR(255) NOT NULL,
        Role NVARCHAR(20) NOT NULL,
        TrainerId INT NULL,
        CONSTRAINT FK_Users_Person FOREIGN KEY (Id) REFERENCES dbo.PersonTbl(Id),
        CONSTRAINT CK_Users_Role CHECK (Role IN ('Admin', 'Trainer', 'Trainee'))
    );

    INSERT INTO dbo.UsersTbl_New (Id, PasswordHash, Role, TrainerId)
    SELECT Id, PasswordHash, Role, TrainerId FROM dbo.UsersTbl;

    ALTER TABLE dbo.UsersTbl_New WITH CHECK
        ADD CONSTRAINT FK_Users_Trainer FOREIGN KEY (TrainerId) REFERENCES dbo.UsersTbl_New(Id);

    -- Verify all six old columns and every Id survived the split.
    IF (SELECT COUNT(*) FROM dbo.PersonTbl) <> @UserCount
       OR (SELECT COUNT(*) FROM dbo.UsersTbl_New) <> @UserCount
       OR EXISTS (
           SELECT Id, FullName, Email, PasswordHash, Role, TrainerId FROM dbo.UsersTbl
           EXCEPT
           SELECT u.Id, p.FullName, p.Email, u.PasswordHash, u.Role, u.TrainerId
           FROM dbo.UsersTbl_New u INNER JOIN dbo.PersonTbl p ON p.Id = u.Id
       )
        THROW 50004, 'Data verification failed. Migration cancelled.', 1;

    -- The original Create.sql used unnamed constraints, so resolve their names.
    DECLARE @DropSql NVARCHAR(MAX) = N'';
    SELECT @DropSql = @DropSql + N'ALTER TABLE dbo.' + QUOTENAME(TableName)
        + N' DROP CONSTRAINT ' + QUOTENAME(ConstraintName) + N';'
    FROM @Existing;
    EXEC sys.sp_executesql @DropSql;

    -- Replace only the old user table. The other tables and rows remain intact.
    DROP TABLE dbo.UsersTbl;
    EXEC sys.sp_rename N'dbo.UsersTbl_New', N'UsersTbl', N'OBJECT';

    -- Restore the original foreign keys, with their original names.
    DECLARE @AddSql NVARCHAR(MAX) = N'';
    SELECT @AddSql = @AddSql + N'ALTER TABLE dbo.' + QUOTENAME(TableName)
        + N' WITH CHECK ADD CONSTRAINT ' + QUOTENAME(ConstraintName)
        + N' FOREIGN KEY (' + QUOTENAME(ColumnName) + N') REFERENCES dbo.UsersTbl(Id);'
    FROM @Existing;
    EXEC sys.sp_executesql @AddSql;

    COMMIT TRANSACTION;
    PRINT 'Migration successful';
    -- Dynamic SQL avoids a compile-time reference to the old UsersTbl shape.
    EXEC sys.sp_executesql N'SELECT COUNT(*) AS Persons FROM dbo.PersonTbl;
        SELECT COUNT(*) AS Users FROM dbo.UsersTbl;';
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0
        ROLLBACK TRANSACTION;
    THROW;
END CATCH;
