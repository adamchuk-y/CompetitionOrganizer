using MyFirstApp.Models;
using MyFirstApp.Services;
namespace MyFirstApp.Interfaces;

public interface IAthleteRepository
{
   void Add(Athlete athlete);
   bool Delete(string name, string surname);
   Athlete GetAthlete(string name, string surname);
   List<Athlete> GetAll();
   AthletesMemento SaveState();
   void LoadState(AthletesMemento memento);
   void SetAll(List<Athlete> athletes);
}