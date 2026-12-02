using System.Reflection;

namespace Basics.Checkpoints;

// 🔁 РАЗБОР ОЧЕРЕДИ ПОВТОРЕНИЯ №3
//
// Не новая тема. Одиннадцать фактов из очереди, у которых подошёл срок
// контрольного повтора (последний раз пройдены успешно в сентябре и
// октябре). Собраны по группам механизмов, шесть задач.
//
// В конспекты не подглядывать. Список тем в PROGRESS смотреть можно.
//
// Формат как раньше: впиши ПРЕДСКАЗАНИЕ, потом запускай. Где строки
// закомментированы — раскомментируй ПО ОДНОЙ, посмотри, верни комментарий.
// Не совпало — не переписывай предсказание, допиши ниже ПОПРАВКУ.
//
// Задачи можно сдавать по одной, как в 12.4.
//
// Запуск:  dotnet run --project Basics -- Q3

public static class QueueReview3
{
    public static void Run()
    {
        Task1();
        Task2();
        Task3();
        Task4();
        Task5();
        Task6();
    }

    // ── ЗАДАЧА 1: копия, ссылка, коробка ──────────────────────────────────
    //
    // Sensor — класс, Reading — структура. Замер считает байты в КУЧЕ.
    //
    // ПРЕДСКАЗАНИЕ (1) 100 000 раз  object o = sensor;  (sensor — один и
    //   тот же, уже созданный объект класса) — сколько байт в куче? Почему?
    //   Сколько точно байт я не знаю, но относительно мало, так как в "o" каждый раз присваеивается просто ссылка на экземпляр.
    //
    // ПРЕДСКАЗАНИЕ (2) 100 000 раз  object o = reading;  (reading — одна и
    //   та же структура) — сколько байт в куче, порядок? Почему иначе, чем (1)?
    //   Сколько точно байт я не знаю, но относительно класса sensor, много, так как в "o" каждый раз создается коробка (boxing) структуры Reading, которая хранится в куче.
    //   
    //
    // Класс Station ниже: поле _log — readonly, тип List<string>.
    //
    // ПРЕДСКАЗАНИЕ (3) метод Add — скомпилируется? Почему?
    // Потому что readonly не дает создать и присвоить новый экземпляр, а добавлять в существующую коллекцию можно.
    // ПРЕДСКАЗАНИЕ (4) строка Б в методе Reset (закомментирована) —
    //   скомпилируется? Почему? Потому что readonly не позволяет присвоить новое значение полю _log, поэтому попытка создать новый List<string> и присвоить его полю _log вызовет ошибку компиляции.
    //
    // Метод Average ниже принимает структуру Big (64 байта) с модификатором in.
    //
    // ПРЕДСКАЗАНИЕ (5) зачем здесь in — что он даёт по сравнению с
    //   обычным параметром Big b? он позволяет передавать структуру по ссылке, что экономит память и время на копирование, особенно для больших структур.
    // ПРЕДСКАЗАНИЕ (6) строка В в Average (закомментирована) —
    //   скомпилируется? Почему? Нет, не скомпилируется, потому что параметр b объявлен с модификатором in, что означает, что он является только для чтения. Попытка изменить его значение внутри метода вызовет ошибку компиляции.
    //
    private static void Task1()
    {
        Console.WriteLine("--- Задача 1: копия, ссылка, коробка ---");

        const int N = 100_000;
        var sensor = new Sensor { Value = 1 };
        var reading = new Reading { Value = 1 };
        object sink = null!;

        var a0 = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < N; i++) { object o = sensor; sink = o; }
        var a1 = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < N; i++) { object o = reading; sink = o; }
        var a2 = GC.GetAllocatedBytesForCurrentThread();

        Console.WriteLine($"(1) {N} раз object o = sensor  : {a1 - a0,10} байт");
        Console.WriteLine($"(2) {N} раз object o = reading : {a2 - a1,10} байт");
        Console.WriteLine($"    (sink = {sink.GetType().Name} — чтобы оптимизатор не выбросил)");

        var station = new Station();
        station.Add("пуск");
        station.Add("стоп");
        Console.WriteLine($"(3) в журнале станции: {station.Count} записи");

        var big = new Big { A = 1, B = 2, C = 3, D = 4, E = 5, F = 6, G = 7, H = 8 };
        Console.WriteLine($"(5) среднее = {Average(in big)}");
    }

    private class Sensor
    {
        public int Value;
    }

    private struct Reading
    {
        public int Value;
    }

    private class Station
    {
        private readonly List<string> _log = new();

        public int Count => _log.Count;

        public void Add(string entry) => _log.Add(entry);

        public void Reset()
        {
            //_log = new List<string>();      // Б
        }
    }

    private struct Big
    {
        public double A, B, C, D, E, F, G, H;
    }

    private static double Average(in Big b)
    {
        //b.A = 0;                            // В
        return (b.A + b.B + b.C + b.D + b.E + b.F + b.G + b.H) / 8;
    }

    // ── ЗАДАЧА 2: ref и out — кто что обязан ──────────────────────────────
    //
    // Четыре метода в классе RefOut ниже, все закомментированы (Г, Д, Е, Ж),
    // и вызов З в Task2. Для проверки З раскомментируй вместе с ней и Г:
    // З вызывает метод из строки Г.
    //
    // ПРЕДСКАЗАНИЕ (1) какие из Г, Д, Е, Ж, З НЕ скомпилируются? Буквами. Г, E, Ж, З
    // ПОПРАВКА: Г компилируется, добавил в список случайно вместе с З, так как проверялось вместе.
    //
    // ПРЕДСКАЗАНИЕ (2) сформулируй ОДНО правило, из которого следуют все
    //   пять ответов. Не «ref — туда и обратно, out — только обратно»:
    //   правило должно объяснять, почему Г и Е ведут себя по-разному.
    //
    //   Важо где присваивается значение параметру - в методе или в вызываемом коде.
    //   Если параметр использует ref, то значение должно быть присвоено до вызова метода,
    //   если параметр использует out, то значение должно быть присвоено на каждом пути выхода из метода до начала использования данного параметра.
    //
    private static void Task2()
    {
        Console.WriteLine("--- Задача 2: ref и out ---");
        Console.WriteLine("    (проверка — компилятором: раскомментируй по одной)");

        //int n;
        //RefOut.Twice(ref n);                // З
                        
    }

    private static class RefOut
    {
        //public static void Twice(ref int x) { x = x * 2; }                       // Г
        //public static void Show(ref int x) { }                                   // Д
        //public static void Print(out int x) { Console.WriteLine(x); x = 1; }     // Е
        //public static void Forget(out int x) { }                                 // Ж

    }
    // ── ЗАДАЧА 3: что делает [Flags] ──────────────────────────────────────
    //
    // Два одинаковых перечисления: Access — без атрибута, AccessF — с [Flags].
    //
    // ПРЕДСКАЗАНИЕ (1) Access.Read | Access.Write — скомпилируется? Что
    //   напечатает? А (int) от него? Скомпилируется, напечатает "Read, Write", (int) = 3.
    //   Без атрибута напечатается 3, потому что в Access нет именованного элемента со значением 3
    // ПРЕДСКАЗАНИЕ (2) (Access.Read | Access.Write).HasFlag(Access.Write)? true
    // ПРЕДСКАЗАНИЕ (3) AccessF.Read | AccessF.Write — что напечатает? Read, Write
    // ПРЕДСКАЗАНИЕ (4) одной фразой: что меняет [Flags], а что нет? Меняет только вывод через ToString().
    //
    private static void Task3()
        {
            Console.WriteLine("--- Задача 3: [Flags] ---");

            var a = Access.Read | Access.Write;
            Console.WriteLine($"(1) Access.Read | Access.Write = {a}, (int) = {(int)a}");
            Console.WriteLine($"(2) HasFlag(Write) = {a.HasFlag(Access.Write)}");

            var f = AccessF.Read | AccessF.Write;
            Console.WriteLine($"(3) AccessF.Read | AccessF.Write = {f}");
        }
    

        private enum Access { Read = 1, Write = 2, Execute = 4 }

        [Flags]
        private enum AccessF { Read = 1, Write = 2, Execute = 4 }

    // ── ЗАДАЧА 4: обобщения — int, Int32 и int? ───────────────────────────
    //
    // У Counter<T> статическое поле Hits.
    //
    // ПРЕДСКАЗАНИЕ (1) что напечатают Counter<int>.Hits и Counter<long>.Hits
    //   после трёх строк в Task4? Почему? Counter<int>.Hits = {Counter<int>.Hits} = 2 ( так как int псевдоним System.Int32), Counter<long>.Hits = {Counter<long>.Hits} = 1.
    //   Потому что Counter<int> и Counter<long> — это разные типы, у каждого своё статическое поле Hits.
    //
    // Строка И ниже закомментирована: Holder<int?> при ограничении
    // where T : struct.
    //
    // ПРЕДСКАЗАНИЕ (2) скомпилируется? Если нет — почему, ведь int? —
    //   значимый тип? Не скомпилируется, потому что int? (Nullable<int>) является по сути оберткой над структурой, а ограничение требует значимый тип, не допускающий null.
    //
    private static void Task4()
        {
            Console.WriteLine("--- Задача 4: int, Int32, int? ---");

            Counter<int>.Hits++;
            Counter<System.Int32>.Hits++;
            Counter<long>.Hits++;
            Console.WriteLine($"(1) Counter<int>.Hits = {Counter<int>.Hits}, Counter<long>.Hits = {Counter<long>.Hits}");

            //var h = new Holder<int?>();         // И
        }

        private static class Counter<T>
        {
            public static int Hits;
        }

