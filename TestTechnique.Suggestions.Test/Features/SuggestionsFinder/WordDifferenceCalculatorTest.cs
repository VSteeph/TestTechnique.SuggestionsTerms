using TestTechnique.suggestions.Features.SuggestionsFinder;

namespace TestTechnique.Suggestions.Test.Features.SuggestionsFinder;

public class WordDifferenceCalculatorTest
{
    
    [Fact]
    public void CalculateDifference_ReturnsTheUnmodifiedWord()
    {
        var word = "Test";
        var comparaisonWord = "Tet";
        var ratedSuggestions = WordDifferenceCalculator.CalculateDifferenceBetween2Words(word, comparaisonWord);
        
        Assert.Equal("Tet", ratedSuggestions.Word);
    }

    [Fact]
    public void CalculateDifference_ReturnsNegative_WhenLengthIsLower()
    {
        var word = "Test";
        var comparaisonWord = "Tet";
        var ratedSuggestions = WordDifferenceCalculator.CalculateDifferenceBetween2Words(word, comparaisonWord);
        
        Assert.Equal(-1, ratedSuggestions.DifferenceScore);
    }
    
    [Theory]
    [InlineData("Test", "Testing", 0)]
    [InlineData("Test", "Test", 0)]
    [InlineData("Testa", "Testo", 1)]
    [InlineData("Teeeest", "Teeazst", 2)]
    [InlineData("LongeWordswithRandomDifferenceIsGood", "LzngeWordszithRazdomDiffzrenceIzGood", 5)]
    [InlineData("Total", "CompletelyDifferentAndLongerWordThanInitial", 3)]
    [InlineData("Test", "Azryuopq", 4)]
    public void CalculateDifference_ReturnsCorrectDifference_WhenComparing(string word, string comparaisonWord, int difference)
    {
        var ratedSuggestions = WordDifferenceCalculator.CalculateDifferenceBetween2Words(word, comparaisonWord);
        
        Assert.Equal(difference, ratedSuggestions.DifferenceScore);
    }
    
    
    [Theory]
    [InlineData("aban", "banana", 1)]
    [InlineData("gros", "sorg", 4)]
    [InlineData("abc", "zeabc", 0)]
    [InlineData("aaaa", "baaa", 1)]
    [InlineData("arlequin", "arlearlequan", 1)]
    public void CalculateDifference_ReturnsCorrectDifference_WhenComparingAdvancedCase(string word, string comparaisonWord, int difference)
    {
        var ratedSuggestions = WordDifferenceCalculator.CalculateDifferenceBetween2Words(word, comparaisonWord);
        
        var expectedOrder = new[] { "gros", "gras", "aggresif", "graisse" };
        Assert.Equal(difference, ratedSuggestions.DifferenceScore);
    }
}