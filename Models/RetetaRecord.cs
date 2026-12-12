namespace QuickRecipesApp.Models;

public class RetetaRecord
{
    public Guid Id {get;set;}
    public Guid UtilizatorId {get;set;}
    public required string NumeReteta {get;set;}=string.Empty;
    public required string DescriereReteta {get;set;}=string.Empty;
    public required string IngredienteReteta {get;set;}=string.Empty;
    public required string Categorie {get;set;}=string.Empty;
}