using System;

namespace MyComparable;

public enum Sex
{
    Unknown,
    Male,
    Female
}

public class Animal : IComparable<Animal>
{
    private string _name;
    private ushort _age;
    private Sex _sex;

    public Animal()
    {
        _name = "No name";
        _age = 0;
        _sex = Sex.Unknown;
    }

    public Animal(string name, ushort age, Sex sex)
    {
        _name = name;
        _age = age;
        _sex = sex;
    }

    public int CompareTo(Animal? other)
    {
        if (other == null) return 1;
        return _name.CompareTo(other._name);
    }

    public override bool Equals(object? obj)
    {
        if (obj == null || obj is not Animal other)
            return false;

        return _name.Equals(other._name);
    }

    public override int GetHashCode()
    {
        return _name.GetHashCode();
    }

    public override string ToString()
    {
        string sex = _sex switch
        {
            Sex.Female => "Дівчинка",
            Sex.Male => "Хлопчик",
            _ => "Не значена"
        };

        return $"{_name}\t{_age}\t{sex}";
    }
}