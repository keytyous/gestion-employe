using GestionEmployes.Dtos;
using GestionEmployes.Entities;
namespace GestionEmployes.Patterns;

public class EmployeFactory
{
    public static Employe CreateEmploye(EmployeCreateDto employedto)
    {
        Employe employe = employedto.Type switch
        {
            TypeEmploye.Developpeur => new Developpeur(new CalculSalaireDeveloppeur()) {
                LangagePrincipal = employedto.LangagePrincipal,
                Niveau = employedto.Niveau
            } ,
            TypeEmploye.Manager => new Manager(new CalculSalaireManager()) {
                Prime = employedto.Prime
            },
            TypeEmploye.Stagiaire => new Stagiaire(new CalculSalaireStagiaire()){
                Ecole = employedto.Ecole,
                DureeMois = employedto.DureeMois
            },
            _ => throw new ArgumentException("Type d'employé inconnu")
        };
        employe.Nom = employedto.Nom;
        employe.Prenom = employedto.Prenom;
        employe.SalaireBase = employedto.SalaireBase;
        employe.DepartementId = employedto.DepartementId;
        employe.Email = employedto.Email;
        return employe
        ;
    }
}