#pragma warning disable 649 // поле нужно только чтобы у Holder был член типа T
        private class Holder<T> where T : struct
        {
            public T Value;
        }
#pragma warning restore 649

    // ── ЗАДАЧА 5 (ПРОВОКАЦИОННАЯ): строки и == ────────────────────────────
    //
    // a — литерал "датчик". c — собрана в рантайме из "дат" и переменной
    // suffix. Те же объекты положены в object: oa, oc.
    //
    // ПРЕДСКАЗАНИЕ (1) a == c: true
    // ПРЕДСКАЗАНИЕ (2) oa == oc: false
    // ПРЕДСКАЗАНИЕ (3) oa.Equals(oc): true
    // ПРЕДСКАЗАНИЕ (4) oa == "датчик"  (справа — снова литерал): true
    // ПРЕДСКАЗАНИЕ (5) oc == "датчик": false
    //
    // ПРЕДСКАЗАНИЕ (6) у (4) и (5) слева одинаковый тип object, справа
    //   один и тот же литерал, содержимое везде «датчик». Если результаты
    //   разошлись — почему? Назови оба механизма, которые здесь работают. В 4 ссылки совпали, так как тут сработало интернирование строк (string interning),
    //   а в 5 ссылки разные, так как c была создана в рантайме и не интернировалась.
    //   С object слева в этих выражениях == сравнивает ссылки.
    //
    private static void Task5()
        {
            Console.WriteLine("--- Задача 5: строки и == ---");

            string suffix = "чик";
            string a = "датчик";
            string c = "дат" + suffix;
            object oa = a, oc = c;

#pragma warning disable CS0252 // сравнение ссылок нарочно: ради него задача
            Console.WriteLine($"(1) a == c            -> {a == c}");
            Console.WriteLine($"(2) oa == oc          -> {oa == oc}");
            Console.WriteLine($"(3) oa.Equals(oc)     -> {oa.Equals(oc)}");
            Console.WriteLine($"(4) oa == \"датчик\"    -> {oa == "датчик"}");
            Console.WriteLine($"(5) oc == \"датчик\"    -> {oc == "датчик"}");
#pragma warning restore CS0252
        }

    // ── ЗАДАЧА 6: SetValue и ScrollViewer ─────────────────────────────────
    //
    // Часть 1. У класса Panel четыре свойства:
    //   Name    — public get, private set
    //   Address — public get, init
    //   Serial  — public get, сеттера нет
    //   Title   — вычисляемое =>
    // Через рефлексию по каждому вызывается SetValue.
    //
    // ПРЕДСКАЗАНИЕ (1) по каждому из четырёх — запишется или исключение: Serial, Title. Name с private set и Address с init записываются через SetValue.
    // ПРЕДСКАЗАНИЕ (2) правило: на что SetValue смотрит, а на что нет? Важно, если ли у свойства сеттер, а не модификатор доступа к нему. SetValue может записывать только в свойства, у которых есть сеттер (независимо от его модификатора доступа).
    //   Что из этого следует про private set и init как защиту данных?
    //
    // Часть 2 — без запуска, WPF (7.1). В ScrollViewer высотой 200 лежит
    // StackPanel с 20 кнопками высотой по 100.
    //
    // ПРЕДСКАЗАНИЕ (3) чему равны ViewportHeight, ExtentHeight и
    //   ScrollableHeight? Откуда берётся каждое число? ViewportHeight = 200, ExtentHeight = 2000, ScrollableHeight = 1800.
    //   ViewportHeight — это видимая область ScrollViewer, ExtentHeight — это общая высота содержимого (20 кнопок по 100),
    //   ScrollableHeight — это разница между ExtentHeight и ViewportHeight.
    // ПРЕДСКАЗАНИЕ (4) какую высоту получает StackPanel от ScrollViewer,
    //   200 или 2000? Почему именно так — что сломалось бы при другом ответе? 200, так как StackPanel в ScrollViewer не ограничивает свою высоту,
    //   и ScrollViewer предоставляет только видимую область (ViewportHeight) для прокрутки.
    //
    private static void Task6()
        {
            Console.WriteLine("--- Задача 6: SetValue ---");

            var panel = new Panel();
            foreach (var name in new[] { "Name", "Address", "Serial", "Title" })
            {
                var p = typeof(Panel).GetProperty(name)!;
                try
                {
                    p.SetValue(panel, "изменено");
                    Console.WriteLine($"  {name,-8} -> записалось, теперь: {p.GetValue(panel)}");
                }
                catch (Exception e)
                {
                    Console.WriteLine($"  {name,-8} -> {e.GetType().Name}");
                }
            }
            Console.WriteLine("    (часть 2 — без запуска, ответ проверим по 7.1)");
        }

        private class Panel
        {
            public string Name { get; private set; } = "ПИ-1";
            public string Address { get; init; } = "CAN 1";
            public string Serial { get; } = "000123";
            public string Title => $"{Name} ({Address})";
        }
}
