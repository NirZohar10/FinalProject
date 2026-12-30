-- GymTracker initial test data
-- Run only on a newly created, empty database.

SET XACT_ABORT ON;

IF EXISTS (SELECT 1 FROM dbo.PersonTbl)
OR EXISTS (SELECT 1 FROM dbo.TrainerTbl)
OR EXISTS (SELECT 1 FROM dbo.TraineeTbl)
OR EXISTS (SELECT 1 FROM dbo.UsersTbl)
OR EXISTS (SELECT 1 FROM dbo.ExercisesTbl)
OR EXISTS (SELECT 1 FROM dbo.WorkoutsTbl)
OR EXISTS (SELECT 1 FROM dbo.WorkoutExercisesTbl)
OR EXISTS (SELECT 1 FROM dbo.WorkoutSessionsTbl)
OR EXISTS (SELECT 1 FROM dbo.ExerciseSetsTbl)
OR EXISTS (SELECT 1 FROM dbo.WeeklySchedulesTbl)
OR EXISTS (SELECT 1 FROM dbo.TrainerCommentsTbl)
OR EXISTS (SELECT 1 FROM dbo.FriendshipsTbl)
OR EXISTS (SELECT 1 FROM dbo.WorkoutLikesTbl)
OR EXISTS (SELECT 1 FROM dbo.WorkoutCommentsTbl)
BEGIN
    RAISERROR('The database is not empty.', 16, 1);
    RETURN;
END;

