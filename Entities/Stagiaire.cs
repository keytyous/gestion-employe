using GestionEmployes.Patterns ;
namespace GestionEmployes.Entities;
public class Stagiaire (ICalculSalaireStrategy strategy) : Employe(strategy)
{
    public string Ecole { get; set; } = string.Empty;
    public override TypeEmploye Type => TypeEmploye.Stagiaire;
    public int DureeMois { get; set; }

   
}
