using CommunityToolkit.Maui;
using HumanDecoder;
using HumanDecoder.Services;
using HumanDecoder.ViewModels;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>().ConfigureFonts(fonts =>
        {
            fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
            fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
        }).UseMauiCommunityToolkit(options =>
        {
            options.SetShouldEnableSnackbarOnWindows(true);
        });

        // Rejestrowanie serwisów
        builder.Services.AddSingleton<PeselDecoder>();

        //Rejestrowanie view modeli
        builder.Services.AddSingleton<DecoderViewModel>();
        builder.Services.AddSingleton<EncoderViewModel>();

        // Rejestrowanie stron
        builder.Services.AddSingleton<DecodingPage>();
        builder.Services.AddSingleton<EncodingPage>();

        return builder.Build();
    }
}