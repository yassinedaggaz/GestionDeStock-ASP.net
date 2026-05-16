namespace GestionDeStock.Models;

public class Client : Utilisateur
{
    public List<Vente> Ventes { get; set; } = new List<Vente>();
}