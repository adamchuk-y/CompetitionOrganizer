using MyFirstApp.Interfaces;
using MyFirstApp.Models;
namespace MyFirstApp.Services;

public class TimedSystem : ICompetition
{
     public Dictionary<string, List<Athlete>> FormCategoriesList(List<Athlete> allAthletes)
        {
            Dictionary<string, List<Athlete>> athleteDictionary = new Dictionary<string, List<Athlete>>();
            
            athleteDictionary.Add("Жінки (Юніори до 18 років)", new List<Athlete>());
            athleteDictionary.Add("Жінки (Дорослі 18+ років)", new List<Athlete>());
            
            athleteDictionary.Add("Чоловіки (Юніори до 18 років)", new List<Athlete>());
            athleteDictionary.Add("Чоловіки (Дорослі 18+ років)", new List<Athlete>());

            //за віком
            foreach (Athlete person in allAthletes)
            {
                if (person is Runner runner)
                {
                    if (runner.Sex == "Жінки" || runner.Sex == "Жінка")
                    {
                        if (runner.Age < 18) athleteDictionary["Жінки (Юніори до 18 років)"].Add(runner);
                        else athleteDictionary["Жінки (Дорослі 18+ років)"].Add(runner);
                    }
                    else if (runner.Sex == "Чоловіки" || runner.Sex == "Чоловік")
                    {
                        if (runner.Age < 18) athleteDictionary["Чоловіки (Юніори до 18 років)"].Add(runner);
                        else athleteDictionary["Чоловіки (Дорослі 18+ років)"].Add(runner);
                    }
                }
            }
            
            return athleteDictionary;
        }
        public List<string> OrganizeCompetition(Dictionary<string, List<Athlete>> categories)
        {
            List<string> competitionInfo = new List<string>();
            foreach (var entry in categories)
            {
                string categoryName = entry.Key;
                List<Athlete> runnersInCategory = entry.Value;

                if (runnersInCategory.Count == 0) continue; 

                competitionInfo.Add("\nРезультати забігу: " + categoryName);
        
                runnersInCategory.Sort((a, b) => b.Rate.CompareTo(a.Rate));
                
                int place = 1;
                
                foreach (Athlete athlete in runnersInCategory)
                {
                    if (athlete is Runner runner)
                    {
                        competitionInfo.Add($"{place} місце: {runner.Surname} {runner.Name} - Час: {runner.BestTimeSeconds} сек");
                        place++;
                    }
                }
            }
            return competitionInfo;
        }
}