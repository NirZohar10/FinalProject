SET XACT_ABORT ON;

BEGIN TRY

    BEGIN TRANSACTION;

    -- Check the existing database structure

    IF COL_LENGTH('dbo.WorkoutsTbl', 'CreatedByTrainerId') IS NULL
        OR COL_LENGTH('dbo.WorkoutsTbl', 'CreatedByUserId') IS NOT NULL
        OR COL_LENGTH('dbo.WorkoutSessionsTbl', 'Notes') IS NOT NULL
        OR COL_LENGTH('dbo.WorkoutSessionsTbl', 'Visibility') IS NOT NULL
        OR OBJECT_ID('dbo.FriendshipsTbl', 'U') IS NOT NULL
        OR OBJECT_ID('dbo.WorkoutLikesTbl', 'U') IS NOT NULL
        OR OBJECT_ID('dbo.WorkoutCommentsTbl', 'U') IS NOT NULL
    BEGIN
        RAISERROR(
            'Unexpected schema or migration already applied.',
            16, 1
        );
    END


    -- Rename the workout creator column

    EXEC sp_rename
        'dbo.WorkoutsTbl.CreatedByTrainerId',
        'CreatedByUserId',
        'COLUMN';


    -- Add notes and visibility

    ALTER TABLE dbo.WorkoutSessionsTbl
    ADD Notes NVARCHAR(1000) NULL,
        Visibility NVARCHAR(20) NOT NULL
        DEFAULT 'Private'
        CHECK (Visibility IN ('Private', 'Friends', 'Public'));


    -- Create FriendshipsTbl

    CREATE TABLE dbo.FriendshipsTbl
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        SenderId INT NOT NULL,
        ReceiverId INT NOT NULL,
        Status NVARCHAR(20) NOT NULL DEFAULT 'Pending',
        RequestDate DATETIME NOT NULL DEFAULT GETDATE(),

        FirstUserId AS
        (
            CASE
                WHEN SenderId < ReceiverId THEN SenderId
                ELSE ReceiverId
            END
        ) PERSISTED,

        SecondUserId AS
        (
            CASE
                WHEN SenderId < ReceiverId THEN ReceiverId
                ELSE SenderId
            END
        ) PERSISTED,

        FOREIGN KEY (SenderId)
            REFERENCES dbo.UsersTbl(Id),

        FOREIGN KEY (ReceiverId)
            REFERENCES dbo.UsersTbl(Id),

        CHECK (SenderId <> ReceiverId),

        CHECK (Status IN ('Pending', 'Accepted', 'Rejected')),

        UNIQUE (FirstUserId, SecondUserId)
    );


    -- Create WorkoutLikesTbl

    CREATE TABLE dbo.WorkoutLikesTbl
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        UserId INT NOT NULL,
        WorkoutSessionId INT NOT NULL,
        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),

        FOREIGN KEY (UserId)
            REFERENCES dbo.UsersTbl(Id),

        FOREIGN KEY (WorkoutSessionId)
            REFERENCES dbo.WorkoutSessionsTbl(Id),

        UNIQUE (UserId, WorkoutSessionId)
    );


    -- Create WorkoutCommentsTbl

    CREATE TABLE dbo.WorkoutCommentsTbl
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        UserId INT NOT NULL,
        WorkoutSessionId INT NOT NULL,
        CommentText NVARCHAR(1000) NOT NULL,
        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),

        FOREIGN KEY (UserId)
            REFERENCES dbo.UsersTbl(Id),

        FOREIGN KEY (WorkoutSessionId)
            REFERENCES dbo.WorkoutSessionsTbl(Id),

        CHECK (LEN(LTRIM(RTRIM(CommentText))) > 0)
    );


    COMMIT TRANSACTION;

    PRINT 'Migration completed successfully';

END TRY

BEGIN CATCH

    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    DECLARE @ErrorMessage NVARCHAR(4000);

    SET @ErrorMessage = ERROR_MESSAGE();

    RAISERROR('%s', 16, 1, @ErrorMessage);

END CATCH