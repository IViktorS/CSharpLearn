using Basics.Block12.SchemaMigrations;
using Microsoft.EntityFrameworkCore;

namespace Basics.Block12;

public static class MigrationBasics
{
    // Работаем с одной базой SQLite в памяти. В начале каждого запуска
    // она пустая. Внутри Run соединение остаётся открытым, поэтому все шаги
    // видят одни и те же таблицы и строки.
    //
    // Запуск из корня: dotnet run --project Basics -- 12.6
    // Предсказания запиши здесь до запуска. Если вывод отличается,
    // сохрани исходный ответ и допиши ПОПРАВКУ.
    //
    // Задача 1. Открываем базу старой версии.
    // Найди в Run вызов Migrate("InitialStation"). В папке Migrations
    // открой файл, имя которого заканчивается на _InitialStation.cs.
    // Посмотри, какие таблицы и столбцы описаны в Up.
    // Затем запиши для блока «1. Старая база»:
    //   а) имена столбцов Panels в ожидаемом порядке,
    //   б) сколько записей будет в __EFMigrationsHistory и какие миграции
    //      в них записаны. Для ответа достаточно имён без дат.
    // ПРЕДСКАЗАНИЕ: Id, Name | 1 запись: InitialStation
    //
    // Задача 2. Обновляем заполненную базу.
    // Открой файл _AddPanelLocation.cs и прочитай Up. Для блока
    // «2. После обновления» запиши имя нового столбца, значение в нём
    // у каждой старой панели и пару Id | PanelId для светодиода.
    // В конце вывода терминала будет заголовок «=== 3. Повторный вызов ===».
    // Для строки «Ожидают применения: ...» под ним предскажи число миграций
    // ПЕРЕД вызовом Migrate() и объясни, появится ли ещё запись в истории.
    // ПРЕДСКАЗАНИЕ: Новый столбец Location, значение NULL для всех панелей, пара 10 | 1
    // 0 миграций, запись в истории не появится, т.к. все миграции уже применены.
    //
    // Задача 3. Сработает ли EnsureCreated на том же месте?
    // Найди комментарий «Замена для задачи 3» в Run. Представь, что вместо
    // этого Migrate() вызвали EnsureCreated(). Запиши, что произойдёт
    // в блоке «2. После обновления»: появится ли Location в списке столбцов,
    // выполнится ли SELECT с Location и изменится ли история миграций.
    // Затем замени только отмеченный вызов, запусти тему, сверь ответ
    // с блоком 2 и верни Migrate(). Блок 3 для этой задачи не проверяем.
    // ПРЕДСКАЗАНИЕ: Location не появится, SELECT с Location выдаст ошибку, история миграций не изменится.

    public static void Run()
    {
        using var sql = new SqlConsole();
        var options = new DbContextOptionsBuilder<MigrationStationContext>()
            .UseSqlite(sql.Connection)
            .Options;

        using var db = new MigrationStationContext(options);

        db.Database.Migrate("InitialStation");
        sql.Exec("INSERT INTO Panels (Id, Name) VALUES (1, 'ПИ-1'), (2, 'ПИ-2')");
        sql.Exec("INSERT INTO Leds (Id, PanelId) VALUES (10, 1)");

        Console.WriteLine("=== 1. Старая база ===");
        ShowSchemaAndHistory(sql);
        sql.Show("SELECT Id, Name FROM Panels ORDER BY Id");
        sql.Show("SELECT Id, PanelId FROM Leds ORDER BY Id");

        // Замена для задачи 3.
        db.Database.Migrate();

        Console.WriteLine("=== 2. После обновления ===");
        ShowSchemaAndHistory(sql);
        sql.Show("SELECT Id, Name, Location FROM Panels ORDER BY Id");
        sql.Show("SELECT Id, PanelId FROM Leds ORDER BY Id");

        Console.WriteLine("=== 3. Повторный вызов ===");
        Console.WriteLine($"Ожидают применения: {db.Database.GetPendingMigrations().Count()}");
        db.Database.Migrate();
        sql.Show("SELECT MigrationId FROM __EFMigrationsHistory ORDER BY MigrationId");
    }

    private static void ShowSchemaAndHistory(SqlConsole sql)
    {
        sql.Show("SELECT name FROM pragma_table_info('Panels') ORDER BY cid");
        sql.Show("SELECT MigrationId FROM __EFMigrationsHistory ORDER BY MigrationId");
    }
}
