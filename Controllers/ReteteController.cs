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
    public IActionResult Index()
    {
        var retete = reteteServices.GetRetete();
        ViewBag.UserId=GetCurrentUserId();
        ViewBag.UserName=HttpContext.Session.GetString("UserName");
        return View(retete);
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
            Response.StatusCode = (int)System.Net.HttpStatusCode.BadRequest;
            return PartialView(reteta);
        }
        reteteServices.AddRetete(reteta,utilizatorId.Value);
        return RedirectToAction(nameof(Index));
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
            Response.StatusCode = (int)System.Net.HttpStatusCode.BadRequest;
            return PartialView(reteta);
        }
        var retetaExistenta = reteteServices.GetRetete().FirstOrDefault(r => r.Id == reteta.Id);
        if(retetaExistenta==null || retetaExistenta.UtilizatorId!=utilizatorId)
        {
            return RedirectToAction(nameof(Index));
        }
        reteteServices.UpdateRetete(reteta);

        return RedirectToAction(nameof(Index));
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
            return RedirectToAction(nameof(Index));
        }
        reteteServices.DeleteRetete(id);

        return RedirectToAction(nameof(Index));
    }
}