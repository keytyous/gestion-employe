namespace GestionEmployes.Patterns;
public class CalculSalaireDeveloppeur : ICalculSalaireStrategy
{
    public decimal CalculerSalaire(Employe employe)
    {
        if (employe is Developpeur developpeur)
        {
            return developpeur.SalaireBase * (1 + developpeur.Niveau * AppConfig.Instance.TauxParNiveau);
        }
        throw new ArgumentException("L'employé n'est pas un développeur.");
    }
}