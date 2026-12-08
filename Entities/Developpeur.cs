using GestionEmployes.Patterns ;
namespace GestionEmployes.Entities;


public class Developpeur(ICalculSalaireStrategy strategy) : Employe(strategy)
{
    
    public override TypeEmploye Type => TypeEmploye.Developpeur;
    public string LangagePrincipal { get; set; } = string.Empty;

    public int Niveau { get; set; }

   
}
