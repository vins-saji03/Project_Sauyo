using Microsoft.Maui.Controls;
using System;
using System.Threading.Tasks;
namespace FrontEND.Banaga;

public partial class Response1 : ContentPage
{
    private Image SisaImage;
    private Image CoinImage;
    private Image OyoImage;
    public Response1()
	{
		InitializeComponent();

        SisaImage = this.FindByName<Image>("SisaImage");
        CoinImage = this.FindByName<Image>("CoinImage");
        OyoImage = this.FindByName<Image>("OyoImage");
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        try
        {
            await AnimateMascotsAsync();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine("Animation error: " + ex.Message);
        }
    }

    // 🎞 Mascot animation (Sisa slides left→center, Oyo right→center, Coin pops up)
    private async Task AnimateMascotsAsync()
    {
        if (SisaImage == null || CoinImage == null || OyoImage == null)
            return;

        // Start positions
        SisaImage.TranslationX = -200;
        OyoImage.TranslationX = 200;
        CoinImage.TranslationY = 100;
        CoinImage.Scale = 0;

        // Animate in parallel
        await Task.WhenAll(
            SisaImage.TranslateTo(0, 0, 600, Easing.CubicOut),
            OyoImage.TranslateTo(0, 0, 600, Easing.CubicOut),
            CoinImage.TranslateTo(0, 0, 400, Easing.BounceOut),
            CoinImage.ScaleTo(1, 400, Easing.BounceOut)
        );
    }

    // 🎯 Small press animation for elements that act as buttons (use VisualElement instead of obsolete Frame)
    private async Task AnimateButtonPress(VisualElement element)
    {
        if (element == null)
            return;

        await element.ScaleTo(0.92, 80, Easing.CubicIn);
        await element.ScaleTo(1, 120, Easing.CubicOut);
    }

    // 🔘 Tap Handlers (same names as your XAML Tapped events)
    private async void OnNextLevelClicked(object sender, EventArgs e)
    {
        if (sender is VisualElement element)
            await AnimateButtonPress(element);

        await DisplayAlert("Next Level", "Proceeding to the next level...", "OK");
    }

    private async void OnRestartLevelClicked(object sender, EventArgs e)
    {
        if (sender is VisualElement element)
            await AnimateButtonPress(element);

        await DisplayAlert("Restart", "Restarting this level...", "OK");
    }

    private async void OnReturnMapClicked(object sender, EventArgs e)
    {
        if (sender is VisualElement element)
            await AnimateButtonPress(element);

        await DisplayAlert("Map", "Returning to map...", "OK");
    }

    private async void OnReturnHomeClicked(object sender, EventArgs e)
    {
        if (sender is VisualElement element)
            await AnimateButtonPress(element);

        await DisplayAlert("Home", "Returning to home screen...", "OK");
    }

    private void OnContinueClicked(object sender, EventArgs e)
    {
        // No animation for continue button
        DisplayAlert("Continue", "Continuing to the next section...", "OK");
    }

    private void OnCloseClicked(object sender, EventArgs e)
    {
        // No animation for close button
        DisplayAlert("Close", "Closing the response screen...", "OK");
    }
}
