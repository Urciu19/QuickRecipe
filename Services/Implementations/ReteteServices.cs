namespace QuickRecipesApp.Services.Implementations;

using QuickRecipesApp.Database;
using QuickRecipesApp.Database.Entities;
using QuickRecipesApp.Models;
using QuickRecipesApp.Services.Abstractions;

public class ReteteServices(QuickRecipesAppDatabaseContext context) : IReteteServices
{
    public void AddRetete (RetetaAddRecord retete,Guid uId)
    {
        Reteta entry=new Reteta
        {
            Id=Guid.NewGuid(),
            UtilizatorId=uId,
            NumeReteta=retete.NumeReteta,
            DescriereReteta=retete.DescriereReteta,
            IngredienteReteta=retete.IngredienteReteta,
            Categorie=retete.Categorie
        };
        context.Set<Reteta>().Add(entry);
        context.SaveChanges();
    }

    public void DeleteRetete (Guid id)
    {
        var entry = context.Set<Reteta>().FirstOrDefault(e => e.Id == id);
        if (entry == null)
        {
            return;
        }
        context.Set<Reteta>().Remove(entry);
        context.SaveChanges();
    }

    public void UpdateRetete (RetetaUpdateRecord retete)
    {
        var entry = context.Set<Reteta>().FirstOrDefault(e => e.Id == retete.Id);
        if (entry == null)
        {
            return;
        }
        entry.NumeReteta=retete.NumeReteta;
        entry.DescriereReteta=retete.DescriereReteta;
        entry.IngredienteReteta=retete.IngredienteReteta;
        entry.Categorie=retete.Categorie;
        context.Set<Reteta>().Update(entry);
        context.SaveChanges();    
    }

    public List<RetetaRecord> GetRetete()
    {
        return context.Set<Reteta>().Select(e => new RetetaRecord
        {
            Id=e.Id,
            UtilizatorId=e.UtilizatorId,
            NumeReteta=e.NumeReteta,
            DescriereReteta=e.DescriereReteta,
            IngredienteReteta=e.IngredienteReteta,
            Categorie=e.Categorie
        }).ToList();
    }
}