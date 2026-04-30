using MyFirstApp.Models;
namespace MyFirstApp.Interfaces;

public interface ICompetition
{
    Dictionary<string, List<Athlete>> FormCategoriesList(List<Athlete> allAthletes);
    List<string> OrganizeCompetition(Dictionary<string, List<Athlete>> categories);
}