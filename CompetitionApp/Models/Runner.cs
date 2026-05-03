using System.Reflection;
using MyFirstApp.Services;
namespace MyFirstApp.Models;

public class Runner : Athlete
{
    public float BestTimeSeconds { get; set; } 
    public Runner (string name, string surname, string sex, int age, float bestTime)
    : base (name, surname, sex, age)
    {
        Picture = AthleteImagesFactory.CreateRunnerImage();
        BestTimeSeconds = bestTime;
    }
    public override float Rate
    {
        get { 
        if (BestTimeSeconds == 0) return 0;
        return 1000 / BestTimeSeconds;
        }
    }
}