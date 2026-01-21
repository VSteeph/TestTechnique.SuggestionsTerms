using System.Text;

namespace TestTechnique.suggestions.Infrastructure;

// J'aurais pu faire un vrai Ilogger, ce qui aurait surement été le cas pour n'importe quelle application
// J'ai pris la décisions d'avoir une interface front pour visualiser le processus et d'avoir un projet "plus complet" structurellement
// Je suis pas sur si c'est une bonne décision mais c'est la raison pour laquelle j'ai fais un logger très simple et pas lié à ILogger
public class LogService : ISimpleLogger
{
    public StringBuilder LogHistory { get; private set; } = new StringBuilder();
    public event Action? OnLogAdded;

    public void AddLog(string message)
    {
        string time = DateTime.Now.ToString("HH:mm:ss");
        LogHistory.AppendLine($"[{time}] {message}");
        OnLogAdded?.Invoke();
    }
    
    public string GetLog()
    {
        return LogHistory.ToString();
    }
    
    public void ClearLog()
    {
        LogHistory.Clear();
    }
}