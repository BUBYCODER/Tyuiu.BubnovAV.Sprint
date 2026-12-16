using Microsoft.Data.Sqlite;
using BlazorTodo.Models;

namespace BlazorTodo.Services;

public class TodoRepository
{
    private readonly string connectionString;

    public TodoRepository(IWebHostEnvironment environment)
    {
        string directory = Path.Combine(environment.ContentRootPath, "App_Data");
        Directory.CreateDirectory(directory);
        connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = Path.Combine(directory, "todo.db")
        }.ToString();
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            CREATE TABLE IF NOT EXISTS TodoItems(
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Title TEXT NOT NULL,
                IsDone INTEGER NOT NULL DEFAULT 0
            )
            """;
        command.ExecuteNonQuery();
    }

    private SqliteConnection Open()
    {
        var connection = new SqliteConnection(connectionString);
        connection.Open();
        return connection;
    }

    public List<TodoItem> GetAll()
    {
        var items = new List<TodoItem>();
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT Id, Title, IsDone FROM TodoItems ORDER BY Id";
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            items.Add(new TodoItem
            {
                Id = reader.GetInt32(0), Title = reader.GetString(1), IsDone = reader.GetBoolean(2)
            });
        }
        return items;
    }

    public void Add(TodoItem item)
    {
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = "INSERT INTO TodoItems(Title, IsDone) VALUES ($title, $done)";
        command.Parameters.AddWithValue("$title", item.Title.Trim());
        command.Parameters.AddWithValue("$done", item.IsDone);
        command.ExecuteNonQuery();
    }

    public void Update(TodoItem item)
    {
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = "UPDATE TodoItems SET Title=$title, IsDone=$done WHERE Id=$id";
        command.Parameters.AddWithValue("$title", item.Title.Trim());
        command.Parameters.AddWithValue("$done", item.IsDone);
        command.Parameters.AddWithValue("$id", item.Id);
        command.ExecuteNonQuery();
    }

    public void Delete(int id)
    {
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM TodoItems WHERE Id=$id";
        command.Parameters.AddWithValue("$id", id);
        command.ExecuteNonQuery();
    }
}
