SET XACT_ABORT ON;
BEGIN TRANSACTION;

-- PersonTbl

SET IDENTITY_INSERT PersonTbl ON;

INSERT INTO PersonTbl (Id, FullName, Email)
VALUES
    (1, N'System Admin', 'admin@example.com'),
    (2, N'David Cohen', 'david@example.com'),
    (3, N'Daniel Levi', 'daniel@example.com'),
    (4, N'Roy Israel', 'roy@example.com'),
    (5, N'Noam Barak', 'noam@example.com'),
    (6, N'Amit Shalom', 'amit@example.com');

SET IDENTITY_INSERT PersonTbl OFF;


-- UsersTbl

INSERT INTO UsersTbl
    (Id, UserName, PasswordHash, Role, TrainerId)
VALUES
    (1, 'user1', 'TEST_ONLY', 'Admin', NULL),
    (2, 'user2', 'TEST_ONLY', 'Trainer', NULL),
    (3, 'user3', 'TEST_ONLY', 'Trainer', NULL);

INSERT INTO UsersTbl
    (Id, UserName, PasswordHash, Role, TrainerId)
VALUES
    (4, 'user4', 'TEST_ONLY', 'Trainee', 2),
    (5, 'user5', 'TEST_ONLY', 'Trainee', 2),
    (6, 'user6', 'TEST_ONLY', 'Trainee', 3);


-- ExercisesTbl

INSERT INTO ExercisesTbl
    (ExerciseName, MuscleGroup, Description, MediaUrl)
VALUES
    ('Bench Press', 'Chest', 'Barbell chest press', NULL),
    ('Incline Dumbbell Press', 'Chest', 'Incline chest press with dumbbells', NULL),
    ('Lat Pulldown', 'Back', 'Vertical pulling exercise', NULL),
    ('Barbell Row', 'Back', 'Bent over barbell row', NULL),
    ('Shoulder Press', 'Shoulders', 'Overhead shoulder press', NULL),
    ('Lateral Raise', 'Shoulders', 'Dumbbell lateral raise', NULL),
    ('Biceps Curl', 'Biceps', 'Dumbbell biceps curl', NULL),
    ('Triceps Pushdown', 'Triceps', 'Cable triceps extension', NULL),
    ('Squat', 'Legs', 'Barbell squat', NULL),
    ('Leg Press', 'Legs', 'Machine leg press', NULL),
    ('Leg Curl', 'Legs', 'Hamstring curl', NULL),
    ('Calf Raise', 'Calves', 'Standing calf raise', NULL);


-- WorkoutsTbl

INSERT INTO WorkoutsTbl
    (WorkoutName, Goal, CreatedByUserId, AssignedTraineeId)
VALUES
    ('Push', 'Muscle Growth', 2, 4),
    ('Pull', 'Muscle Growth', 2, 4),
    ('Legs', 'Strength', 2, 4),
    ('Upper Body', 'Muscle Growth', 2, 5),
    ('Full Body', 'General Fitness', 3, 6);


-- WorkoutExercisesTbl

INSERT INTO WorkoutExercisesTbl
    (WorkoutId, ExerciseId, OrderIndex, TargetSetsCount)
VALUES
    -- Push
    (1, 1, 1, 3),
    (1, 2, 2, 3),
    (1, 5, 3, 3),
    (1, 6, 4, 3),
    (1, 8, 5, 3),

    -- Pull
    (2, 3, 1, 3),
    (2, 4, 2, 3),
    (2, 7, 3, 3),

    -- Legs
    (3, 9, 1, 4),
    (3, 10, 2, 3),
    (3, 11, 3, 3),
    (3, 12, 4, 3),

    -- Upper Body
    (4, 1, 1, 3),
    (4, 3, 2, 3),
    (4, 5, 3, 3),
    (4, 7, 4, 2),
    (4, 8, 5, 2),

    -- Full Body
    (5, 9, 1, 3),
    (5, 1, 2, 3),
    (5, 3, 3, 3),
    (5, 5, 4, 3);


-- WorkoutSessionsTbl

INSERT INTO WorkoutSessionsTbl
    (WorkoutId, TraineeId, WorkoutDate, IsCompleted,
     Notes, Visibility)
VALUES
    (1, 4, '2026-12-01T17:00:00', 0, NULL, 'Private'),
    (1, 4, '2026-12-08T17:00:00', 0, NULL, 'Private'),
    (2, 4, '2026-12-09T18:00:00', 0, NULL, 'Private'),
    (3, 4, '2026-12-10T16:00:00', 0, NULL, 'Private'),
    (4, 5, '2026-12-11T17:00:00', 0, NULL, 'Private'),
    (5, 6, '2026-12-12T18:00:00', 0, NULL, 'Private'),
    (1, 4, '2026-12-15T17:00:00', 0, NULL, 'Private');


-- ExerciseSetsTbl

INSERT INTO ExerciseSetsTbl
    (WorkoutExerciseId, WorkoutSessionId, SetNumber,
     Weight, Reps, SetType, Intensity)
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

INSERT INTO WeeklySchedulesTbl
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

INSERT INTO TrainerCommentsTbl
    (TrainerId, TraineeId, WorkoutId, CommentText, CreatedAt)
VALUES
    (2, 4, 1, 'Great progress on bench press.', '2026-12-08T19:00:00'),
    (2, 4, 2, 'Focus on correct technique.', '2026-12-09T20:00:00'),
    (2, 4, 3, 'Keep your back straight during squats.', '2026-12-10T19:00:00'),
    (2, 5, 4, 'Good workout. Keep it up!', '2026-12-11T19:00:00'),
    (3, 6, 5, 'Remember to rest between workouts.', '2026-12-12T20:00:00'),
    (2, 4, NULL, 'Keep tracking your progress.', '2026-12-15T20:00:00');

COMMIT TRANSACTION;