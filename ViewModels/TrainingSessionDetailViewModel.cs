using BeFitMobile.Data;
using BeFitMobile.Models;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;
using Microsoft.Maui.Controls;
using System.Linq;
using System.Collections.Generic;

namespace BeFitMobile.ViewModels
{
    [QueryProperty(nameof(SessionId), "SessionId")]
    public class TrainingSessionDetailViewModel : BaseViewModel
    {
        private readonly BeFitDatabase _database;

        private int _sessionId;
        public int SessionId
        {
            get => _sessionId;
            set
            {
                _sessionId = value;
                LoadSessionAsync(value);
            }
        }

        private TrainingSession _currentSession;
        public TrainingSession CurrentSession
        {
            get => _currentSession;
            set => SetProperty(ref _currentSession, value);
        }

        public ObservableCollection<TrainingExercise> TrainingExercises { get; } = new ObservableCollection<TrainingExercise>();
        public ObservableCollection<ExerciseType> AvailableExerciseTypes { get; } = new ObservableCollection<ExerciseType>();

        // New Exercise Form Properties
        private ExerciseType _selectedExerciseType;
        public ExerciseType SelectedExerciseType
        {
            get => _selectedExerciseType;
            set => SetProperty(ref _selectedExerciseType, value);
        }

        private double _load;
        public double Load
        {
            get => _load;
            set => SetProperty(ref _load, value);
        }
        
        private int _sets;
        public int Sets
        {
            get => _sets;
            set => SetProperty(ref _sets, value);
        }

        private int _repetitions;
        public int Repetitions
        {
            get => _repetitions;
            set => SetProperty(ref _repetitions, value);
        }


        public ICommand SaveSessionCommand { get; }
        public ICommand AddExerciseCommand { get; }

        public TrainingSessionDetailViewModel(BeFitDatabase database)
        {
            _database = database;
            CurrentSession = new TrainingSession { StartDateTime = System.DateTime.Now, EndDateTime = System.DateTime.Now.AddHours(1) };
            SaveSessionCommand = new Command(async () => await SaveSessionAsync());
            AddExerciseCommand = new Command(async () => await AddExerciseAsync());
            DeleteExerciseCommand = new Command<TrainingExercise>(async (e) => await DeleteExerciseAsync(e));
            EditExerciseCommand = new Command<TrainingExercise>(EditExercise);
            CancelExerciseEditCommand = new Command(ResetExerciseForm);
            
            // Initialize defaults
            Sets = 3;
            Repetitions = 10;
        }

        private async Task LoadSessionAsync(int id)
        {
            if (id > 0)
            {
                CurrentSession = await _database.GetTrainingSessionAsync(id);
                await LoadExercisesAsync();
            }
             await LoadExerciseTypesAsync();
        }

        private async Task LoadExercisesAsync()
        {
             if (CurrentSession == null || CurrentSession.Id == 0) return;

             var exercises = await _database.GetTrainingExercisesAsync(CurrentSession.Id);
             var types = await _database.GetExerciseTypesAsync();
             
             TrainingExercises.Clear();
             foreach(var ex in exercises)
             {
                 ex.ExerciseTypeName = types.FirstOrDefault(t => t.Id == ex.ExerciseTypeId)?.Name ?? "Unknown";
                 TrainingExercises.Add(ex);
             }
        }

        private async Task LoadExerciseTypesAsync()
        {
            var types = await _database.GetExerciseTypesAsync();
            AvailableExerciseTypes.Clear();
            foreach (var t in types)
                AvailableExerciseTypes.Add(t);
        }

        private async Task SaveSessionAsync()
        {
            await _database.SaveTrainingSessionAsync(CurrentSession);
            await Shell.Current.GoToAsync("..");
        }

        private async Task AddExerciseAsync()
        {
            if (SelectedExerciseType == null) return;

            // Ensure Session Exists
            if (CurrentSession.Id == 0)
            {
                await _database.SaveTrainingSessionAsync(CurrentSession);
            }

            var exercise = new TrainingExercise
            {
                Id = _editingExerciseId, // If 0, it inserts; if > 0, it updates
                TrainingSessionId = CurrentSession.Id,
                ExerciseTypeId = SelectedExerciseType.Id,
                Load = Load,
                Sets = Sets,
                Repetitions = Repetitions
            };

            await _database.SaveTrainingExerciseAsync(exercise);
            ResetExerciseForm();
            await LoadExercisesAsync();
        }

        private async Task DeleteExerciseAsync(TrainingExercise exercise)
        {
            if (exercise == null) return;
            bool confirm = await Shell.Current.DisplayAlert("Confirm", "Delete this exercise?", "Yes", "No");
            if (!confirm) return;

            await _database.DeleteTrainingExerciseAsync(exercise);
            if (_editingExerciseId == exercise.Id) ResetExerciseForm();
            await LoadExercisesAsync();
        }

        private void EditExercise(TrainingExercise exercise)
        {
            if (exercise == null) return;
            _editingExerciseId = exercise.Id;
            SelectedExerciseType = AvailableExerciseTypes.FirstOrDefault(t => t.Id == exercise.ExerciseTypeId);
            Load = exercise.Load;
            Sets = exercise.Sets;
            Repetitions = exercise.Repetitions;
            AddButtonText = "Update Exercise";
            IsEditingExercise = true;
        }

        private void ResetExerciseForm()
        {
            _editingExerciseId = 0;
            SelectedExerciseType = null;
            Load = 0;
            Sets = 3;
            Repetitions = 10;
            AddButtonText = "Add Exercise";
            IsEditingExercise = false;
        }

        // New properties for UI state
        private int _editingExerciseId = 0;
        
        private string _addButtonText = "Add Exercise";
        public string AddButtonText
        {
            get => _addButtonText;
            set => SetProperty(ref _addButtonText, value);
        }

        private bool _isEditingExercise;
        public bool IsEditingExercise
        {
            get => _isEditingExercise;
            set => SetProperty(ref _isEditingExercise, value);
        }

        public ICommand DeleteExerciseCommand { get; }
        public ICommand EditExerciseCommand { get; }
        public ICommand CancelExerciseEditCommand { get; }
