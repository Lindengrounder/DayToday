namespace MauiAppTest26._4._1
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void OnCounterClicked(object? sender, EventArgs e)
        {
            int dayOfYear = DateTime.Now.DayOfYear;   // получаем номер дня в году (1..366)
            CounterBtn.Text = $"Today is day {dayOfYear} of the year";
            SemanticScreenReader.Announce(CounterBtn.Text);
            /*
            count +=5;

            if (count == 1)
                CounterBtn.Text = $"Clicked {count} time";
            else
                CounterBtn.Text = $"Clicked {count} times";

            SemanticScreenReader.Announce(CounterBtn.Text);
            */
        }
    }
}
