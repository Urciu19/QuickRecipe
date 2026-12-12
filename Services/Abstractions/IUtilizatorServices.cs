using QuickRecipesApp.Models;

namespace QuickRecipesApp.Services.Abstractions;

public interface IUtilizatorServices
{
    public List<UtilizatorRecord> GetUtilizator();
    public UtilizatorRecord? VerifyLogin(LoginRecord user);
    public bool VerifyRegister(RegisterRecord user);
}