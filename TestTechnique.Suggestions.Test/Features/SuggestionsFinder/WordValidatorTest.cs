using Shouldly;
using TestTechnique.suggestions.Features.SuggestionsFinder;

namespace TestTechnique.Suggestions.Test.Features.SuggestionsFinder;

public class WordValidatorTest
{

    [Theory]
    [InlineData("test")] 
    [InlineData("TEST")]    
    [InlineData("Éléphant")]    
    [InlineData("Noël")]      
    [InlineData("Jean-Pierre")]    
    [InlineData("12425")]    
    [InlineData("test1")] 
    [InlineData("Saint-accent-éèà")]   
    public void IsValid_ShouldReturnTrue_ForValidWords(string validWord)
    {
        // Act
        bool result = WordValidator.IsValid(validWord);

        // Assert
        result.ShouldBeTrue();
    }
    
    [Theory]
    [InlineData("TEST_Test")]    
    [InlineData("Ceci est une phrase pas un mot")]    
    [InlineData("Pasdepoint.")]      
    [InlineData("adresse.mail@gmail.com")]   
    [InlineData("adressemail@gmail")] 
    public void IsValid_ShouldReturnFalse_ForUnvalidWords(string validWord)
    {
        // Act
        bool result = WordValidator.IsValid(validWord);

        // Assert
        result.ShouldBeFalse();
    }
}