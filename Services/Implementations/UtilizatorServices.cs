namespace QuickRecipesApp.Services.Implementations;

using QuickRecipesApp.Database;
using QuickRecipesApp.Database.Entities;
using QuickRecipesApp.Models;
using QuickRecipesApp.Services.Abstractions;

public class UtilizatorServices(QuickRecipesAppDatabaseContext context) : IUtilizatorServices
{
    public List<UtilizatorRecord> GetUtilizator()
    {
        return context.Set<Utilizator>().Select(e => new UtilizatorRecord
        {
            Id=e.Id,
            Nume=e.Nume,
        }).ToList();
    }

    public UtilizatorRecord? VerifyLogin(LoginRecord user)
    {
        var entry = context.Set<Utilizator>().FirstOrDefault(e => e.Nume == user.Nume);
        if (entry == null)
        {
            return null;
        }
        if(entry.Nume==user.Nume && entry.Parola==user.Parola)
        {
            UtilizatorRecord u=new UtilizatorRecord
            {
                Id=entry.Id,
                Nume=entry.Nume
            };
            return u;            
        }
        else
            return null;
    }

    public bool VerifyRegister(RegisterRecord user)
    {
        if(user.ConfirmareParola==user.Parola && !context.Set<Utilizator>().Any(e => e.Nume == user.Nume))
        {
            Utilizator U=new Utilizator
            {
                Id=Guid.NewGuid(),
                Nume=user.Nume,
                Parola=user.Parola
            };
            context.Set<Utilizator>().Add(U);
            context.SaveChanges();
            return true;
        }
        else
            return false;
    }
}


