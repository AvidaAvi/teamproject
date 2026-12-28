using System;

enum Frequency
{
    Weekly,
    Monthly,
    Yearly
}

public class CustomNullException : Exception
{
    public CustomNullException() 
        : base("Значение не может быть null.") { }

    public CustomNullException(string message) 
        : base(message) { }

    public CustomNullException(string message, Exception innerException) 
        : base(message, innerException) { }
}

public class Person
{
    private string _Name;
    private string _Surname;
    private DateTime _BirthDate;

    public Person(string name, string sur, DateTime bd)
    {
        Name = name;
        Surname = sur;
        BirthDate = bd;
    }

    public Person()
    {
        _Name = "Александр";
        _Surname = "Иванов";
        _BirthDate = new DateTime(2000, 01, 01);
    }

    public string Name
    {
        get { return _Name; }
        set
        {
            if (value == null)
            {
                throw new CustomNullException("Имя не может быть null");
            }
            _Name = value;
        }
    }

    public string Surname
    {
        get { return _Surname; }
        set
        {
            if (value == null)
            {
                throw new CustomNullException("Фамилия не может быть null");
            }
            _Surname = value;
        }
    }

    public DateTime BirthDate
    {
        get { return _BirthDate; }
        set
        {
            if (value == default || value > DateTime.Now)
            {
                throw new ArgumentException("Некорректная дата рождения.");
            }
            _BirthDate = value;
        }
    }

    public override string ToString()
    {
        return $"Имя:{_Name},Фамилия:{_Surname}, Дата рождения{_BirthDate} ";
    }

    public virtual string ToShortString()
    {
        return $"{_Name},{_Surname}";
    }
}

public class Article
{
    
}
class Program
{
    static void Main()
    {
        Magazine magazine = new Magazine();

        Console.WriteLine(magazine.ToShortString());

        Console.WriteLine("\nПериодичность выхода журнала:");
        Console.WriteLine($"Еженедельно: {magazine[Frequency.Weekly]}");
        Console.WriteLine($"Ежемесячно: {magazine[Frequency.Monthly]}");
        Console.WriteLine($"Ежегодно: {magazine[Frequency.Yearly]}");

        magazine.Mname = "Наука и жизнь";
        magazine.Comingout = Frequency.Weekly;
        magazine.Dateofcoming = DateTime.Today;
        magazine.Tirage = 15000;

        Person author1 = new Person("Иван", "Иванов", new DateTime(2000, 5, 15));
        Person author2 = new Person("Анна", "Петрова", new DateTime(1999, 3, 10));

        magazine.Statelist = new Article[]
        {
            new Article(author1, "Космос", 4.5),
            new Article(author2, "Программирование", 4.8)
        };

        Console.WriteLine("\nИнформация о журнале:");
        Console.WriteLine(magazine.ToString());

        magazine.AddArticles(
            new Article(author1, "Искусственный интеллект", 5.0),
            new Article(author2, "Новые технологии", 4.7)
        );

        Console.WriteLine("\nПосле добавления статей:");
        Console.WriteLine(magazine.ToString());
        Console.WriteLine($"Средний рейтинг: {magazine.Srating:F2}");

        int nrow, ncolumn;

        while (true)
        {
            Console.WriteLine("\nВведите число строк и столбцов через пробел, запятую или ;");

            string input = Console.ReadLine() ?? "";
            string[] parts = input.Split(new char[] { ' ', ',', ';' },
                StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length == 2 &&
                int.TryParse(parts[0], out nrow) &&
                int.TryParse(parts[1], out ncolumn) &&
                nrow > 0 && ncolumn > 0 &&
                (long)nrow * ncolumn <= int.MaxValue)
            {
                break;
            }

            Console.WriteLine("Неверный ввод, попробуйте ещё раз.");
        }

        Article[] arr1 = new Article[nrow * ncolumn];
        Article[,] arr2 = new Article[nrow, ncolumn];
        Article[][] arr3 = new Article[nrow][];

        for (int i = 0; i < arr1.Length; i++)
        {
            arr1[i] = new Article();
        }

        for (int i = 0; i < nrow; i++)
        {
            arr3[i] = new Article[ncolumn];

            for (int j = 0; j < ncolumn; j++)
            {
                arr2[i, j] = new Article();
                arr3[i][j] = new Article();
            }
        }

        int start = Environment.TickCount;

        for (int i = 0; i < arr1.Length; i++)
        {
            arr1[i].Rating = 5;
        }

        int time1 = Environment.TickCount - start;

        start = Environment.TickCount;

        for (int i = 0; i < nrow; i++)
        {
            for (int j = 0; j < ncolumn; j++)
            {
                arr2[i, j].Rating = 5;
            }
        }

        int time2 = Environment.TickCount - start;

        start = Environment.TickCount;

        for (int i = 0; i < nrow; i++)
        {
            for (int j = 0; j < ncolumn; j++)
            {
                arr3[i][j].Rating = 5;
            }
        }

        int time3 = Environment.TickCount - start;

        Console.WriteLine($"\nСтрок: {nrow}, столбцов: {ncolumn}");
        Console.WriteLine($"Всего элементов: {arr1.Length}");
        Console.WriteLine($"Одномерный массив: {time1} мс");
        Console.WriteLine($"Прямоугольный массив: {time2} мс");
        Console.WriteLine($"Ступенчатый массив: {time3} мс");
    }
}