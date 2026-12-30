using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;
using ViewModel;

namespace ClientConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            RunAsync().GetAwaiter().GetResult();
            Console.ReadLine();
        }

        static async Task RunAsync()
        {
            UserDB userDB = new UserDB();
            TraineeDB traineeDB = new TraineeDB();
            WorkoutDB workoutDB = new WorkoutDB();
            WorkoutExerciseDB workoutExerciseDB =
                new WorkoutExerciseDB();

            WorkoutSessionDB sessionDB =
                new WorkoutSessionDB();

            ExerciseSetDB setDB = new ExerciseSetDB();

            string suffix = Guid.NewGuid()
                .ToString("N").Substring(0, 8);

            Trainee trainee = new Trainee()
            {
                FullName = "History Test Trainee",
                Email = "history" + suffix + "@example.com",
                Trainer = null
            };

            User user = new User()
            {
                UserName = "history" + suffix,
                PasswordHash = "TestPasswordHash",
                Role = "Trainee",
                Person = trainee
            };

            Workout workout1 = new Workout()
            {
                WorkoutName = "History Workout A",
                Goal = "Test",
                CreatedByUser = user,
                AssignedTrainee = trainee
            };

            Workout workout2 = new Workout()
            {
                WorkoutName = "History Workout B",
                Goal = "Test",
                CreatedByUser = user,
                AssignedTrainee = trainee
            };

            Exercise exercise =
                new ExerciseDB().SelectAll().First();

            WorkoutExercise exercise1 =
                new WorkoutExercise()
                {
                    Workout = workout1,
                    Exercise = exercise,
                    OrderIndex = 1,
                    TargetSetsCount = 3
                };

            WorkoutExercise exercise2 =
                new WorkoutExercise()
                {
                    Workout = workout2,
                    Exercise = exercise,
                    OrderIndex = 1,
                    TargetSetsCount = 2
                };

            WorkoutSession previousSession =
                new WorkoutSession()
                {
                    Workout = workout1,
                    Trainee = trainee,
                    WorkoutDate = DateTime.Now.AddDays(-3),
                    IsCompleted = true,
                    Notes = "Previous workout",
                    Visibility = "Private"
                };

            WorkoutSession otherSession =
                new WorkoutSession()
                {
                    Workout = workout2,
                    Trainee = trainee,
                    WorkoutDate = DateTime.Now.AddDays(-2),
                    IsCompleted = true,
                    Notes = "Latest exercise",
                    Visibility = "Private"
                };

            WorkoutSession currentSession =
                new WorkoutSession()
                {
                    Workout = workout1,
                    Trainee = trainee,
                    WorkoutDate = DateTime.Now,
                    IsCompleted = false,
                    Visibility = "Private"
                };

            List<ExerciseSet> sets = new List<ExerciseSet>()
            {
                CreateSet(exercise1, previousSession, 1, 60, 10),
                CreateSet(exercise1, previousSession, 2, 65, 9),
                CreateSet(exercise1, previousSession, 3, 70, 8),

                CreateSet(exercise2, otherSession, 1, 80, 10),
                CreateSet(exercise2, otherSession, 2, 85, 8)
            };

            try
            {
                BaseDB.ClearChanges();

                // Queue all insert operations

                traineeDB.Insert(trainee);
                userDB.Insert(user);

                workoutDB.Insert(workout1);
                workoutDB.Insert(workout2);

                workoutExerciseDB.Insert(exercise1);
                workoutExerciseDB.Insert(exercise2);

                sessionDB.Insert(previousSession);
                sessionDB.Insert(otherSession);
                sessionDB.Insert(currentSession);

                foreach (ExerciseSet set in sets)
                {
                    setDB.Insert(set);
                }

                int rows = await BaseDB.SaveChangesAsync();

                Console.WriteLine("=== INSERT TEST ===");
                Console.WriteLine("Inserted rows: " + rows);
                Console.WriteLine("User ID: " + user.Id);
                Console.WriteLine("Person ID: " + trainee.Id);

                bool differentIds = user.Id != trainee.Id;

                Console.WriteLine(
                    "Different IDs: " + differentIds);

                Console.WriteLine();
                Console.WriteLine("=== PREVIOUS SETS TEST ===");

                double[] expectedWorkoutWeights =
                    { 60, 65, 70 };

                double[] expectedExerciseWeights =
                    { 80, 85 };

                int[] expectedWorkoutReps = { 10, 9, 8 };
                int[] expectedExerciseReps = { 10, 8 };

                bool allPassed = differentIds && rows == 15;

                for (int i = 1; i <= 3; i++)
                {
                    ExerciseSet previousWorkout =
                        setDB.SelectPreviousWorkoutSet(
                            currentSession.Id,
                            exercise1.Id,
                            i);

                    ExerciseSet previousExercise =
                        setDB.SelectPreviousExerciseSet(
                            currentSession.Id,
                            exercise1.Id,
                            i);

                    bool workoutCorrect =
                        previousWorkout != null &&
                        previousWorkout.SetNumber == i &&
                        previousWorkout.Weight ==
                            expectedWorkoutWeights[i - 1] &&
                        previousWorkout.Reps ==
                            expectedWorkoutReps[i - 1] &&
                        previousWorkout.Intensity == "RIR 2" &&
                        previousWorkout.WorkoutSession.Id ==
                            previousSession.Id;

                    bool exerciseCorrect;

                    if (i <= 2)
                    {
                        exerciseCorrect =
                            previousExercise != null &&
                            previousExercise.SetNumber == i &&
                            previousExercise.Weight ==
                                expectedExerciseWeights[i - 1] &&
                            previousExercise.Reps ==
                                expectedExerciseReps[i - 1] &&
                            previousExercise.Intensity == "RIR 2" &&
                            previousExercise.WorkoutSession.Id ==
                                otherSession.Id;
                    }
                    else
                    {
                        exerciseCorrect =
                            previousExercise == null;
                    }

                    Console.WriteLine();
                    Console.WriteLine("Set number: " + i);

                    Console.WriteLine(
                        "Previous workout: " +
                        FormatSet(previousWorkout));

                    Console.WriteLine(
                        "Previous exercise: " +
                        FormatSet(previousExercise));

                    Console.WriteLine(
                        "Workout result correct: " +
                        workoutCorrect);

                    Console.WriteLine(
                        "Exercise result correct: " +
                        exerciseCorrect);

                    if (!workoutCorrect || !exerciseCorrect)
                    {
                        allPassed = false;
                    }
                }

                Console.WriteLine();

                if (allPassed)
                {
                    Console.WriteLine(
                        "ALL HISTORY TESTS PASSED");
                }
                else
                {
                    Console.WriteLine(
                        "HISTORY TEST FAILED");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR: " + ex.Message);
            }
            finally
            {
                BaseDB.ClearChanges();

                // Delete test data in reverse order

                foreach (ExerciseSet set in sets)
                {
                    if (set.Id > 0)
                        setDB.Delete(set);
                }

                if (currentSession.Id > 0)
                    sessionDB.Delete(currentSession);

                if (otherSession.Id > 0)
                    sessionDB.Delete(otherSession);

                if (previousSession.Id > 0)
                    sessionDB.Delete(previousSession);

                if (exercise2.Id > 0)
                    workoutExerciseDB.Delete(exercise2);

                if (exercise1.Id > 0)
                    workoutExerciseDB.Delete(exercise1);

                if (workout2.Id > 0)
                    workoutDB.Delete(workout2);

                if (workout1.Id > 0)
                    workoutDB.Delete(workout1);

                if (user.Id > 0)
                    userDB.Delete(user);

                if (trainee.Id > 0)
                    traineeDB.Delete(trainee);

                Console.WriteLine();
                Console.WriteLine("=== CLEANUP ===");

                try
                {
                    int deletedRows =
                        await BaseDB.SaveChangesAsync();

                    Console.WriteLine(
                        "Deleted rows: " + deletedRows);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(
                        "Cleanup error: " + ex.Message);
                }
            }

            Console.WriteLine();
            Console.WriteLine("=== FINAL COUNTS ===");

            Console.WriteLine(
                "Users: " + userDB.SelectAll().Count);

            Console.WriteLine(
                "Trainees: " + traineeDB.SelectAll().Count);

            Console.WriteLine(
                "Workouts: " + workoutDB.SelectAll().Count);

            Console.WriteLine(
                "Workout exercises: " +
                workoutExerciseDB.SelectAll().Count);

            Console.WriteLine(
                "Sessions: " + sessionDB.SelectAll().Count);

            Console.WriteLine(
                "Exercise sets: " + setDB.SelectAll().Count);
        }

        static ExerciseSet CreateSet(
            WorkoutExercise exercise,
            WorkoutSession session,
            int setNumber,
            double weight,
            int reps)
        {
            return new ExerciseSet()
            {
                WorkoutExercise = exercise,
                WorkoutSession = session,
                SetNumber = setNumber,
                Weight = weight,
                Reps = reps,
                SetType = "Normal",
                Intensity = "RIR 2"
            };
        }

        static string FormatSet(ExerciseSet set)
        {
            if (set == null)
                return "No previous set";

            return set.Weight + " kg x " +
                set.Reps + " reps, " +
                set.Intensity;
        }
    }
}