using Xunit;
using Moq;
using TestTechnique.suggestions.Features.SuggestionsFinder;
using TestTechnique.suggestions.Infrastructure;

namespace TestTechnique.Suggestions.Test.Features.SuggestionsFinder;

public class WordRepositoryTest
{
    private readonly Mock<ISimpleLogger> _logger;
    private readonly IWordRepository _sut;

    public WordRepositoryTest()
    {
        _logger = new Mock<ISimpleLogger>();
        _sut = new WordRepository(_logger.Object);
    }

    [Fact]
    public void WordsDictionnary_IsEmpty_WhenInitialized()
    {
        var length = _sut.GetWords().Count();
        Assert.Empty(_sut.GetWords());
    }
    
    [Fact]
    public void WordsDictionnary_ShouldIncrease_WhenWordsAreAdded()
    {
        _sut.AddWord("Test");
        Assert.Single(_sut.GetWords());
    }
    
    [Fact]
    public void WordsDictionnary_ShouldIncrease_WhenSeveralWordsAreAdded()
    {
        _sut.AddWord("Test");
        _sut.AddWord("Testy");
        Assert.Equal(2, _sut.GetWords().Count());
    }
    
        
    [Fact]
    public void WordsDictionnary_ShouldDecrease_WhenWordsAreRemoved()
    {
        _sut.AddWord("Test");
        _sut.RemoveWord("Test");
        var length = _sut.GetWords().Count();
        Assert.Empty(_sut.GetWords());
    }
    
    [Fact]
    public void WordsDictionnary_ShouldDecrease_WhenSeveralWordsAreRemoved()
    {
        _sut.AddWord("Test");
        _sut.AddWord("Test2");
        _sut.RemoveWord("Test");
        _sut.RemoveWord("Test2");
        Assert.Empty(_sut.GetWords());
    }

    [Fact]
    public void WordsDicitonnary_ShouldNotHaveEmptyEntry()
    {
        _sut.AddWord("");
        Assert.Empty(_sut.GetWords());
    }
    
    [Fact]
    public void WordsDicitonnary_ShouldNotHaveDupplicate()
    {
        _sut.AddWord("Test");
        _sut.AddWord("Test");
        Assert.Equal(1, _sut.GetWords().Count());
    }
    
    [Fact]
    public void WordsDicitonnary_ShouldNotHaveDupplicateEvenWithDifferentCasing()
    {
        _sut.AddWord("Test");
        _sut.AddWord("test");
        _sut.AddWord("tEsT");
        Assert.Equal(1, _sut.GetWords().Count());
    }
    
    [Fact]
    public void WordsDicitonnary_ShouldRetrieveCorrectListing()
    {
        _sut.AddWord("Test");
        _sut.AddWord("test");
        _sut.AddWord("tEsT");
        _sut.AddWord("Cat");
        _sut.AddWord("dog");
        _sut.AddWord("eLePhAnt");
        
        var retrievedWords = _sut.GetWords().ToArray();
        var expected = new[] { "test", "cat", "dog", "elephant" };
        Assert.Equivalent(expected, retrievedWords);
    }
    
}