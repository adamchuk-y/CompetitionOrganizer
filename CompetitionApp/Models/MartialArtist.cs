using System.Net.Mail;
using MyFirstApp.Services;
namespace MyFirstApp.Models;

public class MartialArtist : Athlete
{
    public float Weight {get; set; }
    public int Wins {get; set; }
    public int Rank {get; set; }
    public MartialArtist (string name, string surname, string sex, int age, float weight, int wins, int rank) 
    : base (name, surname, sex, age)
    {
        Picture = AthleteImagesFactory.CreateMartialArtistImage();
        Weight = weight;
        Wins = wins;
        Rank = rank;
    }
    public override float Rate
    {
        get { return Wins * Coefficient(); }
    }

    protected float Coefficient()
    {
        if (Sex == "Жінки" || Sex == "Жінка")
            {
                if (Weight <= 50) return 0.5f;
                if (Weight <= 54) return 0.6f;
                if (Weight <= 59) return 0.7f;
                if (Weight <= 65) return 0.8f;
                return 0.9f; 
            }
            else 
            {
                if (Weight <= 60) return 0.5f;
                if (Weight <= 70) return 0.6f;
                if (Weight <= 80) return 0.7f;
                if (Weight <= 90) return 0.8f;
                return 0.9f; 
            }
    }
}