using System.Reflection;

namespace MyFirstApp.Models;

public abstract class Athlete
{
    public string Name;
    public string Surname;
    public string Sex; 
    public int Age { get; set; }
    public Image Picture {get; protected set; }
    public abstract float Rate { get; } 
    
    public Athlete(string name, string surname, string sex, int age)
    {
        Name = name;
        Surname = surname;
        Sex = sex;
        Age = age;
    }
}