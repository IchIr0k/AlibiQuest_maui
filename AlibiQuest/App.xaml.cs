namespace AlibiQuest;
public partial class App : Application
{
    public App()
    {
        InitializeComponent();
        Services.DatabaseService.InitializeDatabase(); 
        MainPage = new NavigationPage(new Views.LoginPage());
    }
}