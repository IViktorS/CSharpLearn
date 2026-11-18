using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Basics.Block12;

// ТЕМА 12.4 — EF Core: DbContext и модель (вне очереди: EF Core на работе)
//
// Конспект: 12.4-DbContextModel.md в этой же папке.
// Запуск:   dotnet run --project Basics -- 12.4
//
// Все три задачи — предсказания: впиши ПРЕДСКАЗАНИЕ, потом запускай.
// Не совпало — не переписывай предсказание, допиши ниже ПОПРАВКУ.
//
// Классы — панели индикации и светодиоды, как в 12.1, только теперь
// таблицы строит не наш CREATE TABLE, а EF Core из классов C#.
// Классы и контексты — в конце файла, под задачами.

public static class DbContextModel
{
    public static void Run()
    {
        Task1();
        Task2();
        Task3();
    }

    // ── ЗАДАЧА 1: соглашения ──────────────────────────────────────────────
    //
    // Посмотри на классы Panel и Led и на Task1Context (в конце файла).
    // Никакой настройки нет — только соглашения.
    //
    // Запишешь ответ таблицей, как в конспекте: для каждой таблицы — её имя
    // и столбцы, у каждого столбца — NULL или NOT NULL. Ключ отметь.
    //
    // ПРЕДСКАЗАНИЕ (1) таблица для Panel — имя и столбцы:
    //
    // Название таблицы: Panels
    //  "Id"                NOT NULL PRIMARY KEY
    //  "Name"              NOT NULL
    //  "Comment"           NULL
    //  "SerialNumber"      NOT NULL
    //  "CanLineAddress"    NOT NULL
    //  "Leds"              столбца нет
    //  "LedCount"          столбца нет
    //
    // ПРЕДСКАЗАНИЕ (2) таблица для Led — имя и столбцы:
    //
    // Название таблицы: Leds Правка: ПОПРАВКА. Задается  в public DbSet<Led> AllLeds => Set<Led>(); Task1Context. Я подумал, что просто будет называться во множественном числе. Забыл про то, что название задается.
    //  "Id"                  NOT NULL PRIMARY KEY
    //  "LedIndex"            NOT NULL
    //  "AreaName"            NULL
    //  "Brightness"          NULL
    //  "PanelId"             NOT NULL FOREIGN KEY
    //  Panel                 столбца нет
    //  Color                 столбца нет
    //  IsFree                столбца нет
    //  Mark                  столбца нет
    //  BlinkCount            столбца нет
    //
    // ПРЕДСКАЗАНИЕ (3) какие свойства и поля Panel и Led НЕ стали столбцами
    //   и почему — по каждому:
    //
    // Название таблицы: Panels
    //  "Leds"              список, столбца нет
    //  "LedCount"          вычисляемое свойство, столбца нет
    //
    // Название таблицы: Leds
    //  Panel                 ссылка на объект,столбца нет
    //  Color                 доступен только для чтения и по соглашению столбца нет
    //  IsFree                вычисляемое свойство, столбца нет
    //  Mark                  является полем, столбца нет.
    //  BlinkCount            закрытое свойство, столбца нет.
    //
    // ПРЕДСКАЗАНИЕ (4) в каком из трёх уверенность ниже всего? Номером:3
    //
    private static void Task1()
    {
        Console.WriteLine("--- Задача 1 ---");
        using var sql = new SqlConsole();
        using var db = new Task1Context(Options<Task1Context>(sql));
        Console.WriteLine(db.Database.GenerateCreateScript());
    }

    // ── ЗАДАЧА 2: Fluent API в IEntityTypeConfiguration ──────────────────
    //
    // Те же классы, но к Panel применена PanelConfiguration (в конце файла).
    // Led не настраивается, его в этом контексте нет.
    //
    // ПРЕДСКАЗАНИЕ (1) таблица для Panel — имя и столбцы с NULL / NOT NULL,
    //   и что изменилось в строке ключа по сравнению с задачей 1:
    //
    // Название таблицы: Panels ПОПРАВКА. Задается в builder.ToTable("IndicationPanels"); PanelConfiguration. Я забыл просто про этот параметр, что нужно поменять у себя в описании.
    //  "Id"                NOT NULL PRIMARY KEY тут не будет AUTOINCREMENT, так как используется ValueGeneratedNever() в конфигурации
    //  "Name"              NOT NULL
    //  "Comment"           NOT NULL тут будет NOT NULL, так как используется IsRequired() в конфигурации
    //  "SerialNumber"      столбца не будет, так как используется Ignore() в конфигурации
    //  "CanLineAddress"    NOT NULL
    //  "Leds"              столбца нет
    //  "LedCount"          столбца нет
    //
    // ПРЕДСКАЗАНИЕ (2) где в напечатанном CREATE TABLE будет видно
    //   HasMaxLength(20)?
    // Из того что я прочитал дополнительно, в конспекте об этом толком не написано, будет ограничение или нет, решает конкретная база, например SQLite или SQLServer
    // Поправка. Нигде.
    //
    private static void Task2()
    {
        Console.WriteLine("--- Задача 2 ---");
        using var sql = new SqlConsole();
        using var db = new Task2Context(Options<Task2Context>(sql));
        Console.WriteLine(db.Database.GenerateCreateScript());
    }

