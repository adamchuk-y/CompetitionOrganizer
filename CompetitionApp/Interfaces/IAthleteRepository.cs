using MyFirstApp.Models;

namespace MyFirstApp.Interfaces;

public interface IAthleteRepository
{
   void Add(Athlete athlete);
   bool Delete(string name, string surname);
   Athlete GetAthlete(string name, string surname);
   List<Athlete> GetAll();
}