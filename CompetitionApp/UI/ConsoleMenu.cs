using System.Linq.Expressions;
using System.Runtime.InteropServices.Marshalling;
using Microsoft.VisualBasic;
using MyFirstApp.Interfaces;
using MyFirstApp.Models;
using MyFirstApp.Services;
using MyFirstApp.Builders;
namespace MyFirstApp.UI;

public class ConsoleMenu {
    private readonly IAthleteManager _manager;
    private readonly HistoryManager _historyManager = new HistoryManager();
    public ConsoleMenu(IAthleteManager manager)
    {
        _manager = manager;
    }

    public void Run()
    {

    while (true) 
    {
        Console.WriteLine("\nГОЛОВНЕ МЕНЮ");
        Console.WriteLine("1 - Додати спортсмена");
        Console.WriteLine("2 - Видалити спортсмена");
        Console.WriteLine("3 - Змінити дані спортсмена");
        Console.WriteLine("4 - Сформувати категорії");            
        Console.WriteLine("5 - Створити рейтингову таблицю для жінок");
        Console.WriteLine("6 - Створити рейтингову таблицю для чоловіків");
        Console.WriteLine("7 - Провести змагання (жеребкування/забіг)");
        Console.WriteLine("8 - Показати всіх учасників змагань");
        Console.WriteLine("9 - Скасувати зміни (Undo)");
        Console.WriteLine("0 - Вийти");

        int choice = InputValidator.GetValidInt("Ваш вибір: ");

        switch (choice)
        {
            case 1:
            Athlete athlete;
            _historyManager.Backup(_manager.SaveState());
            Console.Write("Введіть прізвище: ");
            string surname = Console.ReadLine() ?? "Unknown";
            Console.Write("Введіть ім'я: ");
            string name = Console.ReadLine() ?? "Unknown";
            
            Console.Write("Введіть стать (Чоловік / Жінка): ");
            string sex = Console.ReadLine() ?? "Unknown";
            
            int age = InputValidator.GetValidInt("Введіть вік: ");
            
            int sportChoice = InputValidator.GetValidInt("Який вид спорту? 1 - Карате, 2 - Біг");
            
            if (sportChoice == 1)
            {
                float weight = InputValidator.GetValidFloat("Введіть вагу: ");
                int rank = InputValidator.GetValidInt("Введіть кю: ");
                int wins = InputValidator.GetValidInt("Введіть кількість перемог: ");
                //ununderstandable places to write features
                var builder = new MartialArtistBuilder();
                builder.SetName(name);
                builder.SetSurname(surname);
                builder.SetSex(sex);
                builder.SetAge(age);
                builder.SetWeight(weight);
                builder.SetRank(rank);
                builder.SetWins(wins);
                athlete = builder.Build();

                if (_manager.AddToBase(athlete))
                {
                Console.WriteLine("Каратиста успішно додано!");
                }
                
            }
            else if (sportChoice == 2)
            {
                float time = InputValidator.GetValidFloat("Введіть найкращий час (секунди): ");

                var builder = new RunnerBuilder();
                builder.SetName(name);
                builder.SetSurname(surname);
                builder.SetSex(sex);
                builder.SetAge(age);
                builder.SetBestTime(time);
                athlete = builder.Build();
                
                if (_manager.AddToBase(athlete))
                {
                Console.WriteLine("Бігуна успішно додано!");
                }
            }
            else
            {
                Console.WriteLine("Щось пішло не так... Спортсмена не додано.");
            }
            break;
            case 2:
                _historyManager.Backup(_manager.SaveState());
                Console.Write("Введіть прізвище: ");
                string sur = Console.ReadLine();
                Console.Write("Введіть ім'я: ");
                string nam = Console.ReadLine();
                if (_manager.DeleteAthlete(nam, sur))
                {
                    Console.WriteLine("Спортсмена успішно видалено!");
                }
                else
                {
                    Console.WriteLine("Спортсмена не знайдено.");    
                }
                break;
            
            case 3:
                _historyManager.Backup(_manager.SaveState());
                Console.Write("Введіть прізвище: ");
                string sur2 = Console.ReadLine();
                Console.Write("Введіть ім'я: ");
                string nam2 = Console.ReadLine();
                Athlete athlete1 = _manager.GetAthlete(nam2, sur2);
                Console.WriteLine("\nНаявні дані спортсмена: ");
                Console.WriteLine("Ім'я: " + athlete1.Name);
                Console.WriteLine("Прізвище: " + athlete1.Surname);
                Console.WriteLine("Стать: " + athlete1.Sex);
                Console.WriteLine("Вік: " + athlete1.Age);

                if (athlete1 is MartialArtist fighter)
                    {
                        Console.WriteLine("Вага: " + fighter.Weight);
                        Console.WriteLine("Кількість перемог: " + fighter.Wins);
                        Console.WriteLine("Кю: " + fighter.Rank);
                        
                        choice = InputValidator.GetValidInt("\nЩо змінити? 1 - вік, 2 - вага, 3 - кю, 4 - перемоги");
                        
                        if (choice == 1) { Console.Write("Новий вік: "); fighter.Age = Convert.ToInt32(Console.ReadLine()); }
                        else if (choice == 2) { Console.Write("Нова вага: "); fighter.Weight = Convert.ToSingle(Console.ReadLine()); }
                        else if (choice == 3) { Console.Write("Нове кю: "); fighter.Rank = Convert.ToInt32(Console.ReadLine()); }
                        else if (choice == 4) { Console.Write("Нові перемоги: "); fighter.Wins = Convert.ToInt32(Console.ReadLine()); }
                        Console.WriteLine("Дані каратиста успішно змінено.");
                    }
                else if (athlete1 is Runner runner)
                    {
                        Console.WriteLine("Найкращий час: " + runner.BestTimeSeconds + " сек");
                        
                        choice = InputValidator.GetValidInt("\nЩо змінити? 1 - вік, 2 - найкращий час");
                        
                        if (choice == 1) { Console.Write("Новий вік: "); runner.Age = Convert.ToInt32(Console.ReadLine()); }
                        else if (choice == 2) { Console.Write("Новий час: "); runner.BestTimeSeconds = Convert.ToSingle(Console.ReadLine()); }
                        Console.WriteLine("Дані бігуна успішно змінено.");
                    }
                break;
            case 4:
                int sportCat = InputValidator.GetValidInt("Для якого спорту показати категорії? (1 - Карате, 2 - Легка атлетика)");
                if (sportCat == 1)
                    {
                        ForeachForCategories(_manager.GetCategories(new DuelSystem()));
                    }
                    
                else if (sportCat == 2)
                    {
                        ForeachForCategories(_manager.GetCategories(new TimedSystem()));

                    }
                else
                    {
                        Console.WriteLine("Невірний вибір спорту.");
                    }
                break;
            
            case 5:
            choice = InputValidator.GetValidInt("Для якого спорту отримати рейтинг? (1 - Карате, 2 - Легка атлетика)");
            List<string> rating = _manager.GetRatingTable("Жінка", choice);
            string sport = (choice == 1) ? "Карате" : "Легка атлетика";
            Console.WriteLine($"Жіночий рейтинг ({sport})");
            ForeachForRating(rating);
            break;
            case 6:
            choice = InputValidator.GetValidInt("Для якого спорту отримати рейтинг? (1 - Карате, 2 - Легка атлетика)");
            rating = _manager.GetRatingTable("Чоловік", choice);
            sport = (choice == 1) ? "Карате" : "Легка атлетика";
            Console.WriteLine($"Чоловічий рейтинг ({sport})");
            ForeachForRating(rating);
            break;
            case 7:
                int sportComp = InputValidator.GetValidInt("Який турнір провести? (1 - Карате, 2 - Легка атлетика)");
                if (sportComp == 1)
                {
                    ForeachForCompeting(_manager.RunTournament(new DuelSystem()));
                }
                else if (sportComp == 2) 
                {
                    ForeachForCompeting(_manager.RunTournament(new TimedSystem()));
                }
                else Console.WriteLine("Невірний вибір спорту.");
                break;
            
            case 8:
                List<Athlete> toShowAthletes = _manager.GetAllAthletes(); 
                ShowAllAthletes(toShowAthletes);
                break;
            case 9:
                if(_historyManager.CanUndo())
                {
                var lastState = _historyManager.Undo();
                _manager.LoadState(lastState);
                Console.WriteLine("Останню дію скасовано.");
                }
                else
                {
                    Console.WriteLine("Попереднього стану не існує. База порожня.");
                }
            break;
            case 0:
                Console.WriteLine("Програму завершено.");
                return; 
            
            default:
                Console.WriteLine("Невірний вибір меню. Спробуйте ще раз.");
                break;
        }
      }
    }

