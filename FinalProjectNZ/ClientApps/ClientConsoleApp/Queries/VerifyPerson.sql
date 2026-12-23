-- Run after migration and again after running Program.cs.
SELECT COUNT(*) AS Persons FROM dbo.PersonTbl;
SELECT COUNT(*) AS Users FROM dbo.UsersTbl;
SELECT COUNT(*) AS Exercises FROM dbo.ExercisesTbl;
SELECT COUNT(*) AS Workouts FROM dbo.WorkoutsTbl;
SELECT COUNT(*) AS WorkoutExercises FROM dbo.WorkoutExercisesTbl;
SELECT COUNT(*) AS WorkoutSessions FROM dbo.WorkoutSessionsTbl;
SELECT COUNT(*) AS ExerciseSets FROM dbo.ExerciseSetsTbl;
SELECT COUNT(*) AS WeeklySchedules FROM dbo.WeeklySchedulesTbl;
SELECT COUNT(*) AS TrainerComments FROM dbo.TrainerCommentsTbl;

-- Expected: 0 orphaned parent rows and 0 orphaned child rows.
SELECT COUNT(*) AS PersonsWithoutUser
FROM dbo.PersonTbl p LEFT JOIN dbo.UsersTbl u ON p.Id = u.Id WHERE u.Id IS NULL;

SELECT COUNT(*) AS UsersWithoutPerson
FROM dbo.UsersTbl u LEFT JOIN dbo.PersonTbl p ON p.Id = u.Id WHERE p.Id IS NULL;

-- Id and TrainerId values must remain the same as in the original database.
SELECT u.Id, p.FullName, p.Email, u.Role, u.TrainerId
FROM dbo.UsersTbl u INNER JOIN dbo.PersonTbl p ON u.Id = p.Id ORDER BY u.Id;
