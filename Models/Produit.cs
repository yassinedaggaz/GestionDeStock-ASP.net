using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionDeStock.Models;

public class Produit
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int IdProduit { get; set; }

    [Required]
    [Display(Name = "Nom du produit")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Description")]
    public string Description { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Stock disponible")]
    public int Stock { get; set; }

    [Required]
    [Display(Name = "Prix unitaire (DT)")]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Prix { get; set; }

    public string AfficherProduit()
    {
        return $"Nom : {Name}\nDescription : {Description}\nPrix : {Prix} DT\nStock : {Stock}";
    }
}