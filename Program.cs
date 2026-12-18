using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

// MY GAME LIBRARY

List<Game> games = LoadGames();

bool isRunning = true;

while (isRunning)
{
    Console.Clear();

    Console.WriteLine("======================================");
    Console.WriteLine("           MY GAME LIBRARY");
    Console.WriteLine("       МОЯ ИГРОВАЯ БИБЛИОТЕКА");
    Console.WriteLine("======================================");

    Console.WriteLine("1. Добавить игру");
    Console.WriteLine("2. Показать все игры");
    Console.WriteLine("3. Найти игру");
    Console.WriteLine("4. Удалить игру");
    Console.WriteLine("5. Изменить информацию об игре");
    Console.WriteLine("6. Сортировать игры");
    Console.WriteLine("7. Фильтровать игры");
    Console.WriteLine("8. Статистика библиотеки");
    Console.WriteLine("9. Уникальные жанры");
    Console.WriteLine("10. Сохранить библиотеку");
    Console.WriteLine("11. Загрузить библиотеку");
    Console.WriteLine("0. Выход");

    Console.WriteLine("======================================");

    int choice = ReadInt("Выберите действие: ", 0, 11);

    switch (choice)
    {
        case 1:
            AddGame();
            break;

        case 2:
            ShowGames(games);
            break;

        case 3:
            SearchGame();
            break;

        case 4:
            DeleteGame();
            break;

        case 5:
            EditGame();
            break;

        case 6:
            SortGames();
            break;

        case 7:
            FilterGames();
            break;

        case 8:
            ShowStatistics();
            break;

        case 9:
            ShowUniqueGenres();
            break;

        case 10:
            SaveGames();
            break;

        case 11:
            games = LoadGames();
            break;

        case 0:
            SaveGames();
            isRunning = false;
            Console.WriteLine("Программа завершена!");
            break;
    }

    if (isRunning)
    {
        Console.WriteLine();
        Console.WriteLine("Нажмите Enter для продолжения...");
        Console.ReadLine();
    }
}

// ДОБАВЛЕНИЕ ИГРЫ

void AddGame()
{
    Console.Clear();

    Console.WriteLine("=== ДОБАВЛЕНИЕ ИГРЫ ===");

    Game game = new Game();

    game.Id = GetNextId();

    Console.Write("Название игры: ");
    game.Title = ReadText();

    Console.Write("Жанр: ");
    game.Genre = ReadText();

    Console.Write("Платформа: ");
    game.Platform = ReadText();

    game.Year = ReadInt("Год выпуска: ", 1950, 2100);

    Console.WriteLine();
    Console.WriteLine("Статус игры:");
    Console.WriteLine("1. Пройдена");
    Console.WriteLine("2. Играю");
    Console.WriteLine("3. Хочу пройти");

    int status = ReadInt("Выберите статус: ", 1, 3);

    switch (status)
    {
        case 1:
            game.Status = "Пройдена";
            break;

        case 2:
            game.Status = "Играю";
            break;

        case 3:
            game.Status = "Хочу пройти";
            break;
    }

    game.Rating = ReadInt("Оценка (0-10): ", 0, 10);

    games.Add(game);

    Console.WriteLine();
    Console.WriteLine("Игра успешно добавлена!");
    Console.WriteLine($"ID игры: {game.Id}");
}

// ПОКАЗ ВСЕХ ИГР

void ShowGames(List<Game> list)
{
    Console.Clear();

    Console.WriteLine("=== СПИСОК ИГР ===");

    if (list.Count == 0)
    {
        Console.WriteLine("Библиотека пуста.");
        return;
    }

    for (int i = 0; i < list.Count; i++)
    {
        Console.WriteLine("--------------------------------------");

        Console.WriteLine($"ID: {list[i].Id}");
        Console.WriteLine($"Название: {list[i].Title}");
        Console.WriteLine($"Жанр: {list[i].Genre}");
        Console.WriteLine($"Платформа: {list[i].Platform}");
        Console.WriteLine($"Год: {list[i].Year}");
        Console.WriteLine($"Статус: {list[i].Status}");
        Console.WriteLine($"Оценка: {list[i].Rating}/10");
    }

    Console.WriteLine("--------------------------------------");
    Console.WriteLine($"Всего игр: {list.Count}");
}

// ПОИСК ИГРЫ

