namespace AlibiQuest.Models;

public class Quest
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public string Genre { get; set; } = ""; 
    public string Difficulty { get; set; } = "";
    public int Price { get; set; }
    public int FearLevel { get; set; }
    public int Players { get; set; }
    public string ImagePath { get; set; } = "dotnet_bot.png";
}