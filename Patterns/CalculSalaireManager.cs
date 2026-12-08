namespace GestionEmployes.Patterns;
public class CalculSalaireManager: ICalculSalaireStrategy
{
    public decimal CalculerSalaire(Employe employe)
    {
        if (employe is Manager manager)
        {
            int EffectifEquipe = manager.Departement?.Employes.Count ?? 0;
            return manager.SalaireBase + (manager.Prime + AppConfig.Instance.PrimeParEmploye * EffectifEquipe);
        }
        throw new ArgumentException("L'employé n'est pas un manager.");
    }
}