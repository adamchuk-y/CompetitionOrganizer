namespace MyFirstApp.Builders;
using MyFirstApp.Models;

public abstract class AthleteBuilder
{
    protected string Name;
    protected string Surname;
    protected string Sex;
    protected int Age;
    public void SetName(string name)
    {
        Name = name;
    }
    public void SetSurname(string surname)
    {
        Surname = surname;
    }
    public void SetSex(string sex)
    {
        Sex = sex;
    }
    public void SetAge(int age)
    {
        Age = age;
    }
    public abstract Athlete Build();
}