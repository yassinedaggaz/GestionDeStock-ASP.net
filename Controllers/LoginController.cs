using Microsoft.AspNetCore.Mvc;

namespace GestionDeStock.Controllers;

public class LoginController : Controller
{
    private readonly AppDbContext _context;

    public LoginController(AppDbContext context)
    {
        _context = context;
    }

    // GET /Login
    public IActionResult Index()
    {
        if (HttpContext.Session.GetString("UserRole") == "Caissier")
            return RedirectToAction("Index", "Caissier");
        if (HttpContext.Session.GetString("UserRole") == "Gestionnaire")
            return RedirectToAction("Index", "Gestionnaire");

        return View();
    }

    // POST /Login/Login
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Login(string codeAuth)
    {
        if (string.IsNullOrWhiteSpace(codeAuth))
        {
            ViewBag.Error = "Veuillez entrer votre code d'authentification.";
            return View("Index");
        }

        var caissier = _context.Caissiers.FirstOrDefault(c => c.CodeAuth == codeAuth);
        if (caissier != null)
        {
            HttpContext.Session.SetInt32("UserId", caissier.Id);
            HttpContext.Session.SetString("UserNom", $"{caissier.Prenom} {caissier.Nom}");
            HttpContext.Session.SetString("UserRole", "Caissier");
            return RedirectToAction("Index", "Caissier");
        }

        var gestionnaire = _context.GestionnairesDeStock.FirstOrDefault(g => g.CodeAuth == codeAuth);
        if (gestionnaire != null)
        {
            HttpContext.Session.SetInt32("UserId", gestionnaire.Id);
            HttpContext.Session.SetString("UserNom", $"{gestionnaire.Prenom} {gestionnaire.Nom}");
            HttpContext.Session.SetString("UserRole", "Gestionnaire");
            return RedirectToAction("Index", "Gestionnaire");
        }

        ViewBag.Error = "Code d'authentification invalide.";
        return View("Index");
    }

    // GET /Login/Logout
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Index");
    }
}