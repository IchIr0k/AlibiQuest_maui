namespace AlibiQuest.Views;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        pkGenreFilter.SelectedIndex = 0; // По умолчанию выбрано "Все жанры"
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadQuests();
    }

    private async Task LoadQuests()
    {
        string searchText = searchBar.Text ?? "";
        string selectedGenre = pkGenreFilter.SelectedItem?.ToString() ?? "Все жанры";

        var quests = await Services.DatabaseService.Instance.GetQuestsAsync(searchText, selectedGenre);
        questsColl.ItemsSource = quests;
    }

    private async void OnFilterChanged(object sender, EventArgs e)
    {
        await LoadQuests();
    }

    private async void OnQuestSelected(object sender, TappedEventArgs e)
    {
        if (e.Parameter is Models.Quest selectedQuest)
        {
            await Navigation.PushAsync(new QuestDetailPage(selectedQuest));
        }
    }
}