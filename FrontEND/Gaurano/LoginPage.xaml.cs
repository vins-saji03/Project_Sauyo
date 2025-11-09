namespace FrontEND.Gaurano
{
    public partial class LoginPage : ContentPage
    {
        public LoginPage()
        {
            InitializeComponent();
        }
        private async void OnStartClicked(object sender, EventArgs e)
        {
            // Animate the button color
            if (sender is Button startButton)
            {
                var originalColor = startButton.BackgroundColor;

                // Brighter cartoon-style blue
                var highlightColor = Color.FromArgb("#4AA3FF"); // try #1E90FF or #00BFFF if you want a different tone

                await startButton.ColorTo(originalColor, highlightColor, c => startButton.BackgroundColor = c, 200);
                await Task.Delay(150);
                await startButton.ColorTo(highlightColor, originalColor, c => startButton.BackgroundColor = c, 200);
            }


            // 💬 Greeting logic
            string nickname = NicknameEntry.Text;
            DateTime birthday = birthdayPicker.Date;

            if (string.IsNullOrWhiteSpace(nickname))
            {
                greetingLabel.Text = "Please enter your nickname!";
            }
            else
            {
                greetingLabel.Text = $"Welcome back, {nickname}! 🎉";
            }
        }
    }

    /// <summary>
    /// 🧩 Helper extension for smooth color transitions
    /// </summary>
    public static class AnimationExtensions
    {
        public static Task<bool> ColorTo(this VisualElement element, Color fromColor, Color toColor, Action<Color> callback, uint length = 250, Easing? easing = null)
        {
            easing ??= Easing.Linear;
            var taskCompletion = new TaskCompletionSource<bool>();

            new Animation(v =>
            {
                float red = (float)(fromColor.Red + (toColor.Red - fromColor.Red) * v);
                float green = (float)(fromColor.Green + (toColor.Green - fromColor.Green) * v);
                float blue = (float)(fromColor.Blue + (toColor.Blue - fromColor.Blue) * v);
                var animatedColor = new Color(red, green, blue);
                callback?.Invoke(animatedColor);
            }).Commit(element, "ColorTo", 16, length, easing, (v, c) => taskCompletion.SetResult(c));

            return taskCompletion.Task;
        }
    }

}
