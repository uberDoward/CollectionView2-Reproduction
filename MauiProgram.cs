using Microsoft.Extensions.Logging;

namespace CV2FocusCrash;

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
			})
			.ConfigureMauiHandlers(handlers =>
			{
#if WINDOWS
				// Workaround check: with CV2_USE_LEGACY_HANDLER=1 the app uses the previous
				// (.NET 10) Windows CollectionView handler, and the crash does not happen.
				if (Environment.GetEnvironmentVariable("CV2_USE_LEGACY_HANDLER") == "1")
				{
					handlers.AddHandler<CollectionView, Microsoft.Maui.Controls.Handlers.Items.CollectionViewHandler>();
				}
#endif
			});

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
