namespace Basics.Block2;

// ТЕМА 2.2 — Абстрактный класс против интерфейса
//
// Конспект: 2.2-AbstractVsInterface.md в этой же папке.
// Запуск:   dotnet run --project Basics -- 2.2
//
// Задача одна, типа 2, как в 2.1: требование → твоё решение → разбор
// развилок вопросом «что сломается, если требование изменится вот так».

public static class AbstractVsInterface
{
    public static void Run() => Task1();

    // ── ЗАДАЧА (ТИП 2: проектирование) ────────────────────────────────────
    //
    // ТРЕБОВАНИЕ
    //
    //   Станция из 2.1 растёт. Пультовая по-прежнему делает обход и
    //   печатает журнал смены — по строке на устройство.
    //
    //   Устройства те же три вида, строка у каждого своя:
    //     • насос              — имя и давление в барах
    //     • задвижка           — имя и состояние: открыта или закрыта
    //     • датчик температуры — имя и температура в градусах
    //   Имя задаётся при установке и больше не меняется.
    //
    //   Новое — ТРЕВОГИ. После журнала пультовая печатает список всего,
    //   что сейчас в тревоге:
    //     • насос              — давление выше 10 бар
    //     • датчик температуры — температура выше 90 градусов
    //     • дверь щита управления — дверь открыта
    //   Задвижка тревог не поднимает.
    //
    //   Дверь щита — НЕ наш класс. Её поставляет производитель щитов, класс
    //   VendorCabinetDoor внизу файла. Менять код поставщика нельзя. Чтобы
    //   добавить к двери что-то своё, поставщик предлагает наследоваться от
    //   VendorCabinetDoor — так и делай. В журнал смены дверь не входит,
    //   только в список тревог. В списке тревог дверь называется по
    //   артикулу (Article).
    //
    //   Состав станции для проверки:
    //     насос «Н-1» — 12 бар, насос «Н-2» — 4 бар,
    //     задвижка «З-1» — открыта,
    //     датчик «Т-1» — 95 градусов, датчик «Т-2» — 40 градусов,
    //     дверь щита с артикулом «ЩУ-2/Д» — открыта.
    //
    //   Напиши устройства, свою дверь и код пультовой, который печатает
    //   журнал и список тревог.
    //
    // ЧЕГО В ТРЕБОВАНИИ НЕТ (вынесено сознательно, не додумывай):
    //   • таймер и время: «обход» — это один вызов метода;
    //   • запись на диск, многопоточность;
    //   • обёртка вокруг двери вместо наследования — это композиция, тема 2.5;
    //   • методы интерфейса по умолчанию и структуры — устройства и дверь
    //     здесь классы;
    //   • правило «насос отвергает -1» из 2.1 сюда не переносится.
    //
    // ПОТОЛОК: порядка шести своих типов и код пультовой, около 70 строк,
    // один час. Не уложился — скажи, это дефект задачи, а не твой.
    //
    // ВОПРОСЫ РАЗРЕШЕНЫ. Заказчик здесь — я. Спрашивай: это часть работы,
    // а не признак непонимания.
    //
    // ЖУРНАЛ РЕШЕНИЙ — заполняется В МОМЕНТ ВЫБОРА, а не в конце.
    // Развилка = что выбрал + какую альтернативу отверг + почему.
    // Детектор: пишешь, не зная результата, — журнал; пишешь, уже зная, —
    // рационализация. Старые записи не переписываются: передумал — новая
    // развилка рядом. Две-три — не квота.
    //
    //   РАЗВИЛКА 1: Абстрактный класс или интерфейс для устройств?
    //     выбрал — асбстрактный класс. Реализовать метод GetDescription() в базовом классе, а в наследниках переопределять его.
    //     отверг — Интерфейс. 
    //     почему — Так как у всех устройств есть имя и метод GetDescription(), то я решил, что будет удобнее сделать абстрактный класс, что бы не писать в каждом классе реализацию метода GetDescription() и не дублировать код.
    //
    //   РАЗВИЛКА 2: Понял, что абстрактный класс не подходит.
    //     выбрал — интерфейс
    //     отверг — абстрактный класс
    //     почему — Так как код поставщика менять нельзя, сразу не учел, что нужно будет дверь наследовать от класса поставщика, а так как C# не поддерживает множественное наследование, то пришлось отказаться от абстрактного класса и сделать интерфейс. 
    //
    //   РАЗВИЛКА 3 
    //     выбрал — Сделать и абстрактный класс и интерфейс. Абстрактный класс для устройств, а интерфейс для тревог.
    //     отверг — Старый вариант
    //     почему — Так как у всех устройств есть имя и метод GetDescription(), то я решил, что будет удобнее сделать абстрактный класс, что бы не писать в каждом классе реализацию метода GetDescription() и не дублировать код.
    //     А интерфейс для тревог, чтобы иметь возможность реализовать разные типы тревог.
    //
    //   РАЗВИЛКА 4 Кто определяет, что случилась тревога: устройство или пультовая? Забыл написать при проектировании.
    //     выбрал — Решает устройство.
    //     отверг — Решает пультовая.
    //     почему — Пультовая не знает, что такое насос, задвижка или датчик температуры.
    //     Она может только опрашивать устройства и печатать журнал.
    //     А устройство знает, что у него есть параметр, который может быть в тревоге.
    //     Если появится новое устройство, то пультовая не должна знать, что у него есть параметр, который может быть в тревоге.
    //
    // Когда закончишь — скажи «готово». Изменения требования для разбора
    // уже записаны и закоммичены в файл
    // 2.2-AbstractVsInterface-РАЗБОР-не-открывать-до-готово.md — до разбора
    // его не открывай.
    //

