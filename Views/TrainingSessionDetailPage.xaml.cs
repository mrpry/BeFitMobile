using BeFitMobile.ViewModels;

namespace BeFitMobile.Views;

public partial class TrainingSessionDetailPage : ContentPage
{
	public TrainingSessionDetailPage(TrainingSessionDetailViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}
}
