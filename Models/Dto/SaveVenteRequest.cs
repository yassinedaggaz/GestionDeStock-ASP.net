namespace GestionDeStock.Models.Dto;

public class SaveVenteRequest
{
    public int NumTel { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string Prenom { get; set; } = string.Empty;
    public List<ProduitVendu> Produits { get; set; } = new();
}
