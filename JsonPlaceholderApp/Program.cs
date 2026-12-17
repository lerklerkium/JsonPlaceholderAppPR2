using System.Net.Http.Json;
using JsonPlaceholderApp;

class Program
{
    // экземпляр HttpClient для повторного сет. подкл.
    private static readonly HttpClient httpClient = new HttpClient
    {
        BaseAddress = new Uri("https://jsonplaceholder.typicode.com/")
    };

    static async Task Main(string[] args)
    {
        while (true)
        {
            Console.WriteLine("\n=== ТАСК-МЕНЕДЖЕР (JSONPlaceholder) ===");
            Console.WriteLine("1. Показать задачи пользователя");
            Console.WriteLine("2. Найти задачу по ID");
            Console.WriteLine("3. Создать задачу");
            Console.WriteLine("4. Изменить статус задачи");
            Console.WriteLine("5. Удалить задачу");
            Console.WriteLine("0. Выход");
            Console.Write("\nВыберите действие: ");

            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    await ShowUserTodosAsync();
                    break;
                case "2":
                    await FindTodoByIdAsync();
                    break;
                case "3":
                    await CreateTodoAsync();
                    break;
                case "4":
                    await UpdateTodoStatusAsync();
                    break;
                case "5":
                    await DeleteTodoAsync();
                    break;
                case "0":
                    Console.WriteLine("Завершение работы программы.");
                    return;
                default:
                    Console.WriteLine("Некорректный пункт меню. Попробуйте снова.");
                    break;
            }
        }
    }

    // 1 get /todos?userId={id}
    private static async Task ShowUserTodosAsync()
    {
        Console.Write("Введите ID пользователя: ");
        if (!int.TryParse(Console.ReadLine(), out int userId))
        {
            Console.WriteLine("Некорректный ID!");
            return;
        }

        try
        {
            var response = await httpClient.GetAsync($"todos?userId={userId}");
            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine($"Ошибка HTTP-запроса: {response.StatusCode}");
                return;
            }

            var todos = await response.Content.ReadFromJsonAsync<List<Todo>>();
            if (todos == null || todos.Count == 0)
            {
                Console.WriteLine("Задачи для указанного пользователя не найдены.");
                return;
            }

            Console.WriteLine($"\n--- Задачи пользователя #{userId} ---");
            foreach (var todo in todos)
            {
                string status = todo.Completed ? "[x] Выполнено" : "[ ] В процессе";
                Console.WriteLine($"ID: {todo.Id,-4} | {status,-15} | {todo.Title}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка сети или десериализации: {ex.Message}");
        }
    }

    // 2 get /todos/{id}
    private static async Task FindTodoByIdAsync()
    {
        Console.Write("Введите ID задачи: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Некорректный ID!");
            return;
        }

        try
        {
            var response = await httpClient.GetAsync($"todos/{id}");
            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine($"Ошибка: Задача с ID {id} не найдена (Код: {response.StatusCode})");
                return;
            }

            var todo = await response.Content.ReadFromJsonAsync<Todo>();
            if (todo != null)
            {
                Console.WriteLine($"\n--- Информация о задаче #{todo.Id} ---");
                Console.WriteLine($"Пользователь (ID): {todo.UserId}");
                Console.WriteLine($"Название:           {todo.Title}");
                Console.WriteLine($"Статус:             {(todo.Completed ? "Выполнено" : "В процессе")}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка выполнения запроса: {ex.Message}");
        }
    }

    // 3 post /todos
    private static async Task CreateTodoAsync()
    {
        Console.Write("Введите ID пользователя: ");
        if (!int.TryParse(Console.ReadLine(), out int userId))
        {
            Console.WriteLine("Некорректный ID!");
            return;
        }

        Console.Write("Введите название новой задачи: ");
        string title = Console.ReadLine() ?? "";

        var newTodo = new Todo
        {
            UserId = userId,
            Title = title,
            Completed = false
        };

        try
        {
            var response = await httpClient.PostAsJsonAsync("todos", newTodo);
            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine($"Ошибка сервера при создании: {response.StatusCode}");
                return;
            }

            var createdTodo = await response.Content.ReadFromJsonAsync<Todo>();
            if (createdTodo != null)
            {
                Console.WriteLine($"\nУспешно создано! Сервер присвоил ID: #{createdTodo.Id}");
                Console.WriteLine($"Название: {createdTodo.Title}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при отправке POST-запроса: {ex.Message}");
        }
    }

    // 4 patch /todos/{id}
    private static async Task UpdateTodoStatusAsync()
    {
        Console.Write("Введите ID задачи для изменения статуса: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Некорректный ID!");
            return;
        }

        Console.Write("Установите статус (1 - Выполнено, 0 - В процессе): ");
        string statusInput = Console.ReadLine() ?? "";
        bool isCompleted = statusInput == "1";

        var patchData = new { completed = isCompleted };

        try
        {
            var response = await httpClient.PatchAsJsonAsync($"todos/{id}", patchData);
            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine($"Ошибка при обновлении задачи: {response.StatusCode}");
                return;
            }

            var updatedTodo = await response.Content.ReadFromJsonAsync<Todo>();
            if (updatedTodo != null)
            {
                Console.WriteLine($"\nСтатус задачи #{id} обновлен!");
                Console.WriteLine($"Новый статус 'completed': {updatedTodo.Completed}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при отправке PATCH-запроса: {ex.Message}");
        }
    }

    // 5 delete /todos/{id}
    private static async Task DeleteTodoAsync()
    {
        Console.Write("Введите ID задачи для удаления: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Некорректный ID!");
            return;
        }

        try
        {
            var response = await httpClient.DeleteAsync($"todos/{id}");
            if (response.IsSuccessStatusCode)
            {
                Console.WriteLine($"\nЗадача #{id} успешно удалена (Ответ сервера: {response.StatusCode})");
            }
            else
            {
                Console.WriteLine($"Не удалось удалить задачу #{id}. Код: {response.StatusCode}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при отправке DELETE-запроса: {ex.Message}");
        }
    }
}