using AlibiQuest.Models;
using AlibiQuest.Services;

namespace AlibiQuest.Views;

public partial class QuestDetailPage : ContentPage
{
    private Quest _quest;
    private string _selectedTime = string.Empty;

    public QuestDetailPage(Quest quest)
    {
        InitializeComponent();
        _quest = quest;

        lblTitle.Text = quest.Title;
        lblDescription.Text = quest.Description;
        lblGenre.Text = quest.Genre;
        lblPlayers.Text = $"{quest.Players} чел.";
        lblDifficulty.Text = quest.Difficulty;

        lblFear.Text = string.Concat(Enumerable.Repeat("💀", quest.FearLevel));

        lblPrice.Text = $"{quest.Price} ₽";

        datePicker.MinimumDate = DateTime.Today;
        datePicker.MaximumDate = DateTime.Today.AddDays(14);
        LoadAvailableSlots();
    }

    private async void LoadAvailableSlots()
    {
        var slots = await DatabaseService.Instance.GetAvailableTimeSlotsAsync(_quest.Id, datePicker.Date.ToShortDateString());
        timeColl.ItemsSource = slots;
        _selectedTime = string.Empty;
        btnBook.IsEnabled = false;
    }

    private void OnDateChanged(object s, DateChangedEventArgs e) => LoadAvailableSlots();

    private void OnTimeSelected(object s, SelectionChangedEventArgs e)
    {
        _selectedTime = e.CurrentSelection.FirstOrDefault() as string ?? "";
        btnBook.IsEnabled = !string.IsNullOrEmpty(_selectedTime);
    }

    private async void OnBookClicked(object s, EventArgs e)
    {
        if (await DatabaseService.Instance.CreateBookingAsync(_quest.Id, _quest.Title, datePicker.Date.ToShortDateString(), _selectedTime))
        {
            await DisplayAlert("Успех", "Вы забронировали квест!", "OK");
            await Navigation.PopToRootAsync();
        }
    }

    private async void OnBackClicked(object s, EventArgs e) => await Navigation.PopAsync();
}