BEGIN TRY

    BEGIN TRANSACTION;


    -- PersonTbl

    SET IDENTITY_INSERT dbo.PersonTbl ON;

    INSERT INTO dbo.PersonTbl (Id, FullName, Email)
    VALUES
        (1, 'System Admin', 'admin@example.com'),
        (2, 'David Cohen', 'david@example.com'),
        (3, 'Daniel Levi', 'daniel@example.com'),
        (4, 'Roy Israel', 'roy@example.com'),
        (5, 'Noam Barak', 'noam@example.com'),
        (6, 'Amit Shalom', 'amit@example.com');

    SET IDENTITY_INSERT dbo.PersonTbl OFF;


    -- TrainerTbl

    INSERT INTO dbo.TrainerTbl (Id)
    VALUES
        (2),
        (3);


    -- TraineeTbl

    INSERT INTO dbo.TraineeTbl (Id, TrainerId)
    VALUES
        (4, 2),
        (5, 2),
        (6, 3);


    -- UsersTbl

    SET IDENTITY_INSERT dbo.UsersTbl ON;

    INSERT INTO dbo.UsersTbl
        (Id, PersonId, UserName, PasswordHash, Role)
    VALUES
        (1, 1, 'user1', 'TEST_ONLY', 'Admin'),
        (2, 2, 'user2', 'TEST_ONLY', 'Trainer'),
        (3, 3, 'user3', 'TEST_ONLY', 'Trainer'),
        (4, 4, 'user4', 'TEST_ONLY', 'Trainee'),
        (5, 5, 'user5', 'TEST_ONLY', 'Trainee'),
        (6, 6, 'user6', 'TEST_ONLY', 'Trainee');

    SET IDENTITY_INSERT dbo.UsersTbl OFF;


    -- ExercisesTbl

    SET IDENTITY_INSERT dbo.ExercisesTbl ON;

    INSERT INTO dbo.ExercisesTbl
        (Id, ExerciseName, MuscleGroup, Description, MediaUrl)
    VALUES
        (1, 'Bench Press', 'Chest',
            'Barbell chest press', NULL),

        (2, 'Incline Dumbbell Press', 'Chest',
            'Incline chest press with dumbbells', NULL),

        (3, 'Lat Pulldown', 'Back',
            'Vertical pulling exercise', NULL),

        (4, 'Barbell Row', 'Back',
            'Bent over barbell row', NULL),

        (5, 'Shoulder Press', 'Shoulders',
            'Overhead shoulder press', NULL),

        (6, 'Lateral Raise', 'Shoulders',
            'Dumbbell lateral raise', NULL),

        (7, 'Biceps Curl', 'Biceps',
            'Dumbbell biceps curl', NULL),

        (8, 'Triceps Pushdown', 'Triceps',
            'Cable triceps extension', NULL),

        (9, 'Squat', 'Legs',
            'Barbell squat', NULL),

        (10, 'Leg Press', 'Legs',
            'Machine leg press', NULL),

        (11, 'Leg Curl', 'Legs',
            'Hamstring curl', NULL),

        (12, 'Calf Raise', 'Calves',
            'Standing calf raise', NULL);

    SET IDENTITY_INSERT dbo.ExercisesTbl OFF;


    -- WorkoutsTbl

    SET IDENTITY_INSERT dbo.WorkoutsTbl ON;

    INSERT INTO dbo.WorkoutsTbl
        (Id, WorkoutName, Goal,
         CreatedByUserId, AssignedTraineeId)
    VALUES
        (1, 'Push', 'Muscle Growth', 2, 4),
        (2, 'Pull', 'Muscle Growth', 2, 4),
        (3, 'Legs', 'Strength', 2, 4),
        (4, 'Upper Body', 'Muscle Growth', 2, 5),
        (5, 'Full Body', 'General Fitness', 3, 6);

    SET IDENTITY_INSERT dbo.WorkoutsTbl OFF;


    -- WorkoutExercisesTbl

    SET IDENTITY_INSERT dbo.WorkoutExercisesTbl ON;

    INSERT INTO dbo.WorkoutExercisesTbl
        (Id, WorkoutId, ExerciseId,
         OrderIndex, TargetSetsCount)
    VALUES

        -- Push

        (1, 1, 1, 1, 3),
        (2, 1, 2, 2, 3),
        (3, 1, 5, 3, 3),
        (4, 1, 6, 4, 3),
        (5, 1, 8, 5, 3),

        -- Pull

        (6, 2, 3, 1, 3),
        (7, 2, 4, 2, 3),
        (8, 2, 7, 3, 3),

        -- Legs

        (9, 3, 9, 1, 4),
        (10, 3, 10, 2, 3),
        (11, 3, 11, 3, 3),
        (12, 3, 12, 4, 3),

        -- Upper Body

        (13, 4, 1, 1, 3),
        (14, 4, 3, 2, 3),
        (15, 4, 5, 3, 3),
        (16, 4, 7, 4, 2),
        (17, 4, 8, 5, 2),

        -- Full Body

        (18, 5, 9, 1, 3),
        (19, 5, 1, 2, 3),
        (20, 5, 3, 3, 3),
        (21, 5, 5, 4, 3);

    SET IDENTITY_INSERT dbo.WorkoutExercisesTbl OFF;


    -- WorkoutSessionsTbl

    SET IDENTITY_INSERT dbo.WorkoutSessionsTbl ON;

    INSERT INTO dbo.WorkoutSessionsTbl
        (Id, WorkoutId, TraineeId, WorkoutDate,
         IsCompleted, Notes, Visibility)
    VALUES
        (1, 1, 4, '2026-12-01T17:00:00',
            0, NULL, 'Private'),

        (2, 1, 4, '2026-12-08T17:00:00',
            0, NULL, 'Private'),

        (3, 2, 4, '2026-12-09T18:00:00',
            0, NULL, 'Private'),

        (4, 3, 4, '2026-12-10T16:00:00',
            0, NULL, 'Private'),

        (5, 4, 5, '2026-12-11T17:00:00',
            0, NULL, 'Private'),

        (6, 5, 6, '2026-12-12T18:00:00',
            0, NULL, 'Private'),

        (7, 1, 4, '2026-12-15T17:00:00',
            0, NULL, 'Private');

    SET IDENTITY_INSERT dbo.WorkoutSessionsTbl OFF;


    -- ExerciseSetsTbl

    INSERT INTO dbo.ExerciseSetsTbl
        (WorkoutExerciseId, WorkoutSessionId,
         SetNumber, Weight, Reps, SetType, Intensity)
    VALUES

        -- Bench Press - First Session

        (1, 1, 1, 60, 10, 'Normal', 'RIR 2'),
        (1, 1, 2, 60, 9, 'Normal', 'RIR 1'),
        (1, 1, 3, 60, 8, 'Normal', 'Failure'),

        -- Bench Press - Second Session

        (1, 2, 1, 62.5, 10, 'Normal', 'RIR 2'),
        (1, 2, 2, 62.5, 9, 'Normal', 'RIR 1'),
        (1, 2, 3, 62.5, 8, 'Normal', 'Failure'),

        -- Incline Dumbbell Press

        (2, 1, 1, 20, 12, 'Normal', 'RIR 2'),
        (2, 1, 2, 22.5, 10, 'Normal', 'RIR 1'),
        (2, 1, 3, 15, 15, 'Drop Set', 'Failure'),

        -- Lat Pulldown

        (6, 3, 1, 50, 12, 'Normal', 'RIR 2'),
        (6, 3, 2, 55, 10, 'Normal', 'RIR 1'),
        (6, 3, 3, 55, 8, 'Normal', 'Failure'),

        -- Squat

        (9, 4, 1, 60, 12, 'Warmup', 'RIR 4'),
        (9, 4, 2, 80, 8, 'Normal', 'RIR 2'),
        (9, 4, 3, 85, 6, 'Normal', 'RIR 1'),
        (9, 4, 4, 85, 6, 'Normal', 'RIR 1'),

        -- Upper Body

        (13, 5, 1, 40, 12, 'Normal', 'RIR 2'),
        (13, 5, 2, 40, 10, 'Normal', 'RIR 1'),
        (13, 5, 3, 40, 9, 'Normal', 'Failure'),

        -- Full Body

        (18, 6, 1, 50, 10, 'Normal', 'RIR 2'),
        (18, 6, 2, 50, 10, 'Normal', 'RIR 2'),
        (18, 6, 3, 55, 8, 'Normal', 'RIR 1'),

        -- Latest Session

        (1, 7, 1, 65, 10, 'Normal', 'RIR 2'),
        (1, 7, 2, 65, 9, 'Normal', 'RIR 1');


    -- WeeklySchedulesTbl

    INSERT INTO dbo.WeeklySchedulesTbl
        (TraineeId, WorkoutId, DayOfWeek, Notes)
    VALUES
        (4, 1, 1, 'Push workout'),
        (4, 2, 3, 'Pull workout'),
        (4, 3, 5, 'Legs workout'),
        (5, 4, 2, 'Upper body workout'),
        (5, 4, 5, 'Upper body workout'),
        (6, 5, 1, 'Full body workout'),
        (6, 5, 4, 'Full body workout');


    -- TrainerCommentsTbl

    INSERT INTO dbo.TrainerCommentsTbl
        (TrainerId, TraineeId, WorkoutId,
         CommentText, CreatedAt)
    VALUES
        (2, 4, 1,
         'Great progress on bench press.',
         '2026-12-08T19:00:00'),

        (2, 4, 2,
         'Focus on correct technique.',
         '2026-12-09T20:00:00'),

        (2, 4, 3,
         'Keep your back straight during squats.',
         '2026-12-10T19:00:00'),

        (2, 5, 4,
         'Good workout. Keep it up!',
         '2026-12-11T19:00:00'),

        (3, 6, 5,
         'Remember to rest between workouts.',
         '2026-12-12T20:00:00'),

        (2, 4, NULL,
         'Keep tracking your progress.',
         '2026-12-15T20:00:00');


    -- Social tables intentionally remain empty.

    COMMIT TRANSACTION;

    PRINT 'Initial test data inserted successfully.';

END TRY
BEGIN CATCH

    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    DECLARE @ErrorMessage NVARCHAR(4000);
    SET @ErrorMessage = ERROR_MESSAGE();

    RAISERROR('%s', 16, 1, @ErrorMessage);

END CATCH;