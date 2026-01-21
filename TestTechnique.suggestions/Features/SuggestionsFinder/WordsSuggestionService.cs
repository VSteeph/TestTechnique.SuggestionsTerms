using TestTechnique.suggestions.Infrastructure;

namespace TestTechnique.suggestions.Features.SuggestionsFinder;

public class WordsSuggestionService : IWordsSuggestion
{
    private readonly ISimpleLogger _logger;
    private readonly IWordRepository _repository;

    public WordsSuggestionService(ISimpleLogger logger, IWordRepository repository)
    {
        _logger = logger;
        _repository = repository;
    }

    public List<Suggestion> GetSuggestionsFromWord(string userWord, int numberOfSuggestions)
    {
        _logger.ClearLog();
        _logger.AddLog($"Début du processus pour le mot {userWord}");
        var wordsList = _repository.GetWords().ToArray();
        if (wordsList.Length == 0)
        {
            _logger.AddLog("Aucun mot n'est présent dans la liste de comparaison");
            return [];
        }

        var suggestions = new List<Suggestion>();
        foreach (var wordToCompare in wordsList)
        {
            Suggestion wordRated = WordDifferenceCalculator.CalculateDifferenceBetween2Words(userWord, wordToCompare);
            if (wordRated.DifferenceScore == -1)
                continue;
            
            _logger.AddLog($"Mot {wordRated.Word} a {wordRated.DifferenceScore} differences avec {userWord}");
            var searchIndex = suggestions.BinarySearch(wordRated);
            var index = searchIndex < 0 ? ~searchIndex : searchIndex;

            if (index < numberOfSuggestions)
            {
                _logger.AddLog($"Le mot {wordRated.Word} a été ajouté dans la liste des suggestions");
                suggestions.Insert(index, wordRated);
                if (suggestions.Count > numberOfSuggestions)
                    suggestions.RemoveAt(suggestions.Count - 1);
            }
        }

        return suggestions;
    }
}