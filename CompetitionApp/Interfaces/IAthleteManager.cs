using MyFirstApp.Models;
using MyFirstApp.Services;

namespace MyFirstApp.Interfaces;

public interface IAthleteManager
{
    bool AddToBase(Athlete athlete);
    bool DeleteAthlete(string name, string surname); //2
    Athlete GetAthlete(string name, string surname); // 3
    Dictionary<string, List<Athlete>> GetCategories(ICompetition competitionSystem); // 4
    List<string> GetRatingTable(string sexParametr, int choice); // 5-6 Anonym Class
    List<string> RunTournament(ICompetition competitionSystem);
    List<Athlete> GetAllAthletes();
    AthletesMemento SaveState();
    void LoadState(AthletesMemento memento);
}