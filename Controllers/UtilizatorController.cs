namespace QuickRecipesApp.Controllers;

using Microsoft.AspNetCore.Mvc;
using QuickRecipesApp.Models;
using QuickRecipesApp.Services.Abstractions;

public class UtilizatorController(IUtilizatorServices utilizatorServices) : Controller
{
    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Register(RegisterRecord model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        bool esteInregistrat = utilizatorServices.VerifyRegister(model);

        if (esteInregistrat)
        {
            var user = utilizatorServices.VerifyLogin(new LoginRecord
            {
                Nume = model.Nume,
                Parola = model.Parola
            });

            if (user != null)
            {
                HttpContext.Session.SetString("UserId", user.Id.ToString());
                HttpContext.Session.SetString("UserName", user.Nume);
            }

            return RedirectToAction("Index", "Retete");
        }

        ViewBag.Error = "Numele exista deja sau parolele nu coincid.";
        return View(model);
    }

    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Login(LoginRecord model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = utilizatorServices.VerifyLogin(model);

        if (user == null)
        {
            ViewBag.Error = "Nume sau parola incorecta.";
            return View(model);
        }

        HttpContext.Session.SetString("UserId", user.Id.ToString());
        HttpContext.Session.SetString("UserName", user.Nume);

        return RedirectToAction("Index", "Retete");
    }

    [HttpGet]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction(nameof(Login));
    }
}
