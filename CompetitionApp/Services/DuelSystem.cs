using MyFirstApp.Interfaces;
using MyFirstApp.Models;
namespace MyFirstApp.Services;

public class DuelSystem : ICompetition
{
    public Dictionary<string, List<Athlete>> FormCategoriesList(List<Athlete> allAthletes)
    {
        Dictionary<string, List<Athlete>> athleteDictionary = new Dictionary<string, List<Athlete>>();
    
        athleteDictionary.Add("Жінки до 50 кг", new List<Athlete>());
        athleteDictionary.Add("Жінки 50-54 кг", new List<Athlete>());
        athleteDictionary.Add("Жінки 54-59 кг", new List<Athlete>());
        athleteDictionary.Add("Жінки 59-65 кг", new List<Athlete>());
        athleteDictionary.Add("Жінки 65+ кг", new List<Athlete>());
        
        athleteDictionary.Add("Чоловіки до 60 кг", new List<Athlete>());
        athleteDictionary.Add("Чоловіки до 70 кг", new List<Athlete>());
        athleteDictionary.Add("Чоловіки до 80 кг", new List<Athlete>());
        athleteDictionary.Add("Чоловіки до 90 кг", new List<Athlete>());
        athleteDictionary.Add("Чоловіки 90+ кг", new List<Athlete>());
        //за вагою
        foreach(Athlete person in allAthletes)
        {
            if (person is MartialArtist fighter)
            {
                if (fighter.Sex == "Жінки" || fighter.Sex == "Жінка")
                {
                    if (fighter.Weight <= 50) athleteDictionary["Жінки до 50 кг"].Add(fighter);
                    else if (fighter.Weight <= 54) athleteDictionary["Жінки 50-54 кг"].Add(fighter);
                    else if (fighter.Weight <= 59) athleteDictionary["Жінки 54-59 кг"].Add(fighter);
                    else if (fighter.Weight <= 65) athleteDictionary["Жінки 59-65 кг"].Add(fighter);
                    else athleteDictionary["Жінки 65+ кг"].Add(fighter);
                }
                else if (fighter.Sex == "Чоловіки" || fighter.Sex == "Чоловік")
                {
                    if (fighter.Weight <= 60) athleteDictionary["Чоловіки до 60 кг"].Add(fighter); 
                    else if (fighter.Weight <= 70) athleteDictionary["Чоловіки до 70 кг"].Add(fighter);
                    else if (fighter.Weight <= 80) athleteDictionary["Чоловіки до 80 кг"].Add(fighter);
                    else if (fighter.Weight <= 90) athleteDictionary["Чоловіки до 90 кг"].Add(fighter);
                    else athleteDictionary["Чоловіки 90+ кг"].Add(fighter);
                }
            }
        }
    
    return athleteDictionary;
    }
    private class Match
        {
            public Athlete Fighter1 { get; set; }
            public Athlete Fighter2 { get; set; }

            public string GetMatchInfo(int count)
            {
                if (Fighter2 == null)
                    return "Вільний прохід першого кола: " + Fighter1.Surname + " " + Fighter1.Name;
                else
                    return "Поєдинок " + count + ": " + Fighter1.Surname + " " + Fighter1.Name + " - " + Fighter2.Surname + " " + Fighter2.Name;
            }
        }
    public List<string> OrganizeCompetition(Dictionary<string, List<Athlete>> categories)
    {
        List<string> competitonInfo = new List<string>();

        foreach (var entry in categories)
            {
                string categoryName = entry.Key;
                List<Athlete> categoryAthletes = entry.Value;

                if (categoryAthletes.Count == 0) continue; 
                competitonInfo.Add("\nКатегорія: " + categoryName);
                
                categoryAthletes.Sort((a, b) => a.Rate.CompareTo(b.Rate));
                
                int len = categoryAthletes.Count - 1;
                int i = 0;
                int count = 1;
                
                while (i <= len)
                {
                    Match currentMatch = new Match { Fighter1 = categoryAthletes[i] };
                    if (i == len)
                    {
                        currentMatch.Fighter2 = null; 
                        competitonInfo.Add(currentMatch.GetMatchInfo(count));
                        break;
                    }
                    
                    currentMatch.Fighter2 = categoryAthletes[len];
                    competitonInfo.Add(currentMatch.GetMatchInfo(count));
                    count++;
                    i++;
                    len--;
                }
            }
            return competitonInfo;
        }
}