using MyFirstApp.Models;
namespace MyFirstApp.Services;

class AthleteImagesFactory
{
    public static Dictionary<Type, Image> Images = new Dictionary<Type, Image>();
    public static Image CreateMartialArtistImage()
    {
        if(!Images.ContainsKey(typeof(MartialArtist)))
        {
            Images.Add(typeof(MartialArtist), Image.Load("Fighter.jpg"));
        }
        return Images[typeof(MartialArtist)];
    }
    public static Image CreateRunnerImage()
    {
        if(!Images.ContainsKey(typeof(Runner)))
        {
            Images.Add(typeof(Runner), Image.Load("Runner.jpg"));
        }
        return Images[typeof(Runner)];
    }
}