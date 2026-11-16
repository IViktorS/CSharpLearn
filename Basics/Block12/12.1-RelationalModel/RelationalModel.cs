namespace Basics.Block12;

// ТЕМА 12.1 — Реляционная модель и SQL (вне очереди: EF Core на работе)
//
// Конспект: 12.1-RelationalModel.md в этой же папке.
// Запуск:   dotnet run --project Basics -- 12.1
//
// Все три задачи — предсказания, как в Блоке 1: впиши ПРЕДСКАЗАНИЕ,
// потом запускай. Предсказание — это СТРОКИ результата (или «0 строк»)
// и почему именно они.
//
// SqlConsole — помощник из соседнего файла: Exec выполняет команду,
// Show выполняет запрос и печатает строки, NULL — словом NULL.
// Внутрь заглядывать не нужно.
//
// БАЗА ДЛЯ ВСЕХ ЗАДАЧ — панели индикации (ПИ) и их светодиоды, как в
// рабочем проекте, только проще. Светодиод либо привязан к зоне (в
// AreaName — имя зоны), либо свободен (AreaName = NULL).
//
//   Panels                 Leds
//   Id | Name              Id | PanelId | LedIndex | AreaName
//   ---+-----              ---+---------+----------+---------
//    1 | ПИ-1               1 |    1    |    0     | Цех
//    2 | ПИ-2               2 |    1    |    1     | NULL
//    3 | ПИ-3               3 |    2    |    0     | Склад
//    4 | ПИ-4               4 |    2    |    1     | Цех
//                           5 |    2    |    2     | NULL
//                           6 |    4    |    0     | Склад
//
// ДОГОВОРЁННОСТЬ ЭТОЙ БАЗЫ: у панели ровно столько светодиодов, сколько
// строк с её PanelId записано в Leds. У настоящей ПИ их 60, но база знает
// только то, что в неё записали, а 60 строк на панель сделали бы вывод
// нечитаемым. Поэтому «свободный светодиод» — это строка с AreaName = NULL.
// Отсюда:
//   ПИ-3 — в Leds нет ни одной строки с PanelId = 3, светодиодов нет;
//   ПИ-4 — строка с PanelId = 4 одна (Id 6), в AreaName — Склад,
//          значит строк со свободными светодиодами у ПИ-4 нет.

public static class RelationalModel
{
    public static void Run()
    {
        using var db = new SqlConsole();
        db.Exec("""
            CREATE TABLE Panels (
                Id   INTEGER PRIMARY KEY,
                Name TEXT NOT NULL
            );
            CREATE TABLE Leds (
                Id       INTEGER PRIMARY KEY,
                PanelId  INTEGER NOT NULL REFERENCES Panels(Id),
                LedIndex INTEGER NOT NULL,
                AreaName TEXT NULL
            );
            INSERT INTO Panels (Id, Name) VALUES (1, 'ПИ-1'), (2, 'ПИ-2'), (3, 'ПИ-3'), (4, 'ПИ-4');
            INSERT INTO Leds (Id, PanelId, LedIndex, AreaName) VALUES
                (1, 1, 0, 'Цех'), (2, 1, 1, NULL),
                (3, 2, 0, 'Склад'), (4, 2, 1, 'Цех'), (5, 2, 2, NULL),
                (6, 4, 0, 'Склад');
            """);

        Task1(db);
        Task2(db);
        Task3(db);
    }

    // ── ЗАДАЧА 1: WHERE и NULL ────────────────────────────────────────────
    //
    // ПРЕДСКАЗАНИЕ (1) SELECT Id FROM Leds WHERE PanelId = 2: 3,4,5
    // ПРЕДСКАЗАНИЕ (2) SELECT Id FROM Leds WHERE AreaName = NULL: 0 строк
    // ПРЕДСКАЗАНИЕ (3) SELECT Id FROM Leds WHERE AreaName <> 'Цех': 3,6
    // ПРЕДСКАЗАНИЕ (4) SELECT COUNT(*), COUNT(AreaName) FROM Leds: 6 | 4
    //
    // ПРЕДСКАЗАНИЕ (5) в каком из четырёх уверенность ниже всего? Номером: 2
    //
    private static void Task1(SqlConsole db)
    {
        Console.WriteLine("--- Задача 1 ---");
        db.Show("SELECT Id FROM Leds WHERE PanelId = 2");
        db.Show("SELECT Id FROM Leds WHERE AreaName = NULL");
        db.Show("SELECT Id FROM Leds WHERE AreaName <> 'Цех'");
        db.Show("SELECT COUNT(*), COUNT(AreaName) FROM Leds");
    }

