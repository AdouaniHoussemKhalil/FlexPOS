using Microsoft.Extensions.Logging;

using FlexPOS.Data.Repos.Interfaces;
using FlexPOS.Data.Repos.SQLite;
using FlexPOS.Data.Database;
using FlexPOS.Services;
using FlexPOS.Features.Activation.ViewModels;
using FlexPOS.Features.Activation.Views;


namespace FlexPOS
{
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

#if DEBUG
            builder.Logging.AddDebug();
#endif
            // Chemin de la base (MAUI cross-platform)
            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "flexpos.db3");

            // Enregistrer AppDatabase en singleton (construction crée les tables)
            builder.Services.AddSingleton(sp => new AppDatabase(dbPath));

            // Repos et services (Repo<T> dépend de AppDatabase)
            builder.Services.AddTransient(typeof(IRepo<>), typeof(Repo<>));
            builder.Services.AddServices();
            builder.Services.AddTransient<FlexPOS.Features.Activation.ViewModels.ActivationViewModel>();
            builder.Services.AddTransient<ActivationPage>();
            builder.Services.AddTransient<FlexPOS.Features.Products.ViewModels.ProductsViewModel>();
            builder.Services.AddTransient<FlexPOS.Features.Products.Views.ProductsPage>();

            var app = builder.Build();

            // Forcer la résolution au démarrage pour s'assurer que la DB et les tables sont créées
            app.Services.GetRequiredService<AppDatabase>();

            return app;
        }
    }
}