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