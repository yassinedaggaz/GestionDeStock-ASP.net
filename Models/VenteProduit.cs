using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionDeStock.Models;


public class VenteProduit
{
    public int IdVente { get; set; }
    [ForeignKey("IdVente")]
    public Vente? Vente { get; set; }

    public int IdProduit { get; set; }

    [ForeignKey("IdProduit")]
    public Produit? Produit { get; set; }

    [Required]
    [Display(Name = "Quantité")]
    public int Quantite { get; set; }
}
