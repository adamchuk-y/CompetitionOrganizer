using MyFirstApp.Models;
namespace MyFirstApp.Builders;

class RunnerBuilder : AthleteBuilder
{
    private float BestTime;
    public void SetBestTime(float best_time)
    {
        BestTime = best_time;
    }
    public override Athlete Build()
    {
        return new Runner(Name, Surname, Sex, Age, BestTime);
    }
}