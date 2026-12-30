-- GymTracker database creation
-- Run only on a new, empty database.

SET XACT_ABORT ON;

IF EXISTS
(
    SELECT 1
    FROM sys.tables
    WHERE schema_id = SCHEMA_ID('dbo')
    AND name IN
    (
        'PersonTbl',
        'TrainerTbl',
        'TraineeTbl',
        'UsersTbl',
        'ExercisesTbl',
        'WorkoutsTbl',
        'WorkoutExercisesTbl',
        'WorkoutSessionsTbl',
        'ExerciseSetsTbl',
        'WeeklySchedulesTbl',
        'TrainerCommentsTbl',
        'FriendshipsTbl',
        'WorkoutLikesTbl',
        'WorkoutCommentsTbl'
    )
)
BEGIN
    RAISERROR('GymTracker tables already exist.', 16, 1);
    RETURN;
END;

BEGIN TRY

    BEGIN TRANSACTION;

    CREATE TABLE dbo.PersonTbl
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        FullName NVARCHAR(100) NOT NULL,
        Email NVARCHAR(100) NOT NULL UNIQUE
    );


    CREATE TABLE dbo.TrainerTbl
    (
        Id INT PRIMARY KEY,

        FOREIGN KEY (Id)
            REFERENCES dbo.PersonTbl(Id)
    );


    CREATE TABLE dbo.TraineeTbl
    (
        Id INT PRIMARY KEY,
        TrainerId INT NULL,

        FOREIGN KEY (Id)
            REFERENCES dbo.PersonTbl(Id),

        FOREIGN KEY (TrainerId)
            REFERENCES dbo.TrainerTbl(Id)
    );


    CREATE TABLE dbo.UsersTbl
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        PersonId INT NOT NULL UNIQUE,
        UserName NVARCHAR(50) NOT NULL UNIQUE,
        PasswordHash NVARCHAR(255) NOT NULL,
        Role NVARCHAR(20) NOT NULL,

        FOREIGN KEY (PersonId)
            REFERENCES dbo.PersonTbl(Id),

        CHECK (Role IN ('Admin', 'Trainer', 'Trainee'))
    );


    CREATE TABLE dbo.ExercisesTbl
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        ExerciseName NVARCHAR(100) NOT NULL,
        MuscleGroup NVARCHAR(50) NOT NULL,
        Description NVARCHAR(1000),
        MediaUrl NVARCHAR(500)
    );


    CREATE TABLE dbo.WorkoutsTbl
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        WorkoutName NVARCHAR(100) NOT NULL,
        Goal NVARCHAR(500),
        CreatedByUserId INT NOT NULL,
        AssignedTraineeId INT NOT NULL,

        FOREIGN KEY (CreatedByUserId)
            REFERENCES dbo.UsersTbl(Id),

        FOREIGN KEY (AssignedTraineeId)
            REFERENCES dbo.TraineeTbl(Id)
    );


    CREATE TABLE dbo.WorkoutExercisesTbl
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        WorkoutId INT NOT NULL,
        ExerciseId INT NOT NULL,
        OrderIndex INT NOT NULL,
        TargetSetsCount INT NOT NULL,

        FOREIGN KEY (WorkoutId)
            REFERENCES dbo.WorkoutsTbl(Id),

        FOREIGN KEY (ExerciseId)
            REFERENCES dbo.ExercisesTbl(Id),

        CHECK (OrderIndex > 0),
        CHECK (TargetSetsCount > 0),

        UNIQUE (WorkoutId, OrderIndex)
    );


    CREATE TABLE dbo.WorkoutSessionsTbl
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        WorkoutId INT NOT NULL,
        TraineeId INT NOT NULL,
        WorkoutDate DATETIME NOT NULL,
        IsCompleted BIT NOT NULL DEFAULT 0,
        Notes NVARCHAR(1000) NULL,
        Visibility NVARCHAR(20) NOT NULL DEFAULT 'Private',

        FOREIGN KEY (WorkoutId)
            REFERENCES dbo.WorkoutsTbl(Id),

        FOREIGN KEY (TraineeId)
            REFERENCES dbo.TraineeTbl(Id),

        CHECK
        (
            Visibility IN ('Private', 'Friends', 'Public')
        )
    );


    CREATE TABLE dbo.ExerciseSetsTbl
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        WorkoutExerciseId INT NOT NULL,
        WorkoutSessionId INT NOT NULL,
        SetNumber INT NOT NULL,
        Weight FLOAT NOT NULL,
        Reps INT NOT NULL,
        SetType NVARCHAR(30) NOT NULL,
        Intensity NVARCHAR(30),

        FOREIGN KEY (WorkoutExerciseId)
            REFERENCES dbo.WorkoutExercisesTbl(Id),

        FOREIGN KEY (WorkoutSessionId)
            REFERENCES dbo.WorkoutSessionsTbl(Id),

        CHECK (SetNumber > 0),
        CHECK (Weight >= 0),
        CHECK (Reps >= 0),

        UNIQUE
        (
            WorkoutExerciseId,
            WorkoutSessionId,
            SetNumber
        )
    );


    CREATE TABLE dbo.WeeklySchedulesTbl
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        TraineeId INT NOT NULL,
        WorkoutId INT NOT NULL,
        DayOfWeek INT NOT NULL,
        Notes NVARCHAR(500),

        FOREIGN KEY (TraineeId)
            REFERENCES dbo.TraineeTbl(Id),

        FOREIGN KEY (WorkoutId)
            REFERENCES dbo.WorkoutsTbl(Id),

        CHECK (DayOfWeek BETWEEN 1 AND 7)
    );


    CREATE TABLE dbo.TrainerCommentsTbl
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        TrainerId INT NOT NULL,
        TraineeId INT NOT NULL,
        WorkoutId INT NULL,
        CommentText NVARCHAR(1000) NOT NULL,
        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),

        FOREIGN KEY (TrainerId)
            REFERENCES dbo.TrainerTbl(Id),

        FOREIGN KEY (TraineeId)
            REFERENCES dbo.TraineeTbl(Id),

        FOREIGN KEY (WorkoutId)
            REFERENCES dbo.WorkoutsTbl(Id)
    );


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

        CHECK
        (
            Status IN ('Pending', 'Accepted', 'Rejected')
        ),

        UNIQUE (FirstUserId, SecondUserId)
    );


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

    PRINT 'Database tables created successfully.';

END TRY
BEGIN CATCH

    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    DECLARE @ErrorMessage NVARCHAR(4000);
    SET @ErrorMessage = ERROR_MESSAGE();

    RAISERROR('%s', 16, 1, @ErrorMessage);

END CATCH;