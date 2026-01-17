using BeFitMobile.Data;
using System.Threading.Tasks;
using System.Windows.Input;
using Microsoft.Maui.Controls;
using System.Linq;
using System;

namespace BeFitMobile.ViewModels
{
    public class StatisticsViewModel : BaseViewModel
    {
        private readonly BeFitDatabase _database;

        private int _totalSessions;
        public int TotalSessions
        {
            get => _totalSessions;
            set => SetProperty(ref _totalSessions, value);
        }

        private string _totalDuration;
        public string TotalDuration
        {
            get => _totalDuration;
            set => SetProperty(ref _totalDuration, value);
        }

        private int _totalExercisesPerformed;
        public int TotalExercisesPerformed
        {
            get => _totalExercisesPerformed;
            set => SetProperty(ref _totalExercisesPerformed, value);
        }

        private string _mostFrequentExercise;
        public string MostFrequentExercise
        {
            get => _mostFrequentExercise;
            set => SetProperty(ref _mostFrequentExercise, value);
        }

        private string _lastSessionDate;
        public string LastSessionDate
        {
             get => _lastSessionDate;
             set => SetProperty(ref _lastSessionDate, value);
        }

        public ICommand LoadCommand { get; }

        public StatisticsViewModel(BeFitDatabase database)
        {
            _database = database;
            LoadCommand = new Command(async () => await LoadAsync());
        }

        public async Task LoadAsync()
        {
            TotalSessions = await _database.GetTotalSessionsCountAsync();
            
            var sessions = await _database.GetAllSessionsForStatsAsync();
            TimeSpan duration = TimeSpan.Zero;
            DateTime? lastDate = null;
            
            foreach(var s in sessions)
            {
               duration += (s.EndDateTime - s.StartDateTime);
               if(lastDate == null || s.EndDateTime > lastDate)
               {
                   lastDate = s.EndDateTime;
               }
            }
            TotalDuration = duration.ToString(@"hh\:mm"); // Blazor uses hh:mm
            LastSessionDate = lastDate.HasValue ? lastDate.Value.ToString("dd MMM yyyy") : "N/A";

            TotalExercisesPerformed = await _database.GetTotalExercisesPerformedAsync();

            var exercises = await _database.GetAllExercisesForStatsAsync();
            var types = await _database.GetExerciseTypesAsync();
            
            if (exercises.Any())
            {
                var mostFrequentId = exercises.GroupBy(e => e.ExerciseTypeId)
                                              .OrderByDescending(g => g.Count())
                                              .Select(g => g.Key)
                                              .FirstOrDefault();
                
                MostFrequentExercise = types.FirstOrDefault(t => t.Id == mostFrequentId)?.Name ?? "N/A";
            }
            else
            {
                MostFrequentExercise = "N/A";
            }
        }
    }
}
