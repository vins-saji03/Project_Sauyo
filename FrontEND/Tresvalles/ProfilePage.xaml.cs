namespace FrontEND.Tresvalles;

public partial class ProfilePage : ContentPage
{
    public ProfilePage()
    {
        InitializeComponent();
    }
    private void BackTapped(Object sender, TappedEventArgs e)
    {
        Application.Current.MainPage = new SettingsPage();
    }
    bool isToggled = false;

    private void MaleClicked(object sender, EventArgs e)
    {
        isToggled = !isToggled;

        if (isToggled)
        {
            MaleFrame.BackgroundColor = Color.FromArgb("#00000000");
            MaleImage.IsVisible = false;
        }
        else
        {
            MaleFrame.BackgroundColor = Color.FromArgb("#40FFFFFF");
            MaleImage.IsVisible = true;
        }
    }
    private void FemaleClicked(object sender, EventArgs e)
    {
        isToggled = !isToggled;

        if (isToggled)
        {
            FemaleFrame.BackgroundColor = Color.FromArgb("#00000000");
            FemaleImage.IsVisible = false;
        }
        else
        {
            FemaleFrame.BackgroundColor = Color.FromArgb("#40FFFFFF");
            FemaleImage.IsVisible = true;
        }
    }
    private void ConfirmClicked(object sender, EventArgs e)
    {
    }
    private void CancelClicked(object sender, EventArgs e)
    {
    }
}