void SearchGame()
{
    Console.Clear();

    Console.WriteLine("=== ПОИСК ИГРЫ ===");

    Console.Write("Введите название игры: ");

    string search = ReadText();

    bool found = false;

    for (int i = 0; i < games.Count; i++)
    {
        if (games[i].Title.Contains(
            search,
            StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("--------------------------------------");

            Console.WriteLine($"ID: {games[i].Id}");
            Console.WriteLine($"Название: {games[i].Title}");
            Console.WriteLine($"Жанр: {games[i].Genre}");
            Console.WriteLine($"Платформа: {games[i].Platform}");
            Console.WriteLine($"Год: {games[i].Year}");
            Console.WriteLine($"Статус: {games[i].Status}");
            Console.WriteLine($"Оценка: {games[i].Rating}/10");

            found = true;
        }
    }

    if (!found)
    {
        Console.WriteLine("Игра не найдена.");
    }
}

// УДАЛЕНИЕ ИГРЫ

void DeleteGame()
{
    Console.Clear();

    Console.WriteLine("=== УДАЛЕНИЕ ИГРЫ ===");

    int id = ReadInt("Введите ID игры: ", 1, 1000000);

    bool found = false;

    for (int i = 0; i < games.Count; i++)
    {
        if (games[i].Id == id)
        {
            Console.WriteLine($"Найдена игра: {games[i].Title}");

            games.RemoveAt(i);

            Console.WriteLine("Игра успешно удалена!");

            found = true;
            break;
        }
    }

    if (!found)
    {
        Console.WriteLine("Игра с таким ID не найдена.");
    }
}


// РЕДАКТИРОВАНИЕ ИГРЫ

void EditGame()
{
    Console.Clear();

    Console.WriteLine("=== РЕДАКТИРОВАНИЕ ИГРЫ ===");

    int id = ReadInt("Введите ID игры: ", 1, 1000000);

    Game? selectedGame = null;

    for (int i = 0; i < games.Count; i++)
    {
        if (games[i].Id == id)
        {
            selectedGame = games[i];
            break;
        }
    }

    if (selectedGame == null)
    {
        Console.WriteLine("Игра не найдена.");
        return;
    }

    Console.WriteLine($"Редактирование: {selectedGame.Title}");

    Console.Write("Новое название: ");
    selectedGame.Title = ReadText();

    Console.Write("Новый жанр: ");
    selectedGame.Genre = ReadText();

    Console.Write("Новая платформа: ");
    selectedGame.Platform = ReadText();

    selectedGame.Year = ReadInt("Новый год: ", 1950, 2100);

    Console.WriteLine("Статус:");
    Console.WriteLine("1. Пройдена");
    Console.WriteLine("2. Играю");
    Console.WriteLine("3. Хочу пройти");

    int status = ReadInt("Выберите статус: ", 1, 3);

    switch (status)
    {
        case 1:
            selectedGame.Status = "Пройдена";
            break;

        case 2:
            selectedGame.Status = "Играю";
            break;

        case 3:
            selectedGame.Status = "Хочу пройти";
            break;
    }

    selectedGame.Rating = ReadInt("Новая оценка: ", 0, 10);

    Console.WriteLine("Информация успешно изменена!");
}


// СОРТИРОВКА ИГР

void SortGames()
{
    Console.Clear();

    Console.WriteLine("=== СОРТИРОВКА ===");

    Console.WriteLine("1. По названию");
    Console.WriteLine("2. По году выпуска");
    Console.WriteLine("3. По оценке");

    int choice = ReadInt("Выберите сортировку: ", 1, 3);

    // Пузырьковая сортировка

    for (int i = 0; i < games.Count - 1; i++)
    {
        for (int j = 0; j < games.Count - 1 - i; j++)
        {
            bool needSwap = false;

            if (choice == 1)
            {
                needSwap = string.Compare(
                    games[j].Title,
                    games[j + 1].Title,
                    StringComparison.OrdinalIgnoreCase) > 0;
            }
            else if (choice == 2)
            {
                needSwap = games[j].Year > games[j + 1].Year;
            }
            else if (choice == 3)
            {
                needSwap = games[j].Rating < games[j + 1].Rating;
            }

            if (needSwap)
            {
                Game temp = games[j];

                games[j] = games[j + 1];

                games[j + 1] = temp;
            }
        }
    }

    Console.WriteLine("Сортировка успешно выполнена!");

    ShowGames(games);
}

// ФИЛЬТРАЦИЯ ИГР

void FilterGames()
{
    Console.Clear();

    Console.WriteLine("=== ФИЛЬТРАЦИЯ ===");

    Console.WriteLine("1. Пройдена");
    Console.WriteLine("2. Играю");
    Console.WriteLine("3. Хочу пройти");

    int choice = ReadInt("Выберите статус: ", 1, 3);

    string status = "";

    switch (choice)
    {
        case 1:
            status = "Пройдена";
            break;

        case 2:
            status = "Играю";
            break;

        case 3:
            status = "Хочу пройти";
            break;
    }

    List<Game> filteredGames = new List<Game>();

    for (int i = 0; i < games.Count; i++)
    {
        if (games[i].Status == status)
        {
            filteredGames.Add(games[i]);
        }
    }

    Console.WriteLine();
    Console.WriteLine($"Игры со статусом: {status}");

    ShowGames(filteredGames);
}


// СТАТИСТИКА

void ShowStatistics()
{
    Console.Clear();

    Console.WriteLine("=== СТАТИСТИКА БИБЛИОТЕКИ ===");

    int completed = 0;
    int playing = 0;
    int planned = 0;

    int totalRating = 0;
    int ratedGames = 0;

    for (int i = 0; i < games.Count; i++)
    {
        if (games[i].Status == "Пройдена")
        {
            completed++;
        }
        else if (games[i].Status == "Играю")
        {
            playing++;
        }
        else if (games[i].Status == "Хочу пройти")
        {
            planned++;
        }

        if (games[i].Rating > 0)
        {
            totalRating += games[i].Rating;
            ratedGames++;
        }
    }

    double averageRating = 0;

    if (ratedGames > 0)
    {
        averageRating = (double)totalRating / ratedGames;
    }

    Console.WriteLine($"Всего игр: {games.Count}");
    Console.WriteLine($"Пройдено: {completed}");
    Console.WriteLine($"В процессе: {playing}");
    Console.WriteLine($"В планах: {planned}");
    Console.WriteLine($"Средняя оценка: {averageRating:F2}");
}


// УНИКАЛЬНЫЕ ЖАНРЫ

void ShowUniqueGenres()
{
    Console.Clear();

    Console.WriteLine("=== УНИКАЛЬНЫЕ ЖАНРЫ ===");

    HashSet<string> genres = new HashSet<string>(
        StringComparer.OrdinalIgnoreCase);

    for (int i = 0; i < games.Count; i++)
    {
        genres.Add(games[i].Genre);
    }

    if (genres.Count == 0)
    {
        Console.WriteLine("Жанров пока нет.");
        return;
    }

    foreach (string genre in genres)
    {
        Console.WriteLine("- " + genre);
    }

    Console.WriteLine($"Всего уникальных жанров: {genres.Count}");
}


// ПОЛУЧЕНИЕ СЛЕДУЮЩЕГО ID


int GetNextId()
{
    int maxId = 0;

    for (int i = 0; i < games.Count; i++)
    {
        if (games[i].Id > maxId)
        {
            maxId = games[i].Id;
        }
    }

    return maxId + 1;
}

// СОХРАНЕНИЕ В JSON

void SaveGames()
{
    try
    {
        Directory.CreateDirectory("data");

        string json = JsonSerializer.Serialize(
            games,
            new JsonSerializerOptions
            {
                WriteIndented = true
            });

        File.WriteAllText("data/games.json", json);

        Console.WriteLine("Библиотека успешно сохранена!");
    }
    catch (IOException)
    {
        Console.WriteLine("Ошибка при работе с файлом.");
    }
    catch (UnauthorizedAccessException)
    {
        Console.WriteLine("Нет доступа к файлу.");
    }
}


// ЗАГРУЗКА ИЗ JSON

List<Game> LoadGames()
{
    try
    {
        if (!File.Exists("data/games.json"))
        {
            return new List<Game>();
        }

        string json = File.ReadAllText("data/games.json");

        List<Game>? loadedGames =
            JsonSerializer.Deserialize<List<Game>>(json);

        Console.WriteLine("Библиотека загружена!");

        return loadedGames ?? new List<Game>();
    }
    catch (JsonException)
    {
        Console.WriteLine("Ошибка формата JSON.");

        return new List<Game>();
    }
    catch (IOException)
    {
        Console.WriteLine("Ошибка чтения файла.");

        return new List<Game>();
    }
    catch (UnauthorizedAccessException)
    {
        Console.WriteLine("Нет доступа к файлу.");

        return new List<Game>();
    }
}


// ПРОВЕРКА ЧИСЛОВОГО ВВОДА

int ReadInt(string message, int min, int max)
{
    while (true)
    {
        Console.Write(message);

        string? input = Console.ReadLine();

        if (int.TryParse(input, out int number))
        {
            if (number >= min && number <= max)
            {
                return number;
            }
        }

        Console.WriteLine(
            $"Введите целое число от {min} до {max}.");
    }
}


// ПРОВЕРКА ТЕКСТОВОГО ВВОДА

string ReadText()
{
    while (true)
    {
        string? text = Console.ReadLine();

        if (!string.IsNullOrWhiteSpace(text))
        {
            return text.Trim();
        }

        Console.Write("Поле не может быть пустым. Повторите ввод: ");
    }
}


// КЛАСС ИГРЫ

List<string> titles = new List<string>();
List<string> genres = new List<string>();
List<string> platforms = new List<string>();

List<int> years = new List<int>();
List<int> ratings = new List<int>();
List<string> statuses = new List<string>();
List<int> ids = new List<int>();
