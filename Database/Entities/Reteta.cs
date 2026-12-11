namespace QuickRecipesApp.Database.Entities;

public class Reteta
{
    public Guid Id {get;set;}
    public Guid UtilizatorId {get;set;} 
    public string NumeReteta {get;set;}=string.Empty;
    public string DescriereReteta {get;set;}=string.Empty;
    public string IngredienteReteta {get;set;}=string.Empty;
    public string Categorie {get;set;}=string.Empty;
    public Utilizator Utilizator { get; set; } = null!;
}