    // ── ЗАДАЧА 2: JOIN против LEFT JOIN ───────────────────────────────────
    //
    // Нужен список «панель — номер светодиода» для всех панелей.
    //
    // ПРЕДСКАЗАНИЕ (1) сколько строк и есть ли среди них ПИ-3: 
    //   SELECT p.Name, l.LedIndex FROM Panels p JOIN Leds l ON l.PanelId = p.Id
    //   ПИ-1|1, ПИ-1|2, ПИ-2|3, ПИ-2|4, ПИ-2|5, ПИ-4|6
    //
    // ПРЕДСКАЗАНИЕ (2) сколько строк, есть ли ПИ-3, и что у неё в LedIndex: 
    //   SELECT p.Name, l.LedIndex FROM Panels p LEFT JOIN Leds l ON l.PanelId = p.
    //   ПИ-1|0, ПИ-1|1, ПИ-2|0, ПИ-2|1, ПИ-2|2, ПИ-3|NULL, ПИ-4|0
    //
    // ПРЕДСКАЗАНИЕ (3) поменяли таблицы местами — какие панели будут в
    //   результате и почему:
    //   SELECT p.Name, l.LedIndex FROM Leds l LEFT JOIN Panels p ON p.Id = l.PanelId
    //   0|ПИ-1 1|ПИ-1 0|ПИ-2 1|ПИ-2 2|ПИ-2 0|ПИ-4 берем все строки из Leds, а к ним подставляем панели по PanelId
    //
    private static void Task2(SqlConsole db)
    {
        Console.WriteLine("--- Задача 2 ---");
        db.Show("SELECT p.Name, l.LedIndex FROM Panels p JOIN Leds l ON l.PanelId = p.Id");
        db.Show("SELECT p.Name, l.LedIndex FROM Panels p LEFT JOIN Leds l ON l.PanelId = p.Id");
        db.Show("SELECT p.Name, l.LedIndex FROM Leds l LEFT JOIN Panels p ON p.Id = l.PanelId");
    }

    // ── ЗАДАЧА 3 (ПРОВОКАЦИОННАЯ): сколько свободных светодиодов ─────────
    //
    // Шаг 1. Предскажи, что покажут два запроса — по каждой панели число:
    //
    // ПРЕДСКАЗАНИЕ (1)
    //   SELECT p.Name, COUNT(*) FROM Panels p LEFT JOIN Leds l ON l.PanelId = p.Id
    //   GROUP BY p.Id, p.Name
    //   ПИ-1|2, ПИ-2|3, ПИ-3|1, ПИ-4|1
    //
    // ПРЕДСКАЗАНИЕ (2)
    //   SELECT p.Name, COUNT(l.Id) FROM Panels p LEFT JOIN Leds l ON l.PanelId = p.Id
    //   GROUP BY p.Id, p.Name
    //   ПИ-1|2, ПИ-2|3, ПИ-3|0, ПИ-4|1
    //
    // Шаг 2. Напиши САМ запрос: для КАЖДОЙ из четырёх панелей — число её
    //   СВОБОДНЫХ светодиодов (AreaName = NULL). Панели без свободных
    //   светодиодов тоже должны быть в списке, с нулём.
    //   Впиши запрос в db.Show ниже вместо заглушки и запусти.
    //
    // ПРЕДСКАЗАНИЕ (3) что покажет ТВОЙ запрос, до запуска:
    //   ПИ-1|1, ПИ-2|1, ПИ-3|0, ПИ-4|0
    // Первоначально в запросе была ошибка. l.AreaName IS NULL было в WHERE. После создания таблицы в ON мы отфильтровывали строки с не NULL, куда попадала ПИ-4
    //
    // Не совпало — не переписывай предсказание, допиши ниже ПОПРАВКУ.
    //
    private static void Task3(SqlConsole db)
    {
        Console.WriteLine("--- Задача 3 ---");
        db.Show("SELECT p.Name, COUNT(*) FROM Panels p LEFT JOIN Leds l ON l.PanelId = p.Id GROUP BY p.Id, p.Name");
        db.Show("SELECT p.Name, COUNT(l.Id) FROM Panels p LEFT JOIN Leds l ON l.PanelId = p.Id GROUP BY p.Id, p.Name");

        db.Show("SELECT p.Name, COUNT(l.Id) FROM Panels p LEFT JOIN Leds l ON l.PanelId = p.Id AND l.AreaName IS NULL GROUP BY p.Id, p.Name");
    }
}
