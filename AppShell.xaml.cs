using BeFitMobile.Views;

namespace BeFitMobile;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();
        Routing.RegisterRoute(nameof(TrainingSessionDetailPage), typeof(TrainingSessionDetailPage));
	}
}
