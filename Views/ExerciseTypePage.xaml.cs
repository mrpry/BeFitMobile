using BeFitMobile.ViewModels;

namespace BeFitMobile.Views;

public partial class ExerciseTypePage : ContentPage
{
	public ExerciseTypePage(ExerciseTypeViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        var vm = BindingContext as ExerciseTypeViewModel;
        if (vm != null)
             vm.LoadCommand.Execute(null); 
             // Note: Normally we'd check if loaded, but for simplicity re-load to ensure fresh data
    }
}
