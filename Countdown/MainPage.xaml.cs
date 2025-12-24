namespace Countdown;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        UpdateCountdown();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        UpdateCountdown();
    }

    private void UpdateCountdown()
    {
        var now = DateTime.Now;
        var christmas = new DateTime(now.Year, 12, 25, 7, 0, 0);
        // If after 7am Christmas, use next year
        if (now > christmas)
            christmas = christmas.AddYears(1);
        var diff = christmas - now;
        double days = diff.TotalDays;
        string display = FormatDaysWithFraction(days);
        CountdownLabel.Text = display;
    }

    private string FormatDaysWithFraction(double days)
    {
        int whole = (int)Math.Floor(days);
        double fraction = days - whole;
        string fracChar = "";
        if (fraction >= 0.875) { whole += 1; }
        else if (fraction >= 0.625) { fracChar = "¾"; }
        else if (fraction >= 0.375) { fracChar = "½"; }
        else if (fraction >= 0.125) { fracChar = "¼"; }
        // else leave fracChar empty
        return $"{(whole == 0 ? "" : whole.ToString())}{fracChar} days";
    }
}
