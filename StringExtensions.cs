namespace YamatoDaiwa.CSharpExtensions;


public static class StringExtensions
{

  extension(string self)
  {
    
    public bool IsNonEmpty()
    {
      return !String.IsNullOrEmpty(self);
    }

    public string ToUpperCamelCase()
    {
      return self.Insert(0, char.ToUpperInvariant(self[0]).ToString()).Remove(1, 1);
    }

    public string ToLowerCamelCase()
    {
      return self.Insert(0, char.ToLowerInvariant(self[0]).ToString()).Remove(1, 1);
    }

    public string RemoveAllSpecifiedCharacters(char[] charactersToRemove)
    {
      return charactersToRemove.Aggregate(
        self, 
        (string current, char characterToRemove) => 
              current.Replace(characterToRemove.ToString(), String.Empty));
    }
    
  }
  
}