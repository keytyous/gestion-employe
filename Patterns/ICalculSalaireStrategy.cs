namespace GestionEmployes.Patterns;
public interface ICalculSalaireStrategy
{
    decimal CalculerSalaire(Employe employe);
}