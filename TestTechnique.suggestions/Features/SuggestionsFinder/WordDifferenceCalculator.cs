namespace TestTechnique.suggestions.Features.SuggestionsFinder;


public static class WordDifferenceCalculator
{
    /// <summary>
    /// Fonction qui détermine le nombre d'opérations nécessaires pour retrouver le mot initial dans le mot de comparaison. Plus il faut d'opérations,
    /// plus le mot est éloigné du mot initial
    /// </summary>
    /// <param name="initialWord"></param>
    /// <param name="comparaisonWord"></param>
    /// <returns></returns>
    public static Suggestion CalculateDifferenceBetween2Words(string initialWord, string comparaisonWord)
    {
        // Early exit si pas assez de lettre
        if (comparaisonWord.Length < initialWord.Length)
            return new Suggestion(comparaisonWord, -1);
        
        // J'ai pris la phrase "(on ne cherchera pas en insérant des lettres)" à la lettre
        // C'est à dire que je test que les lettres qui ont assez de caracteres pour pouvoir faire le mot
        // Complexité n * m, je pense on peut surement faire mieux mais je n'ai pas eu plus d'idée
        int minDifference =  initialWord.Length; //La difference maximale
        
        // La logique est le fait de prendre le mot de comparaison jusqu'à ce qu'on ait plus la place de faire le mot désiré
        // On va glisser chaque lettre pour voir si elle correspond au mot voulu, sinon on augmente de 1 opération si oui, on ne fait rien
        // On garde la série qui demande le moins d'opérations
        for (var i = 0; i <= comparaisonWord.Length - initialWord.Length; i++)
        {
            int difference = 0;
            for (var j = 0; j < initialWord.Length; j++)
            {
                if (comparaisonWord[i + j] != initialWord[j])
                    difference++;

                if (difference >= minDifference)
                    break;
            }
            if (difference < minDifference)
                minDifference = difference;
            
            if (minDifference == 0)
                return new Suggestion(comparaisonWord, minDifference);
            
        }
        return  new Suggestion(comparaisonWord, minDifference);
    }
    
}