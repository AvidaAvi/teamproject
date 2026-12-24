using System;

enum Frequency
{
    Weekly,
    Monthly,
    Yearly,
    nofreaq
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
    private Person autor;
    private string stateName;
    private double rating;

    public Person Autor
    {
        get => autor;
        set => autor = value ?? throw new ArgumentNullException(nameof(value));
    }

    public string StateName
    {
        get => stateName;
        set => stateName = value ?? throw new ArgumentNullException(nameof(value));
    }

    public double Rating
    {
        get => rating;
        set => rating = value;
    }

    public Article(Person Autor, string StateName, double Rating)
    {
        autor = Autor;
        stateName = StateName;
        rating = Rating;
        
    }
    public Article()
    {
        autor = new Person();
        stateName = "Пусто";
        rating = 0.0;
    }

    public override string ToString()
    {
        return $"автор:{autor},имя статьи:{stateName},Рэйтинг:{rating}";
    }
}

class Magazine
{
    private string mname;
    private Frequency comingout;
    private DateTime dateofcoming;
    private int tirage;
    private Article[] statelist;
    public bool this[Frequency index]
    {
        get
        {
            return comingout == index;
        }
    }

    public double Srating
    {
        get
        {
            var counter = 0.0;
            var sumrating = 0.0;
            foreach (var item in statelist)
            {
                counter += 1;
                sumrating+= item.Rating;
            }

            sumrating /= counter;
            return sumrating;
        }
    }
    public string Mname
    {
        get => mname;
        set => mname = value ?? throw new ArgumentNullException(nameof(value));
    }

    public Frequency Comingout
    {
        get => comingout;
        set => comingout = value;
    }

    public DateTime Dateofcoming
    {
        get => dateofcoming;
        set => dateofcoming = value;
    }

    public int Tirage
    {
        get => tirage;
        set => tirage = value;
    }

    public Article[] Statelist
    {
        get => statelist;
        set => statelist = value ?? throw new ArgumentNullException(nameof(value));
    }

    public Magazine(string Mname, Frequency Comingout, DateTime Dateofcoming, int Tirage)
    {
        mname = Mname;
        comingout = Comingout;
        dateofcoming = Dateofcoming;
        tirage = Tirage;
    }
    public Magazine()
    {
        mname = "Нет имени";
        comingout = Frequency.nofreaq;
        dateofcoming = DateTime.Today;
        tirage = 0;
    }
    
}/////тест
