using Microsoft.Data.Sqlite;
using AlibiQuest.Models;

namespace AlibiQuest.Services;

public class DatabaseService
{
    private static string DbPath => Path.Combine(FileSystem.AppDataDirectory, "alibi_final.db");
    public static DatabaseService Instance { get; } = new DatabaseService();
    public static User? CurrentUser { get; set; }

    public static void InitializeDatabase()
    {
        using var conn = new SqliteConnection($"Data Source={DbPath}");
        conn.Open();
        new SqliteCommand("CREATE TABLE IF NOT EXISTS users (id INTEGER PRIMARY KEY AUTOINCREMENT, username TEXT UNIQUE, password TEXT, is_admin INTEGER)", conn).ExecuteNonQuery();
        new SqliteCommand("CREATE TABLE IF NOT EXISTS quests (id INTEGER PRIMARY KEY AUTOINCREMENT, title TEXT, description TEXT, genre TEXT, difficulty TEXT, price INTEGER, fear_level INTEGER, players INTEGER, image_path TEXT)", conn).ExecuteNonQuery();
        new SqliteCommand("CREATE TABLE IF NOT EXISTS bookings (id INTEGER PRIMARY KEY AUTOINCREMENT, user_id INTEGER, quest_id INTEGER, quest_title TEXT, date TEXT, time TEXT, status TEXT)", conn).ExecuteNonQuery();

        var check = new SqliteCommand("SELECT COUNT(*) FROM users WHERE username = 'admin'", conn).ExecuteScalar();
        if (Convert.ToInt32(check) == 0)
        {
            string hash = BCrypt.Net.BCrypt.HashPassword("admin");
            var cmd = new SqliteCommand("INSERT INTO users (username, password, is_admin) VALUES ('admin', @p, 1)", conn);
            cmd.Parameters.AddWithValue("@p", hash);
            cmd.ExecuteNonQuery();
        }
    }

    public async Task<bool> LoginAsync(string user, string pass)
    {
        using var conn = new SqliteConnection($"Data Source={DbPath}");
        await conn.OpenAsync();
        var cmd = new SqliteCommand("SELECT id, username, is_admin, password FROM users WHERE username = @u", conn);
        cmd.Parameters.AddWithValue("@u", user);
        using var r = await cmd.ExecuteReaderAsync();
        if (await r.ReadAsync())
        {
            if (BCrypt.Net.BCrypt.Verify(pass, r.GetString(3)))
            {
                CurrentUser = new User { Id = r.GetInt32(0), Username = r.GetString(1), IsAdmin = r.GetInt32(2) == 1 };
                return true;
            }
        }
        return false;
    }

    public async Task<bool> RegisterAsync(string user, string pass)
    {
        try
        {
            using var conn = new SqliteConnection($"Data Source={DbPath}");
            await conn.OpenAsync();
            var cmd = new SqliteCommand("INSERT INTO users (username, password, is_admin) VALUES (@u, @p, 0)", conn);
            cmd.Parameters.AddWithValue("@u", user);
            cmd.Parameters.AddWithValue("@p", BCrypt.Net.BCrypt.HashPassword(pass));
            return await cmd.ExecuteNonQueryAsync() > 0;
        }
        catch { return false; }
    }

    public async Task<List<Quest>> GetQuestsAsync(string search = "", string genre = "Все жанры")
    {
        var list = new List<Quest>();
        using var conn = new SqliteConnection($"Data Source={DbPath}");
        await conn.OpenAsync();
        string query = "SELECT * FROM quests WHERE title LIKE @s";
        if (genre != "Все жанры") query += " AND genre LIKE @g";
        var cmd = new SqliteCommand(query, conn);
        cmd.Parameters.AddWithValue("@s", $"%{search}%");
        if (genre != "Все жанры") cmd.Parameters.AddWithValue("@g", $"%{genre}%");
        using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
            list.Add(new Quest { Id = r.GetInt32(0), Title = r.GetString(1), Description = r.GetString(2), Genre = r.GetString(3), Difficulty = r.GetString(4), Price = r.GetInt32(5), FearLevel = r.GetInt32(6), Players = r.GetInt32(7), ImagePath = r.GetString(8) });
        return list;
    }

