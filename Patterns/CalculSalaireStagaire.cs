namespace GestionEmployes.Patterns;
public class CalculSalaireStagiaire : ICalculSalaireStrategy
{
    public decimal CalculerSalaire(Employe employe)
    {
        if (employe is Stagiaire)
        {
            return AppConfig.Instance.IndemniteStagiaire; // Salaire fixe pour les stagiaires
        }
        throw new ArgumentException("L'employé n'est pas un stagiaire.");
    }
}