    // ── ЗАДАЧА 3 (ПРОВОКАЦИОННАЯ): кто проверяет правила ─────────────────
    //
    // Модель из задачи 2: ниже тоже создаётся Task2Context, а он в
    // OnModelCreating применяет PanelConfiguration. Настройка привязана к
    // контексту, а не к задаче. Таблицу создаём и пишем в неё три панели —
    // каждую отдельным SaveChanges. Для каждой предскажи: сохранится или
    // будет исключение; если исключение — на каком вызове (Add или
    // SaveChanges) и кто его поднял: EF Core или сама база SQLite.
    //
    // ПРЕДСКАЗАНИЕ (1) панель с именем из 31 символа: Сохранится.
    //
    // ПРЕДСКАЗАНИЕ (2) панель с Comment = null: Не сохранится, будет исключение на вызове SaveChanges, поднимет его EF Core.
    // Так как указано в конфигурации: builder.Property(x => x.Comment).IsRequired();
    // Поправка: Поднимет исключение SQLite
    //
    // ПРЕДСКАЗАНИЕ (3) что покажет SELECT в конце — какие строки и какие
    //   числа в length(Name):
    // SELECT Id, Name, length(Name), Comment FROM IndicationPanels
    // 1    ПИ-1 корпус 2 лестница Б этаж 3     31              длинное имя
    // 3    ПИ-3                                4               обычная
    //
    // Шаг 2 — контекст NoKeyContext: у класса Sensor нет свойства Id.
    //
    // ПРЕДСКАЗАНИЕ (4) какие из строк «создан», «скрипт», «конец» напечатает
    //   блок с NoKeyContext, и что будет вместо остальных: Напечатает «создан», «скрипт», «конец». Исключений не будет.
    //   Поправка после запуска. Будет исключение на db.Database.GenerateCreateScript(). В итоге напечатается создан, InvalidOperationException, конец.
    //   У меня были сомнение, обращение это к созданной базе или нет.
    private static void Task3()
    {
        Console.WriteLine("--- Задача 3 ---");
        using var sql = new SqlConsole();
        using (var db = new Task2Context(Options<Task2Context>(sql)))
        {
            db.Database.EnsureCreated();

            Save(db, new Panel { Id = 1, Name = "ПИ-1 корпус 2 лестница Б этаж 3", Comment = "длинное имя" });
            Save(db, new Panel { Id = 2, Name = "ПИ-2", Comment = null });
            Save(db, new Panel { Id = 3, Name = "ПИ-3", Comment = "обычная" });
        }
        sql.Show("SELECT Id, Name, length(Name), Comment FROM IndicationPanels");

        Console.WriteLine("Шаг 2: NoKeyContext");
        try
        {
            using var db = new NoKeyContext(Options<NoKeyContext>(sql));
            Console.WriteLine("создан");
            Console.WriteLine(db.Database.GenerateCreateScript());
            Console.WriteLine("скрипт");
        }
        catch (Exception e)
        {
            Console.WriteLine($"{e.GetType().Name}: {e.Message}");
        }
        Console.WriteLine("конец");
    }

    /// <summary>Добавляет панель и сохраняет; исключение печатает, а не роняет программу.</summary>
    private static void Save(Task2Context db, Panel panel)
    {
        var step = "Add";
        try
        {
            db.Panels.Add(panel);
            step = "SaveChanges";
            db.SaveChanges();
            Console.WriteLine($"Id {panel.Id}: сохранена");
        }
        catch (Exception e)
        {
            Console.WriteLine($"Id {panel.Id}: исключение на {step} — {e.GetType().Name}: {e.Message}");
            if (e.InnerException is { } inner)
                Console.WriteLine($"    внутри: {inner.GetType().Name}: {inner.Message}");
            db.Entry(panel).State = EntityState.Detached;   // убрать неудачную панель, чтобы не мешала следующей
        }
    }

