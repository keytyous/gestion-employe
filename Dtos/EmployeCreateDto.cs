namespace GestionEmployes.Dtos;
public class EmployeCreateDto
{
    public  TypeEmploye Type { get; set;  }
    public string Nom { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public decimal SalaireBase { get; set; }
    public int DepartementId { get; set; }
    //champs des classes filles
    public string? LangagePrincipal { get; set; } 
    public int? Niveau { get; set; }
    public decimal? Prime { get; set; }
    public string? Ecole { get; set; } 
    public int? DureeMois { get; set; }

}