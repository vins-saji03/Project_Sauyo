namespace FrontEND.Gaurano;


    public partial class MainMenuPage : ContentPage
{
    // Private field to track the click count
    int count = 0;

    public MainMenuPage()
    {
        InitializeComponent();
    }

    private void OnCounterClicked(object sender, EventArgs e)
    {
        // 🛑 FIX: Safely cast the generic 'sender' object to a Button
        Button counterButton = sender as Button;

        // Check if the cast was successful (a good practice)
        if (counterButton == null)
            return;

        count++;

        string newText;

        if (count == 1)
        {
            newText = $"Clicked {count} time";
        }
        else
        {
            newText = $"Clicked {count} times";
        }

        // Apply the new text using the locally defined 'counterButton' variable
        counterButton.Text = newText;

        // Announce the new text
        SemanticScreenReader.Announce(counterButton.Text);

        // The two lines below have been successfully removed:
        // CounterBtn.Text = newText;
        // SemanticScreenReader.Announce(CounterBtn.Text);
    }
}
