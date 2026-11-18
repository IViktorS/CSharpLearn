using Microsoft.Data.Sqlite;

namespace Basics.Block12;

// Помощник для задач Блока 12: база SQLite в памяти и печать результатов запроса.
// Внутрь заглядывать не обязательно — это чёрный ящик, как кнопки в 7.3.
// Как C# разговаривает с базой (подключение, команда, чтение строк) — тема 12.4.

/// <summary>База SQLite в памяти: живёт, пока объект не освобождён.</summary>
public sealed class SqlConsole : IDisposable
{
    /// <summary>Открытое подключение к базе в памяти.</summary>
    private readonly SqliteConnection _db;

    /// <summary>
    /// Подключение к этой базе. С темы 12.4 его отдают EF Core, чтобы EF и Show
    /// работали с одной и той же базой в памяти.
    /// </summary>
    public SqliteConnection Connection => _db;

    /// <summary>Создаёт пустую базу в памяти.</summary>
    public SqlConsole()
    {
        _db = new SqliteConnection("Data Source=:memory:");
        _db.Open();
    }

    /// <summary>Выполняет команды, которые ничего не возвращают (CREATE, INSERT).</summary>
    public void Exec(string sql)
    {
        using var command = _db.CreateCommand();
        command.CommandText = sql;
        command.ExecuteNonQuery();
    }

    /// <summary>Выполняет запрос и печатает строки результата, NULL — словом NULL.</summary>
    public void Show(string sql)
    {
        Console.WriteLine("> " + sql);
        try
        {
            using var command = _db.CreateCommand();
            command.CommandText = sql;
            using var reader = command.ExecuteReader();
            var rows = 0;
            while (reader.Read())
            {
                rows++;
                var cells = new string[reader.FieldCount];
                for (var i = 0; i < reader.FieldCount; i++)
                    cells[i] = reader.IsDBNull(i) ? "NULL" : reader.GetValue(i).ToString() ?? "";
                Console.WriteLine("  " + string.Join(" | ", cells));
            }
            Console.WriteLine($"  (строк: {rows})");
        }
        catch (SqliteException e)
        {
            Console.WriteLine("  ОШИБКА: " + e.Message);
        }
        Console.WriteLine();
    }

    /// <summary>Закрывает подключение; база в памяти при этом исчезает.</summary>
    public void Dispose() => _db.Dispose();
}
