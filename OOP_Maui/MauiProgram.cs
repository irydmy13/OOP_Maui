using Microsoft.Extensions.Logging;

namespace OOP_Maui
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
                    fonts.AddFont("Luckymoon.ttf", "Luckymoon");
                    fonts.AddFont("verdana.ttf", "verdana");
                    fonts.AddFont("nautilus.ttf", "nautilus");
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
