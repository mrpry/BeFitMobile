using Microsoft.Extensions.Logging;
using BeFitMobile.Data;
using BeFitMobile.Models;
using BeFitMobile.ViewModels;
using System.IO;

namespace BeFitMobile;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        string dbPath = Path.Combine(FileSystem.AppDataDirectory, "befit.db3");
        builder.Services.AddSingleton(s => ActivatorUtilities.CreateInstance<BeFitDatabase>(s, dbPath));

        // ViewModels
        builder.Services.AddTransient<ExerciseTypeViewModel>();
        builder.Services.AddTransient<TrainingSessionListViewModel>();
        builder.Services.AddTransient<TrainingSessionDetailViewModel>();
        builder.Services.AddTransient<StatisticsViewModel>();

        // Pages
        builder.Services.AddTransient<Views.ExerciseTypePage>();
        builder.Services.AddTransient<Views.TrainingSessionListPage>();
        builder.Services.AddTransient<Views.TrainingSessionDetailPage>();
        builder.Services.AddTransient<Views.StatisticsPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
