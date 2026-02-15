namespace AlibiQuest.Views;

public partial class ProfilePage : ContentPage
{
    public ProfilePage() => InitializeComponent();

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        var user = Services.DatabaseService.CurrentUser;
        lblUser.Text = user?.Username ?? "Гость";

        var list = await Services.DatabaseService.Instance.GetUserBookingsAsync();
        bookingsColl.ItemsSource = list;
        lblStats.Text = $"Всего бронирований: {list.Count}";
    }

    async void OnCancel(object s, EventArgs e)
    {
        if (s is Button btn && btn.CommandParameter is int id)
        {
            await Services.DatabaseService.Instance.CancelBookingAsync(id);
            OnAppearing();
        }
    }

    void OnLogout(object s, EventArgs e)
    {
        Services.DatabaseService.CurrentUser = null;
        Application.Current.MainPage = new NavigationPage(new LoginPage());
    }
}