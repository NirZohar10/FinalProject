using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using Model;

namespace ViewModel
{
    public class WorkoutDB : BaseDB
    {
        protected override BaseEntity NewEntity()
        {
            return new Workout();
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Workout workout = entity as Workout;

            workout.Id = (int)reader["Id"];

            workout.WorkoutName =
                reader["WorkoutName"].ToString();

            if (reader["Goal"] == DBNull.Value)
                workout.Goal = null;
            else
                workout.Goal = reader["Goal"].ToString();

            workout.CreatedByUser = new UserDB()
                .SelectById((int)reader["CreatedByUserId"]);

            workout.AssignedTrainee = new UserDB()
                .SelectById((int)reader["AssignedTraineeId"]);

            return workout;
        }


        // SELECT


        public WorkoutsList SelectAll()
        {
            command.CommandText =
                "SELECT * FROM WorkoutsTbl";

            return new WorkoutsList(base.Select());
        }


        public Workout SelectById(int id)
        {
            command.CommandText =
                "SELECT * FROM WorkoutsTbl WHERE Id = @Id";

            command.Parameters.AddWithValue("@Id", id);

            return new WorkoutsList(base.Select())
                .FirstOrDefault();
        }


        public WorkoutsList SelectByName(string name)
        {
            command.CommandText =
                "SELECT * FROM WorkoutsTbl " +
                "WHERE WorkoutName = @Name";

            command.Parameters.AddWithValue("@Name", name);

            return new WorkoutsList(base.Select());
        }


        public WorkoutsList SelectByCreator(int userId)
        {
            command.CommandText =
                "SELECT * FROM WorkoutsTbl " +
                "WHERE CreatedByUserId = @UserId";

            command.Parameters.AddWithValue("@UserId", userId);

            return new WorkoutsList(base.Select());
        }


        public WorkoutsList SelectByTrainee(int traineeId)
        {
            command.CommandText =
                "SELECT * FROM WorkoutsTbl " +
                "WHERE AssignedTraineeId = @TraineeId";

            command.Parameters.AddWithValue(
                "@TraineeId", traineeId);

            return new WorkoutsList(base.Select());
        }


        // Copy shared workout


        public Workout CopySharedWorkout(int sessionId, int userId)
        {
            if (inserted.Count != 0 ||
                updated.Count != 0 ||
                deleted.Count != 0)
            {
                throw new InvalidOperationException(
                    "Save or clear pending changes first.");
            }

            WorkoutSession session =
                new WorkoutSessionDB().SelectById(sessionId);

            User user = new UserDB().SelectById(userId);

            if (session == null || user == null)
            {
                throw new ArgumentException(
                    "Workout session or user not found.");
            }

            if (!session.IsCompleted)
            {
                throw new InvalidOperationException(
                    "Workout session is not completed.");
            }


            // Check visibility

            bool canCopy = false;

            if (session.Trainee.Id == userId)
                canCopy = true;

            else if (session.Visibility == "Public")
                canCopy = true;

            else if (session.Visibility == "Friends")
            {
                Friendship friendship =
                    new FriendshipDB().SelectBetween(
                        session.Trainee.Id, userId);

                if (friendship != null &&
                    friendship.Status == "Accepted")
                {
                    canCopy = true;
                }
            }

            if (!canCopy)
            {
                throw new InvalidOperationException(
                    "User cannot copy this workout.");
            }


            // Create the new workout

            Workout originalWorkout = session.Workout;

            Workout newWorkout = new Workout();

            newWorkout.WorkoutName =
                originalWorkout.WorkoutName;

            newWorkout.Goal = originalWorkout.Goal;

            newWorkout.CreatedByUser = user;

            newWorkout.AssignedTrainee = user;


            // Get exercises from original workout

            WorkoutExercisesList originalExercises =
                new WorkoutExerciseDB().SelectByWorkout(
                    originalWorkout.Id);

            try
            {
                Insert(newWorkout);

                foreach (WorkoutExercise original in originalExercises)
                {
                    WorkoutExercise newExercise =
                        new WorkoutExercise();

                    newExercise.Workout = newWorkout;

                    newExercise.Exercise = original.Exercise;

                    newExercise.OrderIndex = original.OrderIndex;

                    newExercise.TargetSetsCount =
                        original.TargetSetsCount;

                    inserted.Add(new ChangeEntity(
                        CreateCopyExerciseSQL, newExercise));
                }

                SaveChanges();

                return newWorkout;
            }
            catch
            {
                ClearChanges();
                throw;
            }
        }


