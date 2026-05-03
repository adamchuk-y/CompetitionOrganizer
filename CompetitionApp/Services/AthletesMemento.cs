using MyFirstApp.Models;
using System.Collections.Generic;
namespace MyFirstApp.Services;

public class AthletesMemento
{
    private readonly List<Athlete> _state;
    public AthletesMemento(List<Athlete> state)
    {
        _state = new List<Athlete>(state);
    }
    public List<Athlete> GetState()
    {
        return _state;
    } 
}