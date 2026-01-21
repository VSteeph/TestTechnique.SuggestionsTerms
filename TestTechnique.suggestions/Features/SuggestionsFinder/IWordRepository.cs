namespace TestTechnique.suggestions.Features.SuggestionsFinder;

public interface IWordRepository
{
    void AddWord(string word);
    void RemoveWord(string word);
    IEnumerable<string> GetWords();
}