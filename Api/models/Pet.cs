namespace Api.models;

public class Pet
{
    public string Name { get; set; }
    
    public PetType Type { get; set; }
}

public enum PetType
{
    /// <summary>
    ///  An orange cat
    /// </summary>
    CAT,
    
    /// <summary>
    ///  a yellow dog (labrador)
    /// </summary>
    DOG
}