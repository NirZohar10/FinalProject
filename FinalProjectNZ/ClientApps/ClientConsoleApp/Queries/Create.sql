CREATE TABLE PersonTbl
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) NOT NULL UNIQUE
);

CREATE TABLE UsersTbl
(
    Id INT PRIMARY KEY,
    PasswordHash NVARCHAR(255) NOT NULL,
    Role NVARCHAR(20) NOT NULL,
    TrainerId INT NULL,

    FOREIGN KEY (Id) REFERENCES PersonTbl(Id),
    FOREIGN KEY (TrainerId) REFERENCES UsersTbl(Id),
    CHECK (Role IN ('Admin', 'Trainer', 'Trainee'))
);


CREATE TABLE ExercisesTbl
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    ExerciseName NVARCHAR(100) NOT NULL,
    MuscleGroup NVARCHAR(50) NOT NULL,
    Description NVARCHAR(1000),
    MediaUrl NVARCHAR(500)
);


CREATE TABLE WorkoutsTbl
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    WorkoutName NVARCHAR(100) NOT NULL,
    Goal NVARCHAR(500),
    CreatedByTrainerId INT NOT NULL,
    AssignedTraineeId INT NOT NULL,

    FOREIGN KEY (CreatedByTrainerId) REFERENCES UsersTbl(Id),
    FOREIGN KEY (AssignedTraineeId) REFERENCES UsersTbl(Id)
);


CREATE TABLE WorkoutExercisesTbl
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    WorkoutId INT NOT NULL,
    ExerciseId INT NOT NULL,
    OrderIndex INT NOT NULL,
    TargetSetsCount INT NOT NULL,

    FOREIGN KEY (WorkoutId) REFERENCES WorkoutsTbl(Id),
    FOREIGN KEY (ExerciseId) REFERENCES ExercisesTbl(Id),

    CHECK (OrderIndex > 0),
    CHECK (TargetSetsCount > 0),
    UNIQUE (WorkoutId, OrderIndex)
);


CREATE TABLE WorkoutSessionsTbl
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    WorkoutId INT NOT NULL,
    TraineeId INT NOT NULL,
    WorkoutDate DATETIME NOT NULL,
    IsCompleted BIT NOT NULL DEFAULT 0,

    FOREIGN KEY (WorkoutId) REFERENCES WorkoutsTbl(Id),
    FOREIGN KEY (TraineeId) REFERENCES UsersTbl(Id)
);


CREATE TABLE ExerciseSetsTbl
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
        REFERENCES WorkoutExercisesTbl(Id),

    FOREIGN KEY (WorkoutSessionId)
        REFERENCES WorkoutSessionsTbl(Id),

    CHECK (SetNumber > 0),
    CHECK (Weight >= 0),
    CHECK (Reps >= 0),

    UNIQUE (WorkoutExerciseId, WorkoutSessionId, SetNumber)
);


CREATE TABLE WeeklySchedulesTbl
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    TraineeId INT NOT NULL,
    WorkoutId INT NOT NULL,
    DayOfWeek INT NOT NULL,
    Notes NVARCHAR(500),

    FOREIGN KEY (TraineeId) REFERENCES UsersTbl(Id),
    FOREIGN KEY (WorkoutId) REFERENCES WorkoutsTbl(Id),

    CHECK (DayOfWeek BETWEEN 1 AND 7)
);


CREATE TABLE TrainerCommentsTbl
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    TrainerId INT NOT NULL,
    TraineeId INT NOT NULL,
    WorkoutId INT NULL,
    CommentText NVARCHAR(1000) NOT NULL,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),

    FOREIGN KEY (TrainerId) REFERENCES UsersTbl(Id),
    FOREIGN KEY (TraineeId) REFERENCES UsersTbl(Id),
    FOREIGN KEY (WorkoutId) REFERENCES WorkoutsTbl(Id)
);
