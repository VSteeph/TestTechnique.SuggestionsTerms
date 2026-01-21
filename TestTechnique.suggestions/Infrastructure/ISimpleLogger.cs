namespace TestTechnique.suggestions.Infrastructure;

public interface ISimpleLogger
{
    void AddLog(string message);
    string GetLog();
    event Action? OnLogAdded;
    void ClearLog();
}