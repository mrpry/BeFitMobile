using BeFitMobile.ViewModels;

namespace BeFitMobile.Views;

public partial class TrainingSessionListPage : ContentPage
{
	public TrainingSessionListPage(TrainingSessionListViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if(BindingContext is TrainingSessionListViewModel vm)
        {
            vm.LoadCommand.Execute(null);
        }
    }
}
