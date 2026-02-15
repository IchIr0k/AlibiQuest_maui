namespace AlibiQuest;
public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        AdminTab.IsVisible = Services.DatabaseService.CurrentUser?.IsAdmin ?? false;
    }
}