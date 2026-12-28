using System;
using System.Collections;

enum Frequency
{
    Weekly,
    Monthly,
    Yearly,
    nofreaq
}

public interface IRateAndCopy
{
    double Rating { get; }
    object DeepCopy();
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
    private string _Name = "";
    private string _Surname = "";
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

    public override bool Equals(object? obj)
    {
        if (obj is not Person person)
        {
            return false;
        }
        return _Name == person.Name && _Surname == person.Surname && _BirthDate == person.BirthDate;
    }

    public static bool operator ==(Person? first, Person? second)
    {
        return object.Equals(first, second);
    }

    public static bool operator !=(Person? first, Person? second)
    {
        return !(first == second);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(_Name, _Surname, _BirthDate);
    }

    public virtual object DeepCopy()
    {
        return new Person(_Name, _Surname, _BirthDate);
    }

    public override string ToString()
    {
        return $"Имя: {_Name}, фамилия: {_Surname}, дата рождения: {_BirthDate:d}";
    }

    public virtual string ToShortString()
    {
        return $"{_Name},{_Surname}";
    }
}

public class Article : IRateAndCopy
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

    public virtual object DeepCopy()
    {
        return new Article((Person)autor.DeepCopy(), stateName, rating);
    }

    public override string ToString()
    {
        return $"Автор: {autor}, название статьи: {stateName}, рейтинг: {rating}";
    }
}

public class Edition
{
    protected string mname = "";
    protected DateTime dateofcoming;
    protected int tirage;

    public Edition(string Mname, DateTime Dateofcoming, int Tirage)
    {
        this.Mname = Mname;
        dateofcoming = Dateofcoming;
        this.Tirage = Tirage;
    }

    public Edition() : this("Нет имени", DateTime.Today, 0)
    {
    }

    public string Mname
    {
        get => mname;
        set => mname = value ?? throw new ArgumentNullException(nameof(value));
    }

    public DateTime Dateofcoming
    {
        get => dateofcoming;
        set => dateofcoming = value;
    }

    public int Tirage
    {
        get => tirage;
        set
        {
            if (value < 0)
            {
                throw new ArgumentException("Тираж должен быть равен нулю или больше.");
            }
            tirage = value;
        }
    }

    public override bool Equals(object? obj)
    {
        if (obj is not Edition edition)
        {
            return false;
        }
        return mname == edition.Mname && dateofcoming == edition.Dateofcoming && tirage == edition.Tirage;
    }

    public static bool operator ==(Edition? first, Edition? second)
    {
        return object.Equals(first, second);
    }

    public static bool operator !=(Edition? first, Edition? second)
    {
        return !(first == second);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(mname, dateofcoming, tirage);
    }

    public virtual object DeepCopy()
    {
        return new Edition(mname, dateofcoming, tirage);
    }

    public override string ToString()
    {
        return $"Название: {mname}, дата выхода: {dateofcoming:d}, тираж: {tirage}";
    }
}

class Magazine : Edition, IRateAndCopy, IEnumerable
{
    private Frequency comingout;
    private ArrayList statelist = new ArrayList();
    private ArrayList editors = new ArrayList();

    public bool this[Frequency index]
    {
        get
        {
            return comingout == index;
        }
    }

    public double Rating
    {
        get
        {
            if (statelist.Count == 0)
            {
                return 0;
            }

            var sumrating = 0.0;
            foreach (Article item in statelist)
            {
                sumrating += item.Rating;
            }
            return sumrating / statelist.Count;
        }
    }

    public double Srating
    {
        get => Rating;
    }

    public Frequency Comingout
    {
        get => comingout;
        set => comingout = value;
    }

    public Edition Edition
    {
        get => new Edition(mname, dateofcoming, tirage);
        set
        {
            Mname = value.Mname;
            Dateofcoming = value.Dateofcoming;
            Tirage = value.Tirage;
        }
    }

    public ArrayList Statelist
    {
        get => statelist;
        set => statelist = value ?? throw new ArgumentNullException(nameof(value));
    }

    public ArrayList Editors
    {
        get => editors;
        set => editors = value ?? throw new ArgumentNullException(nameof(value));
    }

    public Magazine(string Mname, Frequency Comingout, DateTime Dateofcoming, int Tirage)
        : base(Mname, Dateofcoming, Tirage)
    {
        comingout = Comingout;
    }

    public Magazine()
    {
        comingout = Frequency.nofreaq;
    }

    public void AddArticles(params Article[] articles)
    {
        statelist.AddRange(articles);
    }

    public void AddEditors(params Person[] persons)
    {
        editors.AddRange(persons);
    }

    public override object DeepCopy()
    {
        Magazine copy = new Magazine(mname, comingout, dateofcoming, tirage);
        foreach (Person editor in editors)
        {
            copy.editors.Add(editor.DeepCopy());
        }

        foreach (Article item in statelist)
        {
            copy.statelist.Add(item.DeepCopy());
        }
        return copy;
    }

    public virtual string ToShortString()
    {
        return $"{base.ToString()}, периодичность: {comingout}, средний рейтинг: {Rating}";
    }

    public override string ToString()
    {
        string text = ToShortString() + "\nРедакторы:";
        foreach (Person editor in editors)
        {
            text += "\n" + editor;
        }

        text += "\nСтатьи:";
        foreach (Article item in statelist)
        {
            text += "\n" + item;
        }
        return text;
    }

    public IEnumerable GetArticles(double rating)
    {
        foreach (Article item in statelist)
        {
            if (item.Rating > rating)
            {
                yield return item;
            }
        }
    }

    public IEnumerable GetArticles(string name)
    {
        foreach (Article item in statelist)
        {
            if (item.StateName.Contains(name))
            {
                yield return item;
            }
        }
    }

    public IEnumerable EditorArticles()
    {
        foreach (Article item in statelist)
        {
            if (editors.Contains(item.Autor))
            {
                yield return item;
            }
        }
    }

    public IEnumerable EditorsWithoutArticles()
    {
        foreach (Person editor in editors)
        {
            bool found = false;
            foreach (Article item in statelist)
            {
                if (editor == item.Autor)
                {
                    found = true;
                    break;
                }
            }

            if (!found)
            {
                yield return editor;
            }
        }
    }

    public IEnumerator GetEnumerator()
    {
        return new MagazineEnumerator(statelist, editors);
    }
}

class MagazineEnumerator : IEnumerator
{
    private ArrayList statelist;
    private ArrayList editors;
    private int index = -1;

    public MagazineEnumerator(ArrayList statelist, ArrayList editors)
    {
        this.statelist = statelist;
        this.editors = editors;
    }

    public object Current
    {
        get
        {
            if (index < 0 || index >= statelist.Count)
            {
                throw new InvalidOperationException();
            }
            return statelist[index]!;
        }
    }

    public bool MoveNext()
    {
        while (index < statelist.Count - 1)
        {
            index++;
            Article item = (Article)Current;
            if (!editors.Contains(item.Autor))
            {
                return true;
            }
        }

        index = statelist.Count;
        return false;
    }

    public void Reset()
    {
        index = -1;
    }
}
