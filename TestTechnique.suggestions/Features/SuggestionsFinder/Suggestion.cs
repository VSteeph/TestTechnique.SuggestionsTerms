namespace TestTechnique.suggestions.Features.SuggestionsFinder;

public record Suggestion(string Word, int DifferenceScore) : IComparable<Suggestion>
{
    /// <summary>
    /// Plus l'élément est petit, moins il y a de différences avec le mot d'origine
    /// Un mot inférieur signifie donc qu'il est plus proche du mot d'origine
    /// </summary>
    /// <param name="other"></param>
    /// <returns></returns>
    public int CompareTo(Suggestion? other)
    {
        if (other == null)
            return -1;
        
        int cmpVal =  DifferenceScore.CompareTo(other.DifferenceScore);

        //Respect de la contrainte que le mot ne peut pas être plus petit que le mot d'origine
        if (cmpVal == 0)
        {
            cmpVal = Word.Length.CompareTo(other.Word.Length);
        }
        
        if (cmpVal == 0)
        {
            cmpVal = string.Compare(Word, other.Word, StringComparison.Ordinal);
        }
        return cmpVal;
    }
}
