namespace AlibiQuest.Views;

public partial class AdminPage : ContentPage
{
    private Models.Quest _editingQuest = null;

    public AdminPage() => InitializeComponent();

    protected override void OnAppearing() { base.OnAppearing(); LoadQuests(); }

    async void LoadQuests() => questsEditColl.ItemsSource = await Services.DatabaseService.Instance.GetQuestsAsync();

    async void OnSaveQuest(object s, EventArgs e)
    {
        // 1. Проверка на заполнение всех текстовых полей
        if (string.IsNullOrWhiteSpace(entTitle.Text) ||
            string.IsNullOrWhiteSpace(entDesc.Text) ||
            string.IsNullOrWhiteSpace(entPrice.Text) ||
            string.IsNullOrWhiteSpace(entPlayers.Text))
        {
            await DisplayAlert("Ошибка", "Заполните все текстовые поля!", "OK");
            return;
        }

        // 2. Проверка выбора в Picker (Сложность и Страх)
        if (pkDifficulty.SelectedIndex == -1 || pkFear.SelectedIndex == -1)
        {
            await DisplayAlert("Ошибка", "Выберите сложность и уровень страха!", "OK");
            return;
        }

        // 3. Проверка числовых полей (Цена)
        if (!int.TryParse(entPrice.Text, out int price))
        {
            await DisplayAlert("Ошибка", "В поле 'Цена' должны быть только цифры!", "OK");
            return;
        }

        // 4. Проверка числовых полей (Количество игроков)
        if (!int.TryParse(entPlayers.Text, out int players))
        {
            await DisplayAlert("Ошибка", "В поле 'Кол-во игроков' должны быть только цифры!", "OK");
            return;
        }

        // 5. Сбор жанров и проверка, что выбран хотя бы один
        var genres = new List<string>();
        if (cbHorror.IsChecked) genres.Add("Ужасы");
        if (cbMystic.IsChecked) genres.Add("Мистика");
        if (cbDetective.IsChecked) genres.Add("Детектив");
        if (cbAdventure.IsChecked) genres.Add("Приключение");

        if (genres.Count == 0)
        {
            await DisplayAlert("Ошибка", "Выберите хотя бы один жанр!", "OK");
            return;
        }

        // Если все проверки пройдены, создаем/обновляем объект
        var q = _editingQuest ?? new Models.Quest();
        q.Title = entTitle.Text;
        q.Description = entDesc.Text;
        q.Price = price;
        q.Players = players;
        q.Difficulty = pkDifficulty.SelectedItem?.ToString() ?? "Средне";
        q.FearLevel = pkFear.SelectedIndex + 1;
        q.Genre = string.Join(", ", genres);
        q.ImagePath = "dotnet_bot.png";

        if (_editingQuest == null)
            await Services.DatabaseService.Instance.AddQuestAsync(q);
        else
            await Services.DatabaseService.Instance.UpdateQuestAsync(q);

        await DisplayAlert("Успех", "Данные сохранены", "OK");
        OnCancelEdit(null, null);
        LoadQuests();
    }

    void OnEditQuest(object s, EventArgs e)
    {
        _editingQuest = (s as Button).CommandParameter as Models.Quest;

        entTitle.Text = _editingQuest.Title;
        entDesc.Text = _editingQuest.Description;
        entPrice.Text = _editingQuest.Price.ToString();
        entPlayers.Text = _editingQuest.Players.ToString();
        pkDifficulty.SelectedItem = _editingQuest.Difficulty;
        pkFear.SelectedIndex = _editingQuest.FearLevel - 1;

        //чекбоксы
        cbHorror.IsChecked = _editingQuest.Genre.Contains("Ужасы");
        cbMystic.IsChecked = _editingQuest.Genre.Contains("Мистика");
        cbDetective.IsChecked = _editingQuest.Genre.Contains("Детектив");
        cbAdventure.IsChecked = _editingQuest.Genre.Contains("Приключение");

        lblFormTitle.Text = "РЕДАКТИРОВАНИЕ КВЕСТА";
        btnSubmit.Text = "ОБНОВИТЬ ДАННЫЕ";
        btnCancel.IsVisible = true;
    }

    void OnCancelEdit(object s, EventArgs e)
    {
        _editingQuest = null;
        entTitle.Text = entDesc.Text = entPrice.Text = entPlayers.Text = "";
        pkDifficulty.SelectedIndex = pkFear.SelectedIndex = -1;
        cbHorror.IsChecked = cbMystic.IsChecked = cbDetective.IsChecked = cbAdventure.IsChecked = false;

        lblFormTitle.Text = "ДОБАВИТЬ КВЕСТ";
        btnSubmit.Text = "СОХРАНИТЬ КВЕСТ";
        btnCancel.IsVisible = false;
    }

    async void OnDeleteQuest(object s, EventArgs e)
    {
        if (await DisplayAlert("Удаление", "Удалить этот квест?", "Да", "Нет"))
        {
            await Services.DatabaseService.Instance.DeleteQuestAsync((int)(s as Button).CommandParameter);
            LoadQuests();
        }
    }
}