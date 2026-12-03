using Microsoft.EntityFrameworkCore;

namespace Basics.Block12;

public static class Relationships
{
    // Схема базы — описание таблиц, столбцов и ограничений в SQL.
    // GenerateCreateScript() печатает её в консоль в начале прогона.
    // Ищи блоки CREATE TABLE. Исходные данные ниже — это строки таблиц,
    // которые программа добавляет после создания базы.
    //
    // Panels             Leds
    // +----+------+      +----+---------+
    // | Id | Name |      | Id | PanelId |
    // +----+------+      +----+---------+
    // |  1 | ПИ-1 |      | 10 |       1 |
    // |  2 | ПИ-2 |      +----+---------+
    // +----+------+
    //
    // Задача 1. Связь по соглашениям. Код менять не нужно.
    // 1. До запуска посмотри на классы Panel и Led ниже. Запиши, в блоке
    //    CREATE TABLE какой таблицы ожидаешь столбец PanelId и может ли он
    //    хранить NULL. Объясни, откуда это следует в C#-модели.
    //    Ожидаю в таблице Leds столбец PanelId NOT NULL. Это следует из того, что в классе Led свойство PanelId имеет тип int, который является значимым типом и не допускает null.
    //
    // 2. Программа удаляет панель с Id = 1. Запиши, какие строки ожидаешь
    //    увидеть в каждой таблице после DELETE. Для пустой таблицы так и напиши.
    //    Panels: (Id = 2, Name = 'ПИ-2'), Leds: пусто. Это следует из того, что в классе Led свойство PanelId является внешним ключом, ссылающимся на таблицу Panels.
    //    При удалении панели с Id = 1, все связанные с ней записи в таблице Leds будут удалены автоматически из-за каскадного удаления по умолчанию.  
    //
    // 3. Запусти dotnet run --project Basics -- 12.7. Сверь ответ из пункта 1
    //    с CREATE TABLE, а ответ из пункта 2 — с двумя SELECT в конце вывода.
    //    Выпиши фрагмент объявления внешнего ключа, объясняющий итог DELETE.
    //    Если предсказание разошлось с выводом, допиши ПОПРАВКУ.
    //     CONSTRAINT "FK_Leds_Panels_PanelId" FOREIGN KEY ("PanelId") REFERENCES "Panels" ("Id") ON DELETE CASCADE
    //
    // Задача 2. Запрет удаления связанной панели.
    // 1. Предскажи, выполнится ли тот же DELETE и какие строки останутся
    //    в каждой таблице, если у связи установить DeleteBehavior.Restrict.
    //   Предсказываю, что DELETE не выполнится и строки в таблицах останутся без изменений. Это следует из того, что при установке DeleteBehavior.Restrict,
    //   удаление записи в таблице Panels будет запрещено, если существуют связанные записи в таблице Leds.
    //
    // 2. Найди класс StationContext ниже. После DbSet<Led> Leds, перед
    //    закрывающей скобкой StationContext, добавь метод OnModelCreating.
    //    В разделе 3 конспекта показан класс целиком с методом и настройкой
    //    связи. Если метод уже есть, используй его. Добавь к цепочке OnDelete с Restrict.
    //
    // 3. Запусти тему. Сверь объявление внешнего ключа, результат DELETE
    //    и строки двух SELECT со своим предсказанием.
    //
    // Задача 3. Теневой внешний ключ.
    // 1. Верни модель к исходному поведению при удалении, убрав настройку
    //    Restrict. Предскажи, останется ли PanelId в CREATE TABLE и выполнится
    //    ли INSERT INTO Leds, если заменить свойство Led.PanelId теневым ключом.
    //    Ожидаю, что PanelId останется в CREATE TABLE, но INSERT INTO Leds не выполнится
    //
    // 2. Убери свойство PanelId из Led. В OnModelCreating настрой связь
    //    через строковое имя внешнего ключа и IsRequired, как в конспекте.
    //    SQL-команды в Run оставь как есть.
    //
    //
    // 3. Запусти тему. Найди столбец и ограничение в CREATE TABLE. Если
    //    выполнение дошло до DELETE, значит INSERT INTO Leds прошёл.
    //INSERT выполнится, потому что прямой SQL обращается к столбцу Leds.PanelId в SQLite. Убрали свойство из класса C#, а столбец остался.

    public static void Run()
    {
        using var sql = new SqlConsole();
        sql.Exec("PRAGMA foreign_keys = ON");
        var options = new DbContextOptionsBuilder<StationContext>()
            .UseSqlite(sql.Connection)
            .Options;

        using var db = new StationContext(options);
        Console.WriteLine(db.Database.GenerateCreateScript());
        db.Database.EnsureCreated();

        sql.Exec("INSERT INTO Panels (Id, Name) VALUES (1, 'ПИ-1'), (2, 'ПИ-2')");
        sql.Exec("INSERT INTO Leds (Id, PanelId) VALUES (10, 1)");
        sql.Show("DELETE FROM Panels WHERE Id = 1");
        sql.Show("SELECT Id, Name FROM Panels ORDER BY Id");
        sql.Show("SELECT Id, PanelId FROM Leds ORDER BY Id");
    }

    private sealed class StationContext(DbContextOptions<StationContext> options)
        : DbContext(options)
    {
        public DbSet<Panel> Panels => Set<Panel>();
        public DbSet<Led> Leds => Set<Led>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Led>()
                .HasOne(led => led.Panel)
                .WithMany(panel => panel.Leds)
                .HasForeignKey("PanelId").IsRequired();

            //.HasForeignKey(led => led.PanelId);
        }
    }

    private sealed class Panel
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public List<Led> Leds { get; } = new();
    }

    private sealed class Led
    {
        public int Id { get; set; }
        //public int PanelId { get; set; }
        public Panel Panel { get; set; } = null!;
    }
}
