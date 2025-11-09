using Microsoft.Maui.Controls;
using System;
using System.Threading.Tasks;

namespace FrontEND.Banaga;

public partial class Analytics2 : ContentPage
{

    // References to images defined in XAML
    private Image CoinImage;
    private Image OyoImage;

    public Analytics2()
	{
		InitializeComponent();


        // Bind the fields to named XAML elements (names must match your XAML)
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
        if (CoinImage == null || OyoImage == null)
            return;

        // Start positions
        OyoImage.TranslationX = 200;
        CoinImage.TranslationY = 100;
        CoinImage.Scale = 0;

        // Animate in parallel
        await Task.WhenAll(
            OyoImage.TranslateTo(0, 0, 600, Easing.CubicOut),
            CoinImage.TranslateTo(0, 0, 400, Easing.BounceOut),
            CoinImage.ScaleTo(1, 400, Easing.BounceOut)
        );
    }

    // 🎯 Small press animation for any tappable element (Frames used as buttons)
    private async Task AnimateButtonPress(VisualElement element)
    {
        if (element == null)
            return;

        await element.ScaleTo(0.92, 80, Easing.CubicIn);
        await element.ScaleTo(1, 120, Easing.CubicOut);
    }

    // 🔘 Tap Handlers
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

}