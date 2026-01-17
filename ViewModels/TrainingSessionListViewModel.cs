using BeFitMobile.Data;
using BeFitMobile.Models;
using BeFitMobile.Views;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;
using Microsoft.Maui.Controls;

namespace BeFitMobile.ViewModels
{
    public class TrainingSessionListViewModel : BaseViewModel
    {
        private readonly BeFitDatabase _database;

        public ObservableCollection<TrainingSession> TrainingSessions { get; } = new ObservableCollection<TrainingSession>();

        public ICommand LoadCommand { get; }
        public ICommand CreateCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand DeleteCommand { get; }

        public TrainingSessionListViewModel(BeFitDatabase database)
        {
            _database = database;
            LoadCommand = new Command(async () => await LoadAsync());
            CreateCommand = new Command(async () => await GoToDetailsAsync(0));
            EditCommand = new Command<int>(async (id) => await GoToDetailsAsync(id));
            DeleteCommand = new Command<TrainingSession>(async (s) => await DeleteAsync(s));
        }

        private async Task GoToDetailsAsync(int id)
        {
             await Shell.Current.GoToAsync($"{nameof(TrainingSessionDetailPage)}?SessionId={id}");
        }

        public async Task LoadAsync()
        {
            var sessions = await _database.GetTrainingSessionsAsync();
            TrainingSessions.Clear();
            foreach (var s in sessions)
                TrainingSessions.Add(s);
        }

        private async Task DeleteAsync(TrainingSession session)
        {
            await _database.DeleteTrainingSessionAsync(session);
            await LoadAsync();
        }
    }
}
