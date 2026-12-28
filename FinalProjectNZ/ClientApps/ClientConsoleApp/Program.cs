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
            UserDB userDB = new UserDB();
            WorkoutDB workoutDB = new WorkoutDB();
            WorkoutExerciseDB workoutExerciseDB = new WorkoutExerciseDB();
            WorkoutSessionDB sessionDB = new WorkoutSessionDB();

            User testUser = new User();

            Workout copiedWorkout = null;
            Workout privateCopy = null;

            WorkoutSession publicSession = new WorkoutSession();
            WorkoutSession privateSession = new WorkoutSession();

            try
            {
                Console.WriteLine("=== USERNAME TEST ===");

                User user1 = userDB.SelectByUserName("user4");
                User user2 = userDB.SelectByUserName("user5");

                Console.WriteLine("Username: " + user1.UserName);
                Console.WriteLine("Full name: " + user1.FullName);

                Console.WriteLine("Search results: " +
                    userDB.SearchByUserName("user").Count);

                // Insert a temporary user

                string suffix = Guid.NewGuid().ToString("N");

                testUser.FullName = "Test User";
                testUser.Email = suffix + "@example.com";
                testUser.UserName = "test_" + suffix;
                testUser.PasswordHash = "TEST_ONLY";
                testUser.Role = "Trainee";
                testUser.Trainer = null;

                userDB.Insert(testUser);

                Console.WriteLine("Inserted rows: " +
                    userDB.SaveChanges());

                Console.WriteLine("New user ID: " + testUser.Id);

                User selectedUser =
                    userDB.SelectByUserName(testUser.UserName);

                Console.WriteLine("User found: " +
                    (selectedUser != null &&
                     selectedUser.Id == testUser.Id));

                // Update username

                string oldUserName = testUser.UserName;

                testUser.UserName = "updated_" + suffix;

                userDB.Update(testUser);

                Console.WriteLine("Updated rows: " +
                    userDB.SaveChanges());

                Console.WriteLine("New username found: " +
                    (userDB.SelectByUserName(testUser.UserName)
                    != null));

                Console.WriteLine("Old username removed: " +
                    (userDB.SelectByUserName(oldUserName)
                    == null));


                Console.WriteLine();
                Console.WriteLine("=== COPY WORKOUT TEST ===");

                Workout originalWorkout = workoutDB.SelectById(1);

                // Create a public workout session

                publicSession.Workout = originalWorkout;
                publicSession.Trainee = user1;
                publicSession.WorkoutDate = DateTime.Now;
                publicSession.IsCompleted = true;
                publicSession.Notes = "Test workout";
                publicSession.Visibility = "Public";

                sessionDB.Insert(publicSession);
                sessionDB.SaveChanges();

                // Copy the public workout

                copiedWorkout = workoutDB.CopySharedWorkout(
                    publicSession.Id, user2.Id);

                Console.WriteLine("Original workout: " +
                    originalWorkout.WorkoutName);

                Console.WriteLine("Copied workout: " +
                    copiedWorkout.WorkoutName);

                Console.WriteLine("Different ID: " +
                    (originalWorkout.Id != copiedWorkout.Id));

                Console.WriteLine("Correct creator: " +
                    (copiedWorkout.CreatedByUser.Id == user2.Id));

                Console.WriteLine("Correct trainee: " +
                    (copiedWorkout.AssignedTrainee.Id == user2.Id));

                WorkoutExercisesList originalExercises =
                    workoutExerciseDB.SelectByWorkout(
                        originalWorkout.Id);

                WorkoutExercisesList copiedExercises =
                    workoutExerciseDB.SelectByWorkout(
                        copiedWorkout.Id);

                Console.WriteLine("Original exercises: " +
                    originalExercises.Count);

                Console.WriteLine("Copied exercises: " +
                    copiedExercises.Count);

                bool sameExercises =
                    originalExercises.Count == copiedExercises.Count;

                if (sameExercises)
                {
                    for (int i = 0; i < originalExercises.Count; i++)
                    {
                        if (originalExercises[i].Exercise.Id !=
                            copiedExercises[i].Exercise.Id ||
                            originalExercises[i].OrderIndex !=
                            copiedExercises[i].OrderIndex ||
                            originalExercises[i].TargetSetsCount !=
                            copiedExercises[i].TargetSetsCount)
                        {
                            sameExercises = false;
                        }
                    }
                }

                Console.WriteLine("Exercises copied correctly: " +
                    sameExercises);


                Console.WriteLine();
                Console.WriteLine("=== PRIVATE WORKOUT TEST ===");

                // Create a private workout session

                privateSession.Workout = originalWorkout;
                privateSession.Trainee = user1;
                privateSession.WorkoutDate = DateTime.Now;
                privateSession.IsCompleted = true;
                privateSession.Notes = "Private test";
                privateSession.Visibility = "Private";

                sessionDB.Insert(privateSession);
                sessionDB.SaveChanges();

                try
                {
                    privateCopy = workoutDB.CopySharedWorkout(
                        privateSession.Id, user2.Id);

                    Console.WriteLine("Private copy blocked: " +
                        (privateCopy == null));
                }
                catch (InvalidOperationException)
                {
                    Console.WriteLine("Private copy blocked: True");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR: " + ex.Message);
            }
            finally
            {
                Console.WriteLine();
                Console.WriteLine("=== CLEANUP ===");

                try
                {
                    DeleteCopiedWorkout(copiedWorkout);
                    DeleteCopiedWorkout(privateCopy);

                    WorkoutSessionDB cleanupSessionDB =
                        new WorkoutSessionDB();

                    if (publicSession.Id > 0)
                        cleanupSessionDB.Delete(publicSession);

                    if (privateSession.Id > 0)
                        cleanupSessionDB.Delete(privateSession);

                    cleanupSessionDB.SaveChanges();

                    if (testUser.Id > 0)
                    {
                        UserDB cleanupUserDB = new UserDB();

                        cleanupUserDB.Delete(testUser);
                        cleanupUserDB.SaveChanges();
                    }

                    Console.WriteLine("Cleanup successful");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Cleanup error: " + ex.Message);
                }
            }

            Console.WriteLine();
            Console.WriteLine("=== FINAL COUNTS ===");

            Console.WriteLine("Users: " +
                new UserDB().SelectAll().Count);

            Console.WriteLine("Workouts: " +
                new WorkoutDB().SelectAll().Count);

            Console.WriteLine("Workout exercises: " +
                new WorkoutExerciseDB().SelectAll().Count);

            Console.WriteLine("Sessions: " +
                new WorkoutSessionDB().SelectAll().Count);

            Console.ReadLine();
        }

        static void DeleteCopiedWorkout(Workout workout)
        {
            if (workout == null || workout.Id == 0)
                return;

            WorkoutExerciseDB exerciseDB = new WorkoutExerciseDB();
            WorkoutDB workoutDB = new WorkoutDB();

            WorkoutExercisesList exercises =
                exerciseDB.SelectByWorkout(workout.Id);

            foreach (WorkoutExercise exercise in exercises)
            {
                exerciseDB.Delete(exercise);
            }

            exerciseDB.SaveChanges();

            workoutDB.Delete(workout);
            workoutDB.SaveChanges();
        }
    }
}