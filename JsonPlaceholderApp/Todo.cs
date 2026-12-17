using System.Text.Json.Serialization;

namespace JsonPlaceholderApp;

/// <summary>
/// Класс с моделью задачи (todo) api
/// </summary>
public class Todo
{
    [JsonPropertyName("userId")]
    public int UserId { get; set; }

    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [JsonPropertyName("completed")]
    public bool Completed { get; set; }
}