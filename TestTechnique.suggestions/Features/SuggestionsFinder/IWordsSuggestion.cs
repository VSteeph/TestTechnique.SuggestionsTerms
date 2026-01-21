namespace TestTechnique.suggestions.Features.SuggestionsFinder;

public interface IWordsSuggestion
{
    List<Suggestion> GetSuggestionsFromWord(string userWord, int numberOfSuggestions);
}