using BeFitMobile.Data;
using BeFitMobile.Models;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;
using Microsoft.Maui.Controls;

namespace BeFitMobile.ViewModels
{
    public class ExerciseTypeViewModel : BaseViewModel
    {
        private readonly BeFitDatabase _database;

        public ObservableCollection<ExerciseType> ExerciseTypes { get; } = new ObservableCollection<ExerciseType>();

        private int _editingId = 0; // To track if we are editing an existing item

        private string _name;
        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }
        
        private string _submitButtonText = "Add";
        public string SubmitButtonText
        {
            get => _submitButtonText;
            set => SetProperty(ref _submitButtonText, value);
        }

        private bool _isEditing;
        public bool IsEditing
        {
            get => _isEditing;
            set => SetProperty(ref _isEditing, value);
        }

        public ICommand SaveCommand { get; }
        public ICommand LoadCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand SelectExerciseTypeCommand { get; }
        public ICommand CancelEditCommand { get; }

        public ExerciseTypeViewModel(BeFitDatabase database)
        {
            _database = database;
            SaveCommand = new Command(async () => await SaveAsync());
            LoadCommand = new Command(async () => await LoadAsync());
            DeleteCommand = new Command<ExerciseType>(async (e) => await DeleteAsync(e));
            SelectExerciseTypeCommand = new Command<ExerciseType>(OnSelectExerciseType);
            CancelEditCommand = new Command(ResetForm);
        }

        private async Task LoadAsync()
        {
            var types = await _database.GetExerciseTypesAsync();
            ExerciseTypes.Clear();
            foreach (var t in types)
                ExerciseTypes.Add(t);
        }

        private async Task SaveAsync()
        {
            if (string.IsNullOrWhiteSpace(Name)) return;

            var exerciseType = new ExerciseType 
            { 
                Id = _editingId, 
                Name = Name 
            };
            
            await _database.SaveExerciseTypeAsync(exerciseType);
            ResetForm();
            await LoadAsync();
        }
        
        private async Task DeleteAsync(ExerciseType exerciseType)
        {
             if (exerciseType == null) return;
             
             bool confirm = await Shell.Current.DisplayAlert("Confirm Delete", $"Are you sure you want to delete '{exerciseType.Name}'?", "Yes", "No");
             if (!confirm) return;

             await _database.DeleteExerciseTypeAsync(exerciseType);
             
             // If we were editing the deleted item, reset the form
             if (_editingId == exerciseType.Id) ResetForm();
             
             await LoadAsync();
        }

        private void OnSelectExerciseType(ExerciseType exerciseType)
        {
            if (exerciseType == null) return;
            _editingId = exerciseType.Id;
            Name = exerciseType.Name;
            SubmitButtonText = "Update";
            IsEditing = true;
        }

        private void ResetForm()
        {
            _editingId = 0;
            Name = string.Empty;
            SubmitButtonText = "Add";
            IsEditing = false;
        }
    }
}
