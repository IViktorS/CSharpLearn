using Microsoft.EntityFrameworkCore;

namespace Basics.Block12;

public static class TablePerHierarchy
{
    // Запуск из корня: dotnet run --project Basics -- 12.8
    // Каждый запуск создаёт новую базу SQLite в памяти.
    // Блоки «Схема», «Строки», «Все устройства» и «Только насосы»
    // появляются в терминале после запуска, в этом порядке.
    //
    // Задача 1. Как EF разложит иерархию по таблицам?
    // Открой классы Device, Pump и Valve внизу файла. Запиши ответы до запуска.
    //
    // 1.1. Сколько таблиц для этих типов появится?
    // 1.2. Как будет называться столбец, по которому EF различит типы?
    // 1.3. Какие значения будут в этом столбце у насоса и задвижки?
    //
    // Проверь 1.1 и 1.2 в «Схеме», а 1.3 — в блоке «Строки».
    // ПРЕДСКАЗАНИЕ: Получится 1 таблица Devices. EF отличит строку насоса от строки задвижки по данным из созданного столбца Discriminator
    // в котором хранятся типы каждой строки.
    //
    // Задача 2. Где появится NULL и какие объекты вернёт EF?
    // У Pump.PressureBar тип int. Запиши ответы до запуска.
    //
    // 2.1. Будет ли у PressureBar пометка NOT NULL в CREATE TABLE?
    // 2.2. Что будет в столбце PressureBar у задвижки?
    // 2.3. Какие фактические типы вернёт запрос «Все устройства»?
    // 2.4. Какие фактические типы вернёт запрос «Только насосы»?
    //
    // Сверь 2.1 по «Схеме», 2.2 по «Строкам», а 2.3 и 2.4 по выводу
    // одноимённых блоков. Если ответ разошёлся, допиши ПОПРАВКУ с причиной.
    // ПРЕДСКАЗАНИЕ: NOT NULL не появится. NULL появится в столбце PressureBar у Valve, и в столбце IsOpen у Pump.
    // Строки и Все устройства вернут оба типа Pump и Valve.
    // reader.Devices.OfType<Pump>() вернёт только Pump.
    //
    // Задача 3. Самостоятельно задай обозначения типов в базе.
    // Измени OnModelCreating внутри StationContext. Оставь таблицу Devices,
    // а для различения типов используй строковый столбец DeviceKind.
    // В строке насоса должно храниться 'pump', в строке задвижки — 'valve'.
    // В разделе 3 конспекта есть аналогичный пример с другими именами.
    //
    // После запуска запиши отдельно:
    // 3.1. Имя столбца из CREATE TABLE в блоке «Схема».
    // 3.2. Обе сохранённые строки из блока «Строки».
    // 3.3. Условие WHERE из блока «Только насосы».
    // 3.4. Фактический тип объекта для каждой строки из «Все устройства».
    // РЕЗУЛЬТАТ:DeviceKind. WHERE "d"."DeviceKind" = 'pump'. Типы объектов: Pump и Valve.

    public static void Run()
    {
        using var sql = new SqlConsole();
        var options = new DbContextOptionsBuilder<StationContext>()
            .UseSqlite(sql.Connection)
            .Options;

        using (var writer = new StationContext(options))
        {
            Console.WriteLine("=== Схема ===");
            Console.WriteLine(writer.Database.GenerateCreateScript());
            writer.Database.EnsureCreated();
            writer.Devices.AddRange(
                new Pump { Id = 1, Name = "Н-1", PressureBar = 12 },
                new Valve { Id = 2, Name = "З-1", IsOpen = true });
            writer.SaveChanges();
        }

        Console.WriteLine("=== Строки ===");
        sql.Show("SELECT * FROM Devices ORDER BY Id");

        using var reader = new StationContext(options);
        Console.WriteLine("=== Все устройства ===");
        foreach (var device in reader.Devices.OrderBy(device => device.Id))
            Console.WriteLine($"{device.GetType().Name} | {device.Describe()}");

        Console.WriteLine("=== Только насосы ===");
        var pumps = reader.Devices.OfType<Pump>().OrderBy(pump => pump.Id);
        Console.WriteLine(pumps.ToQueryString());
        foreach (var pump in pumps)
            Console.WriteLine($"{pump.GetType().Name} | {pump.Describe()}");
    }

    private sealed class StationContext(DbContextOptions<StationContext> options)
        : DbContext(options)
    {
        public DbSet<Device> Devices => Set<Device>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Device>()
                .HasDiscriminator<string>("DeviceKind")
                .HasValue<Pump>("pump")
                .HasValue<Valve>("valve");
        }
    }

    private abstract class Device
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";

        public abstract string Describe();
    }

    private sealed class Pump : Device
    {
        public int PressureBar { get; set; }

        public override string Describe() => $"{Name}: {PressureBar} бар";
    }

    private sealed class Valve : Device
    {
        public bool IsOpen { get; set; }

        public override string Describe() => $"{Name}: {(IsOpen ? "открыта" : "закрыта")}";
    }
}
