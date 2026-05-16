using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace GestionDeStock.Models;

public class Caissier : Utilisateur
{
    [Required]
    [Display(Name = "Code d'authentification")]
    public string CodeAuth { get; set; } = string.Empty;

    public List<Demande> Demandes { get; set; } = new List<Demande>();
    public List<Vente> Ventes { get; set; } = new List<Vente>();
}