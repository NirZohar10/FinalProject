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
            ExerciseDB db = new ExerciseDB();

            Exercise e1 = new Exercise();
            e1.ExerciseName = "Rollback Test";
            e1.MuscleGroup = "Chest";

            Exercise e2 = new Exercise();
            e2.ExerciseName = null;
            e2.MuscleGroup = "Back";

            db.Insert(e1);
            db.Insert(e2);

            try
            {
                db.SaveChanges();
            }
            catch (Exception)
            {
                Console.WriteLine("Rollback successful");
                db.ClearChanges();
            }

            Console.WriteLine("Exercise ID: " + e1.Id);
            Console.WriteLine("Total Exercises: " + db.SelectAll().Count);

            Console.ReadLine();
        }
    }
}