    public async Task<bool> AddQuestAsync(Quest q)
    {
        using var conn = new SqliteConnection($"Data Source={DbPath}");
        await conn.OpenAsync();
        var cmd = new SqliteCommand("INSERT INTO quests (title, description, genre, difficulty, price, fear_level, players, image_path) VALUES (@t, @d, @g, @df, @p, @f, @pl, @i)", conn);
        cmd.Parameters.AddWithValue("@t", q.Title); cmd.Parameters.AddWithValue("@d", q.Description); cmd.Parameters.AddWithValue("@g", q.Genre); cmd.Parameters.AddWithValue("@df", q.Difficulty); cmd.Parameters.AddWithValue("@p", q.Price); cmd.Parameters.AddWithValue("@f", q.FearLevel); cmd.Parameters.AddWithValue("@pl", q.Players); cmd.Parameters.AddWithValue("@i", q.ImagePath);
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    public async Task<bool> DeleteQuestAsync(int id)
    {
        using var conn = new SqliteConnection($"Data Source={DbPath}");
        await conn.OpenAsync();
        var cmd = new SqliteCommand("DELETE FROM quests WHERE id = @id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    public async Task<List<string>> GetAvailableTimeSlotsAsync(int questId, string date)
    {
        var allSlots = new List<string> { "10:00", "12:00", "14:00", "16:00", "18:00", "20:00" };
        var taken = new List<string>();
        using var conn = new SqliteConnection($"Data Source={DbPath}");
        await conn.OpenAsync();
        var cmd = new SqliteCommand("SELECT time FROM bookings WHERE quest_id = @q AND date = @d AND status = 'active'", conn);
        cmd.Parameters.AddWithValue("@q", questId); cmd.Parameters.AddWithValue("@d", date);
        using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync()) taken.Add(r.GetString(0));
        return allSlots.Where(s => !taken.Contains(s)).ToList();
    }

    public async Task<bool> CreateBookingAsync(int qId, string title, string date, string time)
    {
        if (CurrentUser == null) return false;
        using var conn = new SqliteConnection($"Data Source={DbPath}");
        await conn.OpenAsync();
        var cmd = new SqliteCommand("INSERT INTO bookings (user_id, quest_id, quest_title, date, time, status) VALUES (@u, @q, @qt, @d, @t, 'active')", conn);
        cmd.Parameters.AddWithValue("@u", CurrentUser.Id); cmd.Parameters.AddWithValue("@q", qId); cmd.Parameters.AddWithValue("@qt", title); cmd.Parameters.AddWithValue("@d", date); cmd.Parameters.AddWithValue("@t", time);
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    public async Task<List<Booking>> GetUserBookingsAsync()
    {
        var list = new List<Booking>();
        if (CurrentUser == null) return list;
        using var conn = new SqliteConnection($"Data Source={DbPath}");
        await conn.OpenAsync();
        var cmd = new SqliteCommand("SELECT id, quest_title, date, time, status FROM bookings WHERE user_id = @u", conn);
        cmd.Parameters.AddWithValue("@u", CurrentUser.Id);
        using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync()) list.Add(new Booking { Id = r.GetInt32(0), QuestTitle = r.GetString(1), Date = r.GetString(2), Time = r.GetString(3), Status = r.GetString(4) });
        return list;
    }

    public async Task CancelBookingAsync(int id)
    {
        using var conn = new SqliteConnection($"Data Source={DbPath}");
        await conn.OpenAsync();
        var cmd = new SqliteCommand("UPDATE bookings SET status = 'cancelled' WHERE id = @id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task<bool> UpdateQuestAsync(Quest q)
    {
        using var conn = new SqliteConnection($"Data Source={DbPath}");
        await conn.OpenAsync();
        var cmd = new SqliteCommand(@"UPDATE quests SET title=@t, description=@d, genre=@g, 
                                difficulty=@df, price=@p, fear_level=@f, players=@pl WHERE id=@id", conn);
        cmd.Parameters.AddWithValue("@t", q.Title);
        cmd.Parameters.AddWithValue("@d", q.Description);
        cmd.Parameters.AddWithValue("@g", q.Genre);
        cmd.Parameters.AddWithValue("@df", q.Difficulty);
        cmd.Parameters.AddWithValue("@p", q.Price);
        cmd.Parameters.AddWithValue("@f", q.FearLevel);
        cmd.Parameters.AddWithValue("@pl", q.Players);
        cmd.Parameters.AddWithValue("@id", q.Id);
        return await cmd.ExecuteNonQueryAsync() > 0;
    }
}