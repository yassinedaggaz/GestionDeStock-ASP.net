using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionDeStock.Models;

public class Demande
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int IdDemande { get; set; }

    [Required]
    [Display(Name = "Message")]
    public string Message { get; set; } = string.Empty;

    [Display(Name = "Réponse")]
    public string? Reponse { get; set; }

    public int IdCaissier { get; set; }

    [ForeignKey("IdCaissier")]
    public Caissier? Caissier { get; set; }
}