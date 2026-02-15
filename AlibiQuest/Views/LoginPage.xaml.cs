namespace AlibiQuest.Views;

public partial class LoginPage : ContentPage
{
    public LoginPage()
    {
        InitializeComponent();
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        string user = entUser.Text?.Trim() ?? "";
        string pass = entPass.Text?.Trim() ?? "";

        if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
        {
            await DisplayAlert("Внимание", "Введите логин и пароль", "OK");
            return;
        }

        // Выполняем вход
        if (await Services.DatabaseService.Instance.LoginAsync(user, pass))
        {
            Application.Current.MainPage = new AppShell();
        }
        else
        {
            await DisplayAlert("Ошибка", "Неверный логин или пароль", "OK");
        }
    }

    private async void OnGoToRegister(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new RegisterPage());
    }
}