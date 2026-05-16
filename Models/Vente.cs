using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionDeStock.Models;

public class Vente
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int IdVente { get; set; }

    [Required]
    [Display(Name = "Date et heure")]
    public DateTime DateHeure { get; set; }

    [Required]
    [Display(Name = "Prix total (DT)")]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Prix { get; set; }

    public List<VenteProduit> VenteProduits { get; set; } = new List<VenteProduit>();

    public int IdClient { get; set; }
    [ForeignKey("IdClient")]
    public Client? Client { get; set; }

    public int IdCaissier { get; set; }
    [ForeignKey("IdCaissier")]
    public Caissier? Caissier { get; set; }
}