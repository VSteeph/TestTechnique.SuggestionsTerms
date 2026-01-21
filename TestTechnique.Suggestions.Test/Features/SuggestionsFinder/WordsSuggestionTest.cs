using Moq;
using Shouldly;
using TestTechnique.suggestions.Features.SuggestionsFinder;
using TestTechnique.suggestions.Infrastructure;

namespace TestTechnique.Suggestions.Test.Features.SuggestionsFinder;

public class WordsSuggestionTest
{
    private readonly Mock<ISimpleLogger> _logger;
    private readonly Mock<IWordRepository> _wordRepository;
    private readonly IWordsSuggestion _sut;
    
    public WordsSuggestionTest()
    {
        _wordRepository = new Mock<IWordRepository>();
        _logger = new Mock<ISimpleLogger>();
        _sut = new WordsSuggestionService(_logger.Object, _wordRepository.Object);
    }

    private void PopulateWordrepository()
    {
        var fakeData = new List<string>()
        {
            "gros",
            "gras",
            "graisse",
            "aggressif",
            "go",
            "ros",
            "gro"
            
        };
        _wordRepository.Setup(word => word.GetWords()).Returns(fakeData);
    }
    
    
    [Fact]
    public void GetSuggestions_ShouldReturnEmptyList_WhenNoWordsAreAdded()
    {
        var fakeData = new List<string>();
        _wordRepository.Setup(word => word.GetWords()).Returns(fakeData);

        var result = _sut.GetSuggestionsFromWord("test", 3);
        
        result.ShouldBeEmpty();
        
    }
    
    [Theory]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    public void GetSuggestions_ShouldLimitedSuggestions(int limit)
    {
        PopulateWordrepository();
        
        var result = _sut.GetSuggestionsFromWord("gros", limit);
        
        result.Count.ShouldBe(limit);
    }
    
    [Fact]
    public void GetSuggestions_CanFill_BeforeReachingTheLimit()
    {
        PopulateWordrepository();
        
        var result = _sut.GetSuggestionsFromWord("gros", 5);
        
        result.Count.ShouldBe(4);
    }
    
    [Fact]
    public void GetSuggestions_ShouldHaveClosestTerm_AsFirstEement()
    {
        PopulateWordrepository();
        
        var result = _sut.GetSuggestionsFromWord("gros", 3).First();
        
        result.Word.ShouldBe("gros");
    }
    
    [Fact]
    public void GetSuggestions_ShouldHaveFurthestTerm_AsLastElement()
    {
        PopulateWordrepository();
        
        var result = _sut.GetSuggestionsFromWord("gros", 3).Last();
        
        result.Word.ShouldBe("aggressif");
    }
    
    [Fact]
    public void GetSuggestions_ShouldBeCorrectlyOrdered()
    {
        PopulateWordrepository();
        var expectedOrder = new[] { "gros", "gras", "aggressif", "graisse" };
        
        var result = _sut.GetSuggestionsFromWord("gros", 4);
        
        result.Select(s => s.Word).ShouldBe(expectedOrder);
        
    }
    

    
    


    
    
}