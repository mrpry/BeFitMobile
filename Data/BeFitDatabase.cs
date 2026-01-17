using SQLite;
using BeFitMobile.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace BeFitMobile.Data
{
    public class BeFitDatabase
    {
        private SQLiteAsyncConnection _database;

        public BeFitDatabase(string dbPath)
        {
            _database = new SQLiteAsyncConnection(dbPath);
            _database.CreateTableAsync<ExerciseType>().Wait();
            _database.CreateTableAsync<TrainingSession>().Wait();
            _database.CreateTableAsync<TrainingExercise>().Wait();
            
            // Seed Data
            _ = SeedDataAsync();
        }

        private async Task SeedDataAsync()
        {
            var count = await _database.Table<ExerciseType>().CountAsync();
            if (count == 0)
            {
                var defaults = new List<ExerciseType>
                {
                    new ExerciseType { Name = "Squat" },
                    new ExerciseType { Name = "Deadlift" },
                    new ExerciseType { Name = "Bench Press" },
                    new ExerciseType { Name = "Pull Up" },
                    new ExerciseType { Name = "Push Up" },
                    new ExerciseType { Name = "Shoulder Press" },
                    new ExerciseType { Name = "Lunges" },
                    new ExerciseType { Name = "Plank" }
                };
                await _database.InsertAllAsync(defaults);
            }
        }

        // ExerciseType CRUD
        public Task<List<ExerciseType>> GetExerciseTypesAsync()
        {
            return _database.Table<ExerciseType>().ToListAsync();
        }

        public Task<int> SaveExerciseTypeAsync(ExerciseType exerciseType)
        {
            if (exerciseType.Id != 0)
            {
                return _database.UpdateAsync(exerciseType);
            }
            else
            {
                return _database.InsertAsync(exerciseType);
            }
        }

        public Task<int> DeleteExerciseTypeAsync(ExerciseType exerciseType)
        {
            return _database.DeleteAsync(exerciseType);
        }

        // TrainingSession CRUD
        public Task<List<TrainingSession>> GetTrainingSessionsAsync()
        {
            return _database.Table<TrainingSession>().OrderByDescending(s => s.StartDateTime).ToListAsync();
        }

        public Task<TrainingSession> GetTrainingSessionAsync(int id)
        {
            return _database.Table<TrainingSession>().Where(i => i.Id == id).FirstOrDefaultAsync();
        }

        public Task<int> SaveTrainingSessionAsync(TrainingSession session)
        {
            if (session.Id != 0)
            {
                return _database.UpdateAsync(session);
            }
            else
            {
                return _database.InsertAsync(session);
            }
        }

        public Task<int> DeleteTrainingSessionAsync(TrainingSession session)
        {
            // Cascade delete exercises? For now, manual or simple delete.
            return _database.DeleteAsync(session);
        }

        // TrainingExercise CRUD
        public Task<List<TrainingExercise>> GetTrainingExercisesAsync(int sessionId)
        {
            return _database.Table<TrainingExercise>().Where(t => t.TrainingSessionId == sessionId).ToListAsync();
        }

        public Task<int> SaveTrainingExerciseAsync(TrainingExercise exercise)
        {
            if (exercise.Id != 0)
            {
                return _database.UpdateAsync(exercise);
            }
            else
            {
                return _database.InsertAsync(exercise);
            }
        }

        public Task<int> DeleteTrainingExerciseAsync(TrainingExercise exercise)
        {
            return _database.DeleteAsync(exercise);
        }

        // Statistics Helpers
        public Task<int> GetTotalSessionsCountAsync()
        {
            return _database.Table<TrainingSession>().CountAsync();
        }
        
        public async Task<List<TrainingSession>> GetAllSessionsForStatsAsync() 
        {
             return await _database.Table<TrainingSession>().ToListAsync();
        }

        public Task<int> GetTotalExercisesPerformedAsync()
        {
            return _database.Table<TrainingExercise>().CountAsync();
        }
        
        public async Task<List<TrainingExercise>> GetAllExercisesForStatsAsync()
        {
            return await _database.Table<TrainingExercise>().ToListAsync();
        }
    }
}
