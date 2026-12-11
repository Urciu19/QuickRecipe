namespace QuickRecipesApp.Database.Entities;

public class Utilizator
{
    public Guid Id {get;set;}
    public string Nume {get;set;}=string.Empty;
    public string Parola {get;set;}=string.Empty;
    public ICollection<Reteta> Retete { get; set; } = null!;
}