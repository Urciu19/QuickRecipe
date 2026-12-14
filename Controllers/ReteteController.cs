namespace QuickRecipesApp.Controllers;

using Microsoft.AspNetCore.Mvc;
using QuickRecipesApp.Models;
using QuickRecipesApp.Services.Abstractions;

public class ReteteController(IReteteServices reteteServices) : Controller
{
    private Guid? GetCurrentUserId()
    {
        var utilizatorId = HttpContext.Session.GetString("UserId");
        
        if (string.IsNullOrEmpty(utilizatorId))
        {
            return null;
        }

        return Guid.Parse(utilizatorId);
    }

    [HttpGet]
    public IActionResult ReteteleMele()
    {
        var utilizatorId = GetCurrentUserId();
        if (utilizatorId == null)
        {
            return RedirectToAction("Login", "Utilizator");
        }
        var retete = reteteServices.GetRetete().Where(r => r.UtilizatorId == utilizatorId.Value).ToList();
        return View(retete);
    }

    [HttpGet]
    public IActionResult Index()
    {
        
        ViewBag.UserId=GetCurrentUserId();
        ViewBag.UserName=HttpContext.Session.GetString("UserName");
        if (ViewBag.UserId == null)
        {
            return RedirectToAction("Login", "Utilizator");
        }
        return View();
    }

    [HttpGet]
    public IActionResult AddRetete()
    {
        var utilizatorId = GetCurrentUserId();
        if (utilizatorId == null)
        {
            return RedirectToAction("Login", "Utilizator");
        }
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult AddRetete(RetetaAddRecord reteta)
    {
        var utilizatorId = GetCurrentUserId();
        if (utilizatorId == null)
        {
            return RedirectToAction("Login", "Utilizator");
        }
        if (!ModelState.IsValid)
        {
            return View(reteta);
        }
        reteteServices.AddRetete(reteta,utilizatorId.Value);
        return RedirectToAction(nameof(ReteteleMele));
    }
    
    [HttpGet]
    public IActionResult UpdateRetete(Guid id)
    {
        var utilizatorId = GetCurrentUserId();
        if (utilizatorId == null)
        {
            return RedirectToAction("Login", "Utilizator");
        }
        var retetaExistenta = reteteServices.GetRetete().FirstOrDefault(r => r.Id == id);
        if(retetaExistenta==null || retetaExistenta.UtilizatorId!=utilizatorId)
        {
            return RedirectToAction(nameof(ReteteleMele));
        }
        return View(new RetetaUpdateRecord(retetaExistenta));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult UpdateRetete(RetetaUpdateRecord reteta)
    {
        var utilizatorId = GetCurrentUserId();
        if (utilizatorId == null)
        {
            return RedirectToAction("Login", "Utilizator");
        }
        if (!ModelState.IsValid)
        {
            return View(reteta);
        }
        var retetaExistenta = reteteServices.GetRetete().FirstOrDefault(r => r.Id == reteta.Id);
        if(retetaExistenta==null || retetaExistenta.UtilizatorId!=utilizatorId)
        {
            return RedirectToAction(nameof(ReteteleMele));
        }
        reteteServices.UpdateRetete(reteta);

        return RedirectToAction(nameof(ReteteleMele));
    }
    
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteRetete(Guid id)
    {
        var utilizatorId = GetCurrentUserId();
        if (utilizatorId == null)
        {
            return RedirectToAction("Login", "Utilizator");
        }
        var retetaExistenta = reteteServices.GetRetete().FirstOrDefault(r => r.Id == id);
        if(retetaExistenta==null || retetaExistenta.UtilizatorId!=utilizatorId)
        {
            return RedirectToAction(nameof(ReteteleMele));
        }
        reteteServices.DeleteRetete(id);

        return RedirectToAction(nameof(ReteteleMele));
    }

    [HttpGet]
    public IActionResult Detalii(Guid id)
    {
        var utilizatorId = GetCurrentUserId();
        if (utilizatorId == null)
        {
            return RedirectToAction("Login", "Utilizator");
        }
         var retetaExistenta = reteteServices.GetRetete().FirstOrDefault(r => r.Id == id);
        if(retetaExistenta==null)
        {
            return RedirectToAction(nameof(ReteteleMele));
        }
        return View(retetaExistenta);
    }

     [HttpGet]
    public IActionResult Categorii()
    {
        var utilizatorId = GetCurrentUserId();
        if (utilizatorId == null)
        {
            return RedirectToAction("Login", "Utilizator");
        }
        return View();
    }

    [HttpGet]
    public IActionResult RetetePeCategorii(string? categorie)
    {
        var utilizatorId = GetCurrentUserId();
        if (utilizatorId == null)
        {
            return RedirectToAction("Login", "Utilizator");
        }
        var retete=reteteServices.GetRetete().Where(r => r.Categorie == categorie).ToList();
        ViewBag.Categorie=categorie;
        return View(retete);
    }
}