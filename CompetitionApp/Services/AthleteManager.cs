using System.Runtime.CompilerServices;
using MyFirstApp.Interfaces;
using MyFirstApp.Models;
using MyFirstApp.Services;
namespace MyFirstApp.Services;

public class AthleteManager : IAthleteManager
{
    private readonly IAthleteRepository _repository;

    public AthleteManager(IAthleteRepository repository)
    {
        _repository = repository;
    }
    public bool AddToBase(Athlete athlete)
    {
        if (athlete == null) return false;
        _repository.Add(athlete);
        return true;
    }
    public bool DeleteAthlete(string name, string surname) //2
    {
        return _repository.Delete(name, surname);
    }
    public Athlete GetAthlete(string name, string surname)
    {
        Athlete toUpdate = _repository.GetAthlete(name, surname);
        return toUpdate;
    }
    public Dictionary<string, List<Athlete>> GetCategories(ICompetition competitionSystem)
    {
        return competitionSystem.FormCategoriesList(_repository.GetAll());
    }
    public List<string> GetRatingTable(string sexParametr, int choice)
    {
    List<string> toReturn = new List<string>();
        if (choice == 1)
        {
       toReturn = _repository.GetAll()
        .OfType<MartialArtist>() 
        .Where(a => a.Sex == sexParametr || a.Sex == sexParametr + "и") 
        .OrderByDescending(a => a.Rate)
        .Select(a => new 
        { 
            FullName = a.Surname + " " + a.Name, 
            Info = a.Age + " років, " + a.Weight + " кг", 
            Score = "Рейтинг: " + a.Rate 
        })
        .Select(anonObj => $"{anonObj.FullName} | {anonObj.Info} | {anonObj.Score}")
        .ToList();
        }
        else
        {
        toReturn = _repository.GetAll()
        .OfType<Runner>() 
        .Where(a => a.Sex == sexParametr || a.Sex == sexParametr + "и")
        .OrderByDescending(a => a.Rate)
        .Select(a => new 
        { 
            FullName = a.Surname + " " + a.Name, 
            Info = a.Age + " років", 
            TimeInfo = a.BestTimeSeconds + " секунд",
            Score = "Рейтинг: "+ a.Rate 
        })
        .Select(anonObj => $"{anonObj.FullName} | {anonObj.Info} | {anonObj.TimeInfo} | {anonObj.Score}")
        .ToList();
        }
        return toReturn;
    }
    public List<string> RunTournament(ICompetition competitionSystem)
    {
        return competitionSystem.OrganizeCompetition(competitionSystem.FormCategoriesList(_repository.GetAll()));
    }
    public List<Athlete> GetAllAthletes() 
    {
        return _repository.GetAll().ToList(); 
    }
    public AthletesMemento SaveState()
    {
        return new AthletesMemento(_repository.GetAll().ToList());
    }

    public void LoadState(AthletesMemento memento)
    {
        _repository.SetAll(memento.GetState()); 
    }
}