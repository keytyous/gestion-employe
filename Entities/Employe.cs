using GestionEmployes.Patterns ;
namespace GestionEmployes.Entities;
public abstract class Employe(ICalculSalaireStrategy calculSalaireStrategy)
{
    // protected ICalculSalaireStrategy _calculSalaireStrategy;
    // protected Employe(ICalculSalaireStrategy calculSalaireStrategy)
    // {
    //     _calculSalaireStrategy = calculSalaireStrategy;
    // }

   public int Id { get; set; }
    public string Matricule { get; set; } = string.Empty;
    public abstract TypeEmploye Type { get;  }

    public string Nom { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public decimal SalaireBase { get; set; }

    
    public int DepartementId { get; set; }


    public Departement? Departement { get; set; }

  
    public  decimal CalculerSalaire()
    {
        return calculSalaireStrategy.CalculerSalaire(this);
    }
}
