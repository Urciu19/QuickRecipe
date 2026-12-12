using QuickRecipesApp.Models;

namespace QuickRecipesApp.Services.Abstractions;

public interface IReteteServices
{
    public List<RetetaRecord> GetRetete();
    public void AddRetete(RetetaAddRecord retete, Guid utilizatorId);
    public void UpdateRetete(RetetaUpdateRecord retete);
    public void DeleteRetete(Guid id);

}