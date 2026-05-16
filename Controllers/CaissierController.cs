using GestionDeStock.Models;
using GestionDeStock.Models.Dto;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionDeStock.Controllers;

public class CaissierController : Controller
{
    private readonly AppDbContext _context;

    public CaissierController(AppDbContext context)
    {
        _context = context;
    }

    private IActionResult? VerifierSession()
    {
        if (HttpContext.Session.GetString("UserRole") != "Caissier")
            return RedirectToAction("Index", "Login");
        return null;
    }

    // GET /Caissier - Page principale du caissier (nouvelle vente)
    public IActionResult Index()
    {
        var redirect = VerifierSession();
        if (redirect != null) return redirect;

        return View();
    }

    // GET /Caissier/Ventes - Historique des ventes du caissier
    public IActionResult Ventes()
    {
        var redirect = VerifierSession();
        if (redirect != null) return redirect;

        int caisssierId = HttpContext.Session.GetInt32("UserId") ?? 0;

        var ventes = _context.Ventes
            .Include(v => v.Client)
            .Include(v => v.VenteProduits)
                .ThenInclude(vp => vp.Produit)
            .Where(v => v.IdCaissier == caisssierId)
            .OrderByDescending(v => v.DateHeure)
            .ToList();

        return View(ventes);
    }

    // GET /Caissier/Demandes - Mes demandes
    public IActionResult Demandes()
    {
        var redirect = VerifierSession();
        if (redirect != null) return redirect;

        int caisssierId = HttpContext.Session.GetInt32("UserId") ?? 0;
        var demandes = _context.Demandes
            .Where(d => d.IdCaissier == caisssierId)
            .OrderByDescending(d => d.IdDemande)
            .ToList();

        return View(demandes);
    }

    // POST /Caissier/EnvoyerDemande
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult EnvoyerDemande(string message)
    {
        var redirect = VerifierSession();
        if (redirect != null) return redirect;

        int caisssierId = HttpContext.Session.GetInt32("UserId") ?? 0;

        if (!string.IsNullOrWhiteSpace(message))
        {
            _context.Demandes.Add(new Demande
            {
                Message = message,
                IdCaissier = caisssierId
            });
            _context.SaveChanges();
            TempData["Success"] = "Demande envoyée avec succès.";
        }

        return RedirectToAction("Demandes");
    }

    // AJAX: GET /Caissier/GetProduit?id=1
    [HttpGet]
    public IActionResult GetProduit(int id)
    {
        var produit = _context.Produits.Find(id);
        if (produit == null)
            return Json(new { success = false, message = "Produit introuvable." });

        return Json(new
        {
            success = true,
            idProduit = produit.IdProduit,
            name = produit.Name,
            description = produit.Description,
            stock = produit.Stock,
            prix = produit.Prix
        });
    }

    // AJAX: GET /Caissier/VerifClient?numTel=12345678
    [HttpGet]
    public IActionResult VerifClient(int numTel)
    {
        var client = _context.Clients.FirstOrDefault(c => c.NumTel == numTel);
        if (client == null)
            return Json(new { found = false });

        return Json(new
        {
            found = true,
            nom = client.Nom,
            prenom = client.Prenom
        });
    }

    // AJAX: POST /Caissier/SaveVente
    [HttpPost]
    public IActionResult SaveVente([FromBody] SaveVenteRequest request)
    {
        var redirect = VerifierSession();
        if (redirect != null) return Json(new { success = false, message = "Session expirée." });

        if (request == null || request.Produits == null || !request.Produits.Any())
            return Json(new { success = false, message = "Aucun produit dans la vente." });

        try
        {
            // Gérer le client
            var client = _context.Clients.FirstOrDefault(c => c.NumTel == request.NumTel);
            if (client == null)
            {
                client = new Client
                {
                    NumTel = request.NumTel,
                    Nom = request.Nom,
                    Prenom = request.Prenom
                };
                _context.Clients.Add(client);
                _context.SaveChanges();
            }

            int caisssierId = HttpContext.Session.GetInt32("UserId") ?? 0;

            // Créer la vente
            var vente = new Vente
            {
                DateHeure = DateTime.Now,
                IdClient = client.Id,
                IdCaissier = caisssierId,
                Prix = request.Produits.Sum(p => p.PrixTotal)
            };
            _context.Ventes.Add(vente);
            _context.SaveChanges();

            // Ajouter les produits de la vente et mettre à jour le stock
            foreach (var p in request.Produits)
            {
                _context.VenteProduits.Add(new VenteProduit
                {
                    IdVente = vente.IdVente,
                    IdProduit = p.IdProduit,
                    Quantite = p.Stock
                });

                var produitDb = _context.Produits.Find(p.IdProduit);
                if (produitDb != null)
                    produitDb.Stock -= p.Stock;
            }
            _context.SaveChanges();

            return Json(new { success = true, message = "Vente enregistrée avec succès !" });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = $"Erreur : {ex.Message}" });
        }
    }
}

/*public class SaveVenteRequest
{
    public int NumTel { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string Prenom { get; set; } = string.Empty;
    public List<ProduitVendu> Produits { get; set; } = new();
}*/