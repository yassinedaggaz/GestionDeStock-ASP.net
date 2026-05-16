using System.ComponentModel.DataAnnotations;

namespace GestionDeStock.Models;

public class GestionnaireDeStock : Utilisateur
{
    [Required]
    [Display(Name = "Code d'authentification")]
    public string CodeAuth { get; set; } = string.Empty;

    public List<Produit> Produits { get; set; } = new List<Produit>();
}