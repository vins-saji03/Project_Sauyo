namespace FrontEND.Gaurano;

public partial class SelectGrd : ContentPage
{

    private int currentIndex = 0;

    private readonly string[] monuments = { "intramuros.png", "rizalmonu.png", "edsa.png" };

    private readonly Dictionary<string, string> gradeMap = new()
        {
            { "intramuros.png", "GRADE 2" },
            { "rizalmonu.png", "GRADE 1" },
            { "edsa.png", "GRADE 3" }
        };
    public SelectGrd()
	{
		InitializeComponent();
        RegisterSwipeGestures();
        UpdateCarousel(animated: false);
    }
    private void RegisterSwipeGestures()
    {
        var swipeLeft = new SwipeGestureRecognizer { Direction = SwipeDirection.Left };
        swipeLeft.Swiped += OnSwipedLeft;

        var swipeRight = new SwipeGestureRecognizer { Direction = SwipeDirection.Right };
        swipeRight.Swiped += OnSwipedRight;

        CarouselContainer.GestureRecognizers.Add(swipeLeft);
        CarouselContainer.GestureRecognizers.Add(swipeRight);
    }

    private void OnSwipedLeft(object? sender, SwipedEventArgs e)
    {
        currentIndex = (currentIndex + 1) % monuments.Length;
        UpdateCarousel(animated: true);
    }

    private void OnSwipedRight(object? sender, SwipedEventArgs e)
    {
        currentIndex = (currentIndex - 1 + monuments.Length) % monuments.Length;
        UpdateCarousel(animated: true);
    }

    private void OnImageClicked(object? sender, EventArgs e)
    {
        if (sender == LeftImage)
            currentIndex = (currentIndex - 1 + monuments.Length) % monuments.Length;
        else if (sender == RightImage)
            currentIndex = (currentIndex + 1) % monuments.Length;

        UpdateCarousel(animated: true);
    }

    private void OnBackButtonClicked(object? sender, EventArgs e)
    {
        if (Navigation.NavigationStack.Count > 1)
            Navigation.PopAsync();
    }

    private void OnSettingsButtonClicked(object? sender, EventArgs e)
    {
        // No pop-up message here — ready for future logic
    }

    private async void UpdateCarousel(bool animated)
    {
        if (animated)
        {
            await Task.WhenAll(
                LeftImage.FadeTo(0, 100),
                CenterImage.FadeTo(0, 100),
                RightImage.FadeTo(0, 100)
            );
        }

        int leftIndex = (currentIndex - 1 + monuments.Length) % monuments.Length;
        int centerIndex = currentIndex;
        int rightIndex = (currentIndex + 1) % monuments.Length;

        LeftImage.Source = monuments[leftIndex];
        CenterImage.Source = monuments[centerIndex];
        RightImage.Source = monuments[rightIndex];

        string gradeText = gradeMap[monuments[centerIndex]];
        GradeLabel.Text = gradeText;
        GradeLabelShadow.Text = gradeText;

        LeftImage.Scale = 0.7;
        CenterImage.Scale = 1.0;
        RightImage.Scale = 0.7;

        if (animated)
        {
            await Task.WhenAll(
                LeftImage.FadeTo(1, 100),
                CenterImage.FadeTo(1, 100),
                RightImage.FadeTo(1, 100)
            );
        }
    }
}
