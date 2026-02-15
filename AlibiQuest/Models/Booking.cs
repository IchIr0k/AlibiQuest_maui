namespace AlibiQuest.Models;

public class Booking
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int QuestId { get; set; }
    public string QuestTitle { get; set; } = "";
    public string Date { get; set; } = "";
    public string Time { get; set; } = "";
    public string Status { get; set; } = "active"; 
}