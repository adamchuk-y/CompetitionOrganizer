using MyFirstApp.Interfaces;
using MyFirstApp.Models;

namespace MyFirstApp.Services;

public class SaveOfMemory : IAthleteRepository
{
    private List<Athlete> _allAthletes = new List<Athlete>();
    public void Add(Athlete athlete)
    {
        _allAthletes.Add(athlete);
    }
    public bool Delete(string name, string surname)
    {

        foreach (Athlete per in _allAthletes)
            {
                if (per.Name == name && per.Surname == surname)
                {
                    _allAthletes.Remove(per);
                    return true;
                }
            }
            return false;
    }
    public Athlete GetAthlete(string name, string surname)
    {
        foreach (Athlete per in _allAthletes)
            {
                if (per.Name == name && per.Surname == surname)
                {
                    return per; 
                }
            }
        return null;
    }
    public List<Athlete> GetAll()
    {
        return _allAthletes;
    }
    //for memento
    public AthletesMemento SaveState()
    {
        return new AthletesMemento(_allAthletes);
    }
    public void LoadState(AthletesMemento memento)
    {
        _allAthletes = memento.GetState();
    }
    public void SetAll(List<Athlete> athletes)
{
    _allAthletes = new List<Athlete>(athletes);
}
}