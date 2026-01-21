using Shouldly;
using TestTechnique.suggestions.Features.SuggestionsFinder;

namespace TestTechnique.Suggestions.Test.Features.SuggestionsFinder;

public class SuggestionsTest
{
    [Fact]
    public void Suggestions_ShouldBeGreater_WhenDistanceIsLower()
    {
        var sugg1 = new Suggestion("Test", 5);
        var sugg2 = new Suggestion("Test", 3);
        
        sugg1.ShouldBeGreaterThan(sugg2);
    }
    
    // On ne veut pas garder les objets nuls
    [Fact]
    public void Suggestions_ShouldBeLower_WhenOneIsNull()
    {
        var sugg1 = new Suggestion("Test", 5);
        Suggestion sugg2 = null;
        
        sugg1.ShouldBeGreaterThan(sugg2);
    }
    
    [Fact]
    public void Suggestions_ShouldBeGreater_WhenDifferenceAreSameButLengthAreNot()
    {
        var sugg1 = new Suggestion("Test", 3);
        var sugg2 = new Suggestion("Testa", 3);
        
        sugg2.ShouldBeGreaterThan(sugg1);
    }
    
    [Fact]
    public void Suggestions_ShouldBeGreaterByAlphanumericalOrder_WhenDifferenceAndLengthAreTheSame()
    {
        var sugg1 = new Suggestion("Aesta", 3);
        var sugg2 = new Suggestion("Zesta", 3);
        
        sugg2.ShouldBeGreaterThan(sugg1);
    }
    
    [Fact]
    public void Suggestions_ShouldBeLower_WhenDistanceIsLower()
    {
        var sugg1 = new Suggestion("Test", 5);
        var sugg2 = new Suggestion("Test", 3); 
        
        sugg2.ShouldBeLessThan(sugg1);
    }

    [Fact]
    public void Suggestions_ShouldBeLower_WhenDifferenceAreSameButLengthIsShorter()
    {
        var sugg1 = new Suggestion("Test", 3); 
        var sugg2 = new Suggestion("Testa", 3); 
        
        sugg1.ShouldBeLessThan(sugg2);
    }

    [Fact]
    public void Suggestions_ShouldBeLowerByAlphanumericalOrder_WhenDifferenceAndLengthAreTheSame()
    {
        var sugg1 = new Suggestion("Aesta", 3);
        var sugg2 = new Suggestion("Zesta", 3); 
        
        sugg1.ShouldBeLessThan(sugg2);
    }
}