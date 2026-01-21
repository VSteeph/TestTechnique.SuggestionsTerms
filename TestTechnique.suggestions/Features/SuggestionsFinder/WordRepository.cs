using System.Text.RegularExpressions;
using TestTechnique.suggestions.Infrastructure;

namespace TestTechnique.suggestions.Features.SuggestionsFinder;

public class WordRepository : IWordRepository
{
    private readonly ISimpleLogger _logger;
    private HashSet<string> Words { get;  set; }
    public WordRepository(ISimpleLogger logger)
    {
        _logger = logger;
        _logger.AddLog("WordRepository Starting...");
        Words = new HashSet<string>();
    }
    // Ajout de filtre possible pour enlever les espaces, les caractéres spéciaux et les chiffres
    public void AddWord(string word)
    {
        if (!IsWordValid(word))
            return;
        
        Words.Add(word.ToLower().Trim());
        _logger.AddLog("Ajout du mot " +word);
    }

    public void RemoveWord(string word)
    {
        if (string.IsNullOrEmpty(word))
            return;
        Words.Remove(word.ToLower().Trim());
        _logger.AddLog("Suppression du mot " +word);
    }

    public IEnumerable<string> GetWords()
    {
        return Words;
    }

    private bool IsWordValid(string word)
    {
        return !string.IsNullOrEmpty(word) && WordValidator.IsValid(word);
    }
    
}