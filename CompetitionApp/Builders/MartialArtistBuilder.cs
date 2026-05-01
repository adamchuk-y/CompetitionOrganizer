using MyFirstApp.Models;
namespace MyFirstApp.Builders;

class MartialArtistBuilder : AthleteBuilder
{
    private float Weight;
    private int Wins;
    private int Rank;
    public void SetWeight(float weight)
    {
        Weight = weight;
    }
    public void SetWins(int wins)
    {
        Wins = wins;
    }
    public void SetRank(int rank)
    {
        Rank = rank;
    }
    public override Athlete Build()
    {
        return new MartialArtist(Name, Surname, Sex, Age, Weight, Wins, Rank);
    }
}