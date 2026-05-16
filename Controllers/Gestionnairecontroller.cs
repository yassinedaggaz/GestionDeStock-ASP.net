using GestionDeStock.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionDeStock.Controllers;

public class GestionnaireController : Controller
{
    private readonly AppDbContext _context;

    public GestionnaireController(AppDbContext context)
    {
        _context = context;
    }

    private IActionResult? VerifierSession()
    {
        if (HttpContext.Session.GetString("UserRole") != "Gestionnaire")
            return RedirectToAction("Index", "Login");
        return null;
    }

    // GET /Gestionnaire - Dashboard
    public IActionResult Index()
    {
        var redirect = VerifierSession();
        if (redirect != null) return redirect;

        var totalProduits = _context.Produits.Count();
        var totalVentes = _context.Ventes.Count();
        var totalClients = _context.Clients.Count();
        var chiffreAffaires = _context.Ventes.Sum(v => (decimal?)v.Prix) ?? 0;
        var stockBas = _context.Produits.Where(p => p.Stock < 10).Count();

        ViewBag.TotalProduits = totalProduits;
        ViewBag.TotalVentes = totalVentes;
        ViewBag.TotalClients = totalClients;
        ViewBag.ChiffreAffaires = chiffreAffaires;
        ViewBag.StockBas = stockBas;

        return View();
    }

    // GET /Gestionnaire/Produits
    public IActionResult Produits(string? search)
    {
        var redirect = VerifierSession();
        if (redirect != null) return redirect;

        var produits = _context.Produits.AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
            produits = produits.Where(p => p.Name.Contains(search) || p.Description.Contains(search));

        ViewBag.Search = search;
        return View(produits.OrderBy(p => p.Name).ToList());
    }

    // GET /Gestionnaire/AjouterProduit
    public IActionResult AjouterProduit()
    {
        var redirect = VerifierSession();
        if (redirect != null) return redirect;
        return View(new Produit());
    }

    // POST /Gestionnaire/AjouterProduit
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult AjouterProduit(Produit produit)
    {
        var redirect = VerifierSession();
        if (redirect != null) return redirect;

        if (ModelState.IsValid)
        {
            _context.Produits.Add(produit);
            _context.SaveChanges();
            TempData["Success"] = $"Produit \"{produit.Name}\" ajouté avec succès.";
            return RedirectToAction("Produits");
        }
        return View(produit);
    }

    // GET /Gestionnaire/EditerProduit/5
    public IActionResult EditerProduit(int id)
    {
        var redirect = VerifierSession();
        if (redirect != null) return redirect;

        var produit = _context.Produits.Find(id);
        if (produit == null) return NotFound();
        return View(produit);
    }

    // POST /Gestionnaire/EditerProduit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult EditerProduit(Produit produit)
    {
        var redirect = VerifierSession();
        if (redirect != null) return redirect;

        if (ModelState.IsValid)
        {
            _context.Produits.Update(produit);
            _context.SaveChanges();
            TempData["Success"] = $"Produit \"{produit.Name}\" modifié avec succès.";
            return RedirectToAction("Produits");
        }
        return View(produit);
    }

    // POST /Gestionnaire/SupprimerProduit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult SupprimerProduit(int id)
    {
        var redirect = VerifierSession();
        if (redirect != null) return redirect;

        var produit = _context.Produits.Find(id);
        if (produit != null)
        {
            _context.Produits.Remove(produit);
            _context.SaveChanges();
            TempData["Success"] = "Produit supprimé.";
        }
        return RedirectToAction("Produits");
    }

    // GET /Gestionnaire/Ventes
    public IActionResult Ventes()
    {
        var redirect = VerifierSession();
        if (redirect != null) return redirect;

        var ventes = _context.Ventes
            .Include(v => v.Client)
            .Include(v => v.Caissier)
            .Include(v => v.VenteProduits).ThenInclude(vp => vp.Produit)
            .OrderByDescending(v => v.DateHeure)
            .ToList();

        return View(ventes);
    }

    // GET /Gestionnaire/Demandes
    public IActionResult Demandes()
    {
        var redirect = VerifierSession();
        if (redirect != null) return redirect;

        var demandes = _context.Demandes
            .Include(d => d.Caissier)
            .OrderByDescending(d => d.IdDemande)
            .ToList();

        return View(demandes);
    }

    // POST /Gestionnaire/RepondreDemande
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult RepondreDemande(int idDemande, string reponse)
    {
        var redirect = VerifierSession();
        if (redirect != null) return redirect;

        var demande = _context.Demandes.Find(idDemande);
        if (demande != null)
        {
            demande.Reponse = reponse;
            _context.SaveChanges();
            TempData["Success"] = "Réponse envoyée.";
        }
        return RedirectToAction("Demandes");
    }

    // GET /Gestionnaire/Clients
    public IActionResult Clients()
    {
        var redirect = VerifierSession();
        if (redirect != null) return redirect;

        var clients = _context.Clients
            .Include(c => c.Ventes)
            .OrderBy(c => c.Nom)
            .ToList();
        return View(clients);
    }
}