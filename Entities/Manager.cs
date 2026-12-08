using GestionEmployes.Patterns ;
namespace GestionEmployes.Entities;

public class Manager(ICalculSalaireStrategy strategy) : Employe(strategy)
{
    public decimal Prime { get; set; }
    public override TypeEmploye Type => TypeEmploye.Manager;
   
}
