using System.Collections.Generic;
using System.Reflection.Metadata;
using MyFirstApp.Models;
namespace MyFirstApp.Services;

public class HistoryManager
{
    private readonly Stack<AthletesMemento> _history = new Stack<AthletesMemento>();
    public void Backup(AthletesMemento state)
    {
        _history.Push(state);
    }
    public bool CanUndo()
    {
        return _history.Count() > 0;
    }
    public AthletesMemento Undo()
    {
        if(CanUndo())
        {
            return _history.Pop();
        }
        return null;
    }

}