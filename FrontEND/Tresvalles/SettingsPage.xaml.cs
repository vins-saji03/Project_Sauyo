namespace FrontEND.Tresvalles;

public partial class SettingsPage : ContentPage
{
    public SettingsPage()
    {
        InitializeComponent();
    }

    private void MuteTapped(Object sender, TappedEventArgs e)
    {
        //mute
    }
    private void MusicTapped(Object sender, TappedEventArgs e)
    {
        //music
    }
    private void BackTapped(Object sender, TappedEventArgs e)
    {
        //back
    }
    private void ProfileClicked(Object sender, EventArgs e)
    {
        Application.Current.MainPage = new ProfilePage();
    }
    private void ThemesClicked(Object sender, EventArgs e)
    {
        //Themes
    }
    private void AchievementsClicked(Object sender, EventArgs e)
    {
        //Achievements
    }
}