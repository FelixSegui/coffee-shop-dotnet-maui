using System.Reflection;
//using Informatics.MauiTippingSystem.Contexts;
//using Informatics.MauiTippingSystem.Pages;
//using Informatics.MauiTippingSystem.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Informatics.MauiTippingSystem;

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

		// Add appsettings.json to configuration
		var assembly = Assembly.GetExecutingAssembly();
		string appsettingsFileName = "Informatics.MauiDbClient.appsettings.json";
		using (var stream = assembly.GetManifestResourceStream(appsettingsFileName))
		{
			if (stream != null)
			{
				builder.Configuration.AddJsonStream(stream);
			}
		}

		// Add DbContext to services
		builder.Services.AddDbContext<TippingSystemContext>(options =>
		options.UseSqlServer(
		builder.Configuration.GetConnectionString("Server=YOUR_SQL_SERVER;Database=TippingSystem;Integrated Security=True;")

		)

		);

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
