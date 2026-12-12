using System.Diagnostics.CodeAnalysis;

namespace QuickRecipesApp.Models;

public class RetetaUpdateRecord
{
    public RetetaUpdateRecord()
    {
    }
    [SetsRequiredMembers]
    public RetetaUpdateRecord(RetetaRecord record)
    {
        Id=record.Id;
        NumeReteta=record.NumeReteta;
        IngredienteReteta=record.IngredienteReteta;
        Categorie=record.Categorie;
        DescriereReteta=record.DescriereReteta;
    }
    public Guid Id {get;set;}
    public required string NumeReteta {get;set;}=string.Empty;
    public required string DescriereReteta {get;set;}=string.Empty;
    public required string IngredienteReteta {get;set;}=string.Empty;
    public required string Categorie {get;set;}=string.Empty;
}