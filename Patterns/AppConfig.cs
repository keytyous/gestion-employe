namespace GestionEmployes.Patterns;
public sealed class AppConfig
{
    // private static readonly AppConfig? _instance;

    // private AppConfig()
    // {
    //     // Private constructor to prevent instantiation from outside
    // }
    // public static AppConfig Instance
    // {
    //     get
    //     {
    //         if (_instance == null)
    //         {
    //             _instance = new AppConfig();
    //         }
    //         return _instance;
    //     }
    // }
    private static readonly Lazy<AppConfig> _instance = new(() => new AppConfig());
    public static AppConfig Instance => _instance.Value;
    private AppConfig() { }
    public decimal PrimeParEmploye { get; } = 10_000m;
     public decimal TauxParNiveau { get; } = 0.05m;
     public decimal IndemniteStagiaire { get; } = 75_000m;


    



}