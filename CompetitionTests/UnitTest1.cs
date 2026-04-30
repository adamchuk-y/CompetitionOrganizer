using Xunit;
using MyFirstApp.Services;
using MyFirstApp.Models; 
namespace CompetitionTests;

public class UnitTest1
{
    [Fact]
    public void RateCalculation_Runner()
    {
        //Arrange
        var runner = new Runner("Horechko", "Maksym", "Чоловік", 15, 13);
        //Act
        var hisRate = runner.Rate;
        //Assert
        Assert.Equal(76.923, hisRate, 3);
    }
    [Fact]
    public void RateCalculation_Fighter()
    {
        //Arrange
        var fighter = new MartialArtist("Horechko", "Maksym", "Чоловік", 15, 61.8f, 4, 3);
        //Act
        var hisRate = fighter.Rate;
        //Assert
        Assert.Equal(2.4f, hisRate, 1);
    }
    [Fact]
    public void FormCategories_DuelSystemWomenUnder54kg()
    {
        //Arrange
        var system = new DuelSystem();
        var women_54 = new MartialArtist("Анастасія", "Ковальчук", "Жінка", 17, 53, 4, 2);
        var one_women = new List<Athlete>();
        one_women.Add(women_54);
        //Act
        var athletesDic = system.FormCategoriesList(one_women);
        //Assert
        Assert.NotEmpty(athletesDic);
        Assert.Equal("Анастасія", athletesDic["Жінки 50-54 кг"][0].Name);
    }
    //negative
    [Fact]
    public void AddToBase_AthleteIsNull_ReturnFalse() {
        var repo = new SaveOfMemory();
        var manager = new AthleteManager(repo);

        var adding = manager.AddToBase(null);
        Assert.False(adding);
    }
    [Fact]
    public void FormCategories_UnknownSex_EmptyList()
    {
        // Arrange
        var system = new DuelSystem();
        var unknown_man = new MartialArtist("X", "Y", "Elf", 20, 67, 0, 0);
        // Act
        var result = system.FormCategoriesList(new List<Athlete> { unknown_man });

        // Assert
        Assert.Empty(result["Чоловіки до 70 кг"]);
    }
}
