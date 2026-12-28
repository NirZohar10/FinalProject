-- Verify all database tables

SELECT COUNT(*) AS Persons
FROM PersonTbl;

SELECT COUNT(*) AS Users
FROM UsersTbl;

SELECT COUNT(*) AS Exercises
FROM ExercisesTbl;

SELECT COUNT(*) AS Workouts
FROM WorkoutsTbl;

SELECT COUNT(*) AS WorkoutExercises
FROM WorkoutExercisesTbl;

SELECT COUNT(*) AS WorkoutSessions
FROM WorkoutSessionsTbl;

SELECT COUNT(*) AS ExerciseSets
FROM ExerciseSetsTbl;

SELECT COUNT(*) AS WeeklySchedules
FROM WeeklySchedulesTbl;

SELECT COUNT(*) AS TrainerComments
FROM TrainerCommentsTbl;

SELECT COUNT(*) AS Friendships
FROM FriendshipsTbl;

SELECT COUNT(*) AS WorkoutLikes
FROM WorkoutLikesTbl;

SELECT COUNT(*) AS WorkoutComments
FROM WorkoutCommentsTbl;


-- Verify workout creators and trainees

SELECT Id, CreatedByUserId, AssignedTraineeId
FROM WorkoutsTbl
ORDER BY Id;


-- Verify notes and visibility

SELECT Id, Notes, Visibility
FROM WorkoutSessionsTbl
ORDER BY Id;


-- Verify inheritance

SELECT COUNT(*) AS PersonsWithoutUser
FROM PersonTbl p
LEFT JOIN UsersTbl u ON p.Id = u.Id
WHERE u.Id IS NULL;


SELECT COUNT(*) AS UsersWithoutPerson
FROM UsersTbl u
LEFT JOIN PersonTbl p ON u.Id = p.Id
WHERE p.Id IS NULL;