    private static void Task1()
    {
        Console.WriteLine("--- 2.2: журнал смены и тревоги ---");

        var controlRoom = new ControlRoom();

        var pump = new Pump("Н-1") { Pressue = 12 };
        controlRoom.DeviceList.Add(pump);
        controlRoom.AlarmList?.Add(pump);

        var pump2 = new Pump("Н-2") { Pressue = 4 };
        controlRoom.DeviceList.Add(pump2);
        controlRoom.AlarmList?.Add(pump2);

        var gate = new GateValve("З-1") { Gate = true };
        controlRoom.DeviceList.Add(gate);

        var temperatureSensor = new TemperatureSensor("Т-1") { Temperature = 95 };
        controlRoom.DeviceList.Add(temperatureSensor);
        controlRoom.AlarmList?.Add(temperatureSensor);

        var temperatureSensor2 = new TemperatureSensor("Т-2") { Temperature = 40 };
        controlRoom.DeviceList.Add(temperatureSensor2);
        controlRoom.AlarmList?.Add(temperatureSensor2);

        var door = new Door("ЩУ-2/Д") { IsOpen = true };
        controlRoom.AlarmList?.Add(door);

        controlRoom.PrintDeviceJournalLog();
        controlRoom.PrintAlarmJournalLog();
    }

    /// <summary>
    /// Пультовая.
    /// </summary>
    public class ControlRoom
    {
        public List<Device> DeviceList { get; set; } = [];

        public List<IAlarm> AlarmList { get; set; } = [];

        public void PrintDeviceJournalLog()
        {
            foreach (var item in DeviceList)
                Console.WriteLine(item.GetDescription());
        }

        public void PrintAlarmJournalLog()
        {
            foreach (var item in AlarmList)
            {
                if(item.IsAlarm)
                    Console.WriteLine(item.AlarmStateDescription());
            }
        }
    }

    /// <summary>
    /// Абстрактный класс устройства.
    /// У каждого устройства есть имя и метод, который возвращает строку с описанием текущего состояния.
    /// </summary>
    /// <param name="name"> Название устройства </param>
    public abstract class Device(string name)
    {
        public string Name { get; } = name;

        public abstract string GetStateDescription();

        public string GetDescription() => $"{Name}: {GetStateDescription()}";
    }

    public interface IAlarm
    {
        public bool IsAlarm { get; }
        public string AlarmStateDescription();
    }

    /// <summary>
    /// Насос.
    /// </summary>
    /// <param name="name">Название насоса</param>
    public class Pump(string name) : Device(name), IAlarm
    {
        private double _pressue;

        public bool IsAlarm => Pressue > 10;

        public double Pressue
        {
            get => _pressue;
            set => _pressue = value < 0 ? _pressue : value;
        }
        private string _unitsOfMeasurement = "Бар";

        public string AlarmStateDescription() => IsAlarm? $"{Name}: давление выше 10 {_unitsOfMeasurement}" : $"{Name}: давление в норме";

        public override string GetStateDescription() => $"{Pressue} {_unitsOfMeasurement}";
    }

    /// <summary>
    /// Задвижка.
    /// </summary>
    public class GateValve(string name) : Device(name)
    {
        public bool Gate { get; set; }

        private string StateGate => Gate ? "Открыта" : "Закрыта";

        public override string GetStateDescription() => $"{StateGate}";
    }

    /// <summary>
    /// Датчик температуры.
    /// </summary>
    /// <param name="name"> Название датчика</param>
    public class TemperatureSensor(string name) : Device(name), IAlarm
    {
        private string _unitsOfMeasurement = "С";

        public int Temperature { get; set; }

        public bool IsAlarm => Temperature > 90;

        public string AlarmStateDescription() => IsAlarm ? $"{Name}: температура выше 90 {_unitsOfMeasurement}" : $"{Name}: температура в норме";

        public override string GetStateDescription() => $"{Temperature} {_unitsOfMeasurement}";
    }

    /// <summary>
    /// Represents a vendor cabinet door.
    /// </summary>
    /// <param name="article">The article identifier for the door.</param>
    public class Door(string article) : VendorCabinetDoor(article), IAlarm
    {
        public string Name { get; } = article;

        public bool IsAlarm => IsOpen;

        public string AlarmStateDescription() => IsAlarm ? $"{Name}: Дверь открыта" : $"{Name}: Дверь закрыта";
    }
}

// ── КОД ПОСТАВЩИКА ЩИТОВ: менять нельзя ─────────────────────────────────

/// <summary>Деталь щита управления из библиотеки поставщика.</summary>
public class VendorCabinetPart
{
    /// <summary>Артикул детали по каталогу поставщика.</summary>
    public string Article { get; }

    public VendorCabinetPart(string article) => Article = article;
}

/// <summary>Дверь щита управления из библиотеки поставщика.</summary>
public class VendorCabinetDoor : VendorCabinetPart
{
    /// <summary>Открыта ли дверь; значение выставляет концевой выключатель.</summary>
    public bool IsOpen { get; set; }

    public VendorCabinetDoor(string article) : base(article) { }
}