        // Insert copied workout exercise


        private void CreateCopyExerciseSQL(
            BaseEntity entity, SqlCommand cmd)
        {
            WorkoutExercise workoutExercise =
                entity as WorkoutExercise;

            cmd.CommandText =
                "INSERT INTO WorkoutExercisesTbl " +
                "(WorkoutId, ExerciseId, OrderIndex, TargetSetsCount) " +
                "VALUES (@WorkoutId, @ExerciseId, " +
                "@OrderIndex, @TargetSetsCount)";

            cmd.Parameters.AddWithValue(
                "@WorkoutId", workoutExercise.Workout.Id);

            cmd.Parameters.AddWithValue(
                "@ExerciseId", workoutExercise.Exercise.Id);

            cmd.Parameters.AddWithValue(
                "@OrderIndex", workoutExercise.OrderIndex);

            cmd.Parameters.AddWithValue(
                "@TargetSetsCount", workoutExercise.TargetSetsCount);
        }


        // INSERT


        protected override void CreateInsertSQL(
            BaseEntity entity, SqlCommand cmd)
        {
            Workout workout = entity as Workout;

            cmd.CommandText =
                "INSERT INTO WorkoutsTbl " +
                "(WorkoutName, Goal, CreatedByUserId, AssignedTraineeId) " +
                "VALUES (@WorkoutName, @Goal, " +
                "@CreatedByUserId, @AssignedTraineeId)";

            cmd.Parameters.AddWithValue(
                "@WorkoutName", workout.WorkoutName);

            if (workout.Goal == null)
                cmd.Parameters.AddWithValue(
                    "@Goal", DBNull.Value);
            else
                cmd.Parameters.AddWithValue(
                    "@Goal", workout.Goal);

            cmd.Parameters.AddWithValue(
                "@CreatedByUserId", workout.CreatedByUser.Id);

            cmd.Parameters.AddWithValue(
                "@AssignedTraineeId", workout.AssignedTrainee.Id);
        }


        // UPDATE


        protected override void CreateUpdateSQL(
            BaseEntity entity, SqlCommand cmd)
        {
            Workout workout = entity as Workout;

            cmd.CommandText =
                "UPDATE WorkoutsTbl SET " +
                "WorkoutName = @WorkoutName, " +
                "Goal = @Goal, " +
                "CreatedByUserId = @CreatedByUserId, " +
                "AssignedTraineeId = @AssignedTraineeId " +
                "WHERE Id = @Id";

            cmd.Parameters.AddWithValue(
                "@WorkoutName", workout.WorkoutName);

            if (workout.Goal == null)
                cmd.Parameters.AddWithValue(
                    "@Goal", DBNull.Value);
            else
                cmd.Parameters.AddWithValue(
                    "@Goal", workout.Goal);

            cmd.Parameters.AddWithValue(
                "@CreatedByUserId", workout.CreatedByUser.Id);

            cmd.Parameters.AddWithValue(
                "@AssignedTraineeId", workout.AssignedTrainee.Id);

            cmd.Parameters.AddWithValue(
                "@Id", workout.Id);
        }


        // DELETE


        protected override void CreateDeleteSQL(
            BaseEntity entity, SqlCommand cmd)
        {
            cmd.CommandText =
                "DELETE FROM WorkoutsTbl WHERE Id = @Id";

            cmd.Parameters.AddWithValue("@Id", entity.Id);
        }
    }
}