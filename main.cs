class Program
{
    static void Main()
    {
        DateTime date = DateTime.Today;

        Edition first = new Edition("Наука и жизнь", date, 15000);
        Edition second = new Edition("Наука и жизнь", date, 15000);

        Console.WriteLine($"Ссылки совпадают: {ReferenceEquals(first, second)}");
        Console.WriteLine($"Данные совпадают: {first.Equals(second)}");
        Console.WriteLine($"Проверка ==: {first == second}");
        Console.WriteLine($"Проверка !=: {first != second}");
        Console.WriteLine($"Хеш-коды: {first.GetHashCode()} и {second.GetHashCode()}");

        try
        {
            first.Tirage = -10;
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
        }

        Magazine magazine = new Magazine("Наука и жизнь", Frequency.Monthly, date, 15000);

        Console.WriteLine("\nКраткая информация о журнале:");
        Console.WriteLine(magazine.ToShortString());

        Console.WriteLine($"Еженедельно: {magazine[Frequency.Weekly]}");
        Console.WriteLine($"Ежемесячно: {magazine[Frequency.Monthly]}");
        Console.WriteLine($"Ежегодно: {magazine[Frequency.Yearly]}");

        Person ivan = new Person("Иван", "Иванов", new DateTime(2000, 5, 15));
        Person anna = new Person("Анна", "Петрова", new DateTime(1999, 3, 10));
        Person olga = new Person("Ольга", "Соколова", new DateTime(1995, 4, 12));

        magazine.Mname = "Наука и жизнь";
        magazine.Comingout = Frequency.Weekly;
        magazine.Dateofcoming = date;
        magazine.Tirage = 15000;

        magazine.Editors = new ArrayList { ivan };
        magazine.AddEditors(olga);

        Article article = new Article(ivan, "Космос", 4.5);

        magazine.Statelist = new ArrayList
        {
            article,
            new Article(anna, "Программирование", 4.8)
        };

        Console.WriteLine("\nЖурнал до добавления статей:");
        Console.WriteLine(magazine.ToString());

        magazine.AddArticles(
            new Article(ivan, "Новые технологии в космосе", 5.0),
            new Article(anna, "Новые технологии в медицине", 4.7)
        );

        Console.WriteLine("\nПосле добавления статей:");
        Console.WriteLine(magazine.ToString());
        Console.WriteLine($"Средний рейтинг: {magazine.Srating:F2}");
        Console.WriteLine($"Данные издания: {magazine.Edition}");

        Magazine copy = (Magazine)magazine.DeepCopy();

        magazine.Tirage = 20000;
        article.StateName = "Космос и планеты";
        ivan.Surname = "Орлов";

        Console.WriteLine("\nКопия журнала:");
        Console.WriteLine(copy.ToString());

        Console.WriteLine("\nИзменённый оригинал:");
        Console.WriteLine(magazine.ToString());

        Console.WriteLine("\nСтатьи с рейтингом выше 4,7:");

        foreach (Article item in magazine.GetArticles(4.7))
        {
            Console.WriteLine(item);
        }

        Console.WriteLine("\nСтатьи со словами «Новые технологии»:");

        foreach (Article item in magazine.GetArticles("Новые технологии"))
        {
            Console.WriteLine(item);
        }

        Console.WriteLine("\nСтатьи авторов, которые не входят в редакцию:");

        foreach (Article item in magazine)
        {
            Console.WriteLine(item);
        }

        Console.WriteLine("\nСтатьи редакторов:");

        foreach (Article item in magazine.EditorArticles())
        {
            Console.WriteLine(item);
        }

        Console.WriteLine("\nРедакторы без статей:");

        foreach (Person editor in magazine.EditorsWithoutArticles())
        {
            Console.WriteLine(editor);
        }

        int nrow, ncolumn;

        while (true)
        {
            Console.WriteLine("\nВведите число строк и столбцов через пробел, запятую или точку с запятой:");

            var input = Console.ReadLine();

            if (input == null)
            {
                return;
            }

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

            Console.WriteLine("Введите два положительных целых числа.");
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

        var timer = new System.Diagnostics.Stopwatch();

        timer.Start();

        for (int i = 0; i < arr1.Length; i++)
        {
            arr1[i].Rating = 5;
        }

        timer.Stop();

        double time1 = timer.Elapsed.TotalMilliseconds;

        timer.Restart();

        for (int i = 0; i < nrow; i++)
        {
            for (int j = 0; j < ncolumn; j++)
            {
                arr2[i, j].Rating = 5;
            }
        }

        timer.Stop();

        double time2 = timer.Elapsed.TotalMilliseconds;

        timer.Restart();

        for (int i = 0; i < nrow; i++)
        {
            for (int j = 0; j < ncolumn; j++)
            {
                arr3[i][j].Rating = 5;
            }
        }

        timer.Stop();

        double time3 = timer.Elapsed.TotalMilliseconds;

        Console.WriteLine($"\nСтрок: {nrow}, столбцов: {ncolumn}");
        Console.WriteLine($"Элементов в каждом массиве: {arr1.Length}");
        Console.WriteLine($"Одномерный массив: {time1:F4} мс");
        Console.WriteLine($"Прямоугольный массив: {time2:F4} мс");
        Console.WriteLine($"Ступенчатый массив: {time3:F4} мс");
    }
}