    /// <summary>Настройки контекста: SQLite в памяти, та же база, что у SqlConsole.</summary>
    private static DbContextOptions<T> Options<T>(SqlConsole sql) where T : DbContext =>
        new DbContextOptionsBuilder<T>().UseSqlite(sql.Connection).Options;

    // ── Классы ────────────────────────────────────────────────────────────

    /// <summary>Панель индикации.</summary>
    public class Panel // Таблица будет называться Panels
    {
        /// <summary>Номер панели.</summary>
        public int Id { get; set; } // NOT NULL PRIMARY KEY

        /// <summary>Имя панели.</summary>
        public string Name { get; set; } = ""; // NOT NULL

        /// <summary>Комментарий проектировщика, может отсутствовать.</summary>
        public string? Comment { get; set; } // NULL

        /// <summary>Заводской номер.</summary>
        public uint SerialNumber { get; set; } // NOT NULL

        /// <summary>Адрес на линии CAN.</summary>
        public byte CanLineAddress { get; init; }  // NOT NULL

        /// <summary>Светодиоды панели.</summary>
        public List<Led> Leds { get; } = []; // -

        /// <summary>Сколько светодиодов у панели.</summary>
        public int LedCount => Leds.Count; // -
    }

    /// <summary>Светодиод панели индикации.</summary>
    public class Led // Таблица будет называться AllLeds
    {
        /// <summary>Номер светодиода в базе.</summary>
        public int Id { get; set; } // NOT NULL PRIMARY KEY

        /// <summary>Номер светодиода на панели, 0–59.</summary>
        public byte LedIndex { get; set; } // NOT NULL

        /// <summary>Зона, к которой привязан светодиод; null — свободен.</summary>
        public string? AreaName { get; set; } // NULL

        /// <summary>Яркость в процентах; null — по умолчанию.</summary>
        public double? Brightness { get; set; } // NULL

        /// <summary>Номер панели, которой принадлежит светодиод.</summary>
        public int PanelId { get; set; } // NOT NULL FOREIGN KEY

        /// <summary>Панель, которой принадлежит светодиод.</summary>
        public Panel Panel { get; set; } = null!; // -

        /// <summary>Цвет — у всех светодиодов этой модели панели одинаковый.</summary>
        public string Color { get; } = "красный"; // -

        /// <summary>Свободен ли светодиод.</summary>
        public bool IsFree => AreaName is null; // -

        /// <summary>Отметка проектировщика.</summary>
        public string Mark = ""; // -

        /// <summary>Внутренний счётчик миганий для отладки.</summary>
        private int BlinkCount { get; set; } // -
    }

    /// <summary>Датчик без свойства Id — для шага 2 задачи 3.</summary>
    public class Sensor
    {
        /// <summary>Код датчика.</summary>
        public int Code { get; set; }

        /// <summary>Имя датчика.</summary>
        public string Name { get; set; } = "";
    }

    // ── Контексты и настройка ─────────────────────────────────────────────

    /// <summary>Задача 1: только соглашения.</summary>
    public class Task1Context(DbContextOptions<Task1Context> options) : DbContext(options)
    {
        /// <summary>Панели.</summary>
        public DbSet<Panel> Panels => Set<Panel>();

        /// <summary>Светодиоды.</summary>
        public DbSet<Led> AllLeds => Set<Led>();
    }

    /// <summary>Задачи 2 и 3: Panel настроена через PanelConfiguration.</summary>
    public class Task2Context(DbContextOptions<Task2Context> options) : DbContext(options)
    {
        /// <summary>Панели.</summary>
        public DbSet<Panel> Panels => Set<Panel>();

        /// <inheritdoc/>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new PanelConfiguration());
        }
    }

    /// <summary>Настройка таблицы панелей — как IndicationPanelConfiguration на работе.</summary>
    internal sealed class PanelConfiguration : IEntityTypeConfiguration<Panel>
    {
        /// <inheritdoc/>
        public void Configure(EntityTypeBuilder<Panel> builder)
        {
            builder.ToTable("IndicationPanels");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedNever();
            builder.Property(x => x.Name).IsRequired().HasMaxLength(20);
            builder.Property(x => x.Comment).IsRequired();
            builder.Ignore(x => x.SerialNumber);
            builder.Ignore(x => x.Leds);
        }
    }

    /// <summary>Шаг 2 задачи 3: сущность без ключа.</summary>
    public class NoKeyContext(DbContextOptions<NoKeyContext> options) : DbContext(options)
    {
        /// <summary>Датчики.</summary>
        public DbSet<Sensor> Sensors => Set<Sensor>();
    }
}