    static void ForeachForCategories(Dictionary<string, List<Athlete>> categories)
    {
        foreach (var entry in categories)
        {
            if (entry.Value.Count > 0)
            {
                Console.WriteLine("\nКатегорія: " + entry.Key);
                
                foreach(Athlete person in entry.Value)
                {
                    if (person is MartialArtist fighter)
                    {
                        Console.WriteLine("- " + fighter.Surname + " " + fighter.Name + ", " + fighter.Age + " років, " + fighter.Rank + " кю");
                    }
                    else if (person is Runner runner)
                    {
                        Console.WriteLine("- " + runner.Surname + " " + runner.Name + ", " + runner.Age + " років");
                    }
                }
            }
        }
    }
    static void ForeachForRating(List<string> ratingTable)
    {
        if (ratingTable == null || ratingTable.Count == 0)
        {
            Console.WriteLine("Спортсменів для цієї категорії не знайдено.");
            return;
        } 
        int i = 1;
        foreach(string item in ratingTable) 
        {
            Console.WriteLine($"{i}. {item}");
            i++;
        }
    }
    static void ForeachForCompeting(List<string> competitionInfo)
    {
        foreach (var info in competitionInfo)
        {
            Console.WriteLine(info);
        }
        return;
    }
    static void ShowAllAthletes(List<Athlete> allAthletes)
    {
    List<Athlete> athletes = allAthletes;

        if (athletes.Count == 0)
        {
            Console.WriteLine("База даних спортсменів порожня!");
            return;
        }

        Console.WriteLine("\nСПИСОК ВСІХ СПОРТСМЕНІВ:");
        int i = 1;
        foreach (var person in athletes)
        {
            if (person is MartialArtist fighter)
            {
                Console.WriteLine($"{i}. [Карате] {fighter.Surname} {fighter.Name}, {fighter.Sex}, {fighter.Age} років, {fighter.Weight} кг, {fighter.Rank} кю, Перемог: {fighter.Wins}");
            }
            else if (person is Runner runner)
            {
                Console.WriteLine($"{i}. [Легка атлетика] {runner.Surname} {runner.Name}, {runner.Sex}, {runner.Age} років, Кращий час: {runner.BestTimeSeconds} сек");
            }
            i++;
        }
    }
}