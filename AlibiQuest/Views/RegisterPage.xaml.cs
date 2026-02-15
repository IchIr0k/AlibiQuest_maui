namespace AlibiQuest.Views;

public partial class RegisterPage : ContentPage
{
    private readonly Services.DatabaseService _db = new();

    public RegisterPage() => InitializeComponent();

    private async void OnRegisterClicked(object sender, EventArgs e)
    {
        string user = entUser.Text?.Trim() ?? "";
        string pass = entPass.Text?.Trim() ?? "";

        if (user.Length < 3 || pass.Length < 4)
        {
            await DisplayAlert("Ошибка", "Логин (мин. 3) или пароль (мин. 4) слишком короткие", "OK");
            return;
        }

        if (await _db.RegisterAsync(user, pass))
        {
            await DisplayAlert("Успех", "Аккаунт создан! Теперь войдите.", "OK");
            await Navigation.PopAsync();
        }
        else
        {
            await DisplayAlert("Ошибка", "Такой логин уже занят", "OK");
        }
    }

    private async void OnBackClicked(object sender, EventArgs e) => await Navigation.PopAsync();
}