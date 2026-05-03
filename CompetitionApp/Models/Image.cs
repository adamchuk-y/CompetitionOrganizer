namespace MyFirstApp.Models;

public class Image
{
    public string FilePath {get; private set; }
    private Image(string filePath)
    {
        FilePath = filePath;
    }
    public static Image Load(string filePath)
    {
        return new Image(filePath);
    }
}