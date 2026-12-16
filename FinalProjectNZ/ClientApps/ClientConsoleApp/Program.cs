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
            ExerciseDB exerciseDB = new ExerciseDB();
            WorkoutDB workoutDB = new WorkoutDB();
            WorkoutExerciseDB workoutExerciseDB = new WorkoutExerciseDB();
            WorkoutSessionDB workoutSessionDB = new WorkoutSessionDB();
            ExerciseSetDB exerciseSetDB = new ExerciseSetDB();
            WeeklyScheduleDB weeklyScheduleDB = new WeeklyScheduleDB();
            TrainerCommentDB trainerCommentDB = new TrainerCommentDB();

            Console.WriteLine("Users: " + userDB.SelectAll().Count);
            Console.WriteLine("Exercises: " + exerciseDB.SelectAll().Count);
            Console.WriteLine("Workouts: " + workoutDB.SelectAll().Count);
            Console.WriteLine("WorkoutExercises: " + workoutExerciseDB.SelectAll().Count);
            Console.WriteLine("WorkoutSessions: " + workoutSessionDB.SelectAll().Count);
            Console.WriteLine("ExerciseSets: " + exerciseSetDB.SelectAll().Count);
            Console.WriteLine("WeeklySchedules: " + weeklyScheduleDB.SelectAll().Count);
            Console.WriteLine("TrainerComments: " + trainerCommentDB.SelectAll().Count);

            Console.WriteLine();

            Workout workout = workoutDB.SelectById(1);

            Console.WriteLine(workout.WorkoutName);
            Console.WriteLine(workout.CreatedByTrainer.FullName);
            Console.WriteLine(workout.AssignedTrainee.FullName);

            Console.ReadLine();
        }
    }
}
