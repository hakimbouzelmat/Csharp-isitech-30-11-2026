namespace AutoNova.Creation.Financement;

public interface IFinancement
{
    string Nom { get; }
    int DureeMois { get; }
    decimal Mensualite(decimal montantTtc);
    decimal CoutTotal(decimal montantTtc);
}

public class PaiementComptant : IFinancement
{
    public string Nom => "Comptant";
    public int DureeMois => 0;
    public decimal Mensualite(decimal montantTtc) => 0m;
    public decimal CoutTotal(decimal montantTtc) => montantTtc;
}

public class CreditClassique(decimal tauxAnnuel, int dureeMois) : IFinancement
{
    public string Nom => $"Crédit {dureeMois} mois";
    public int DureeMois => dureeMois;
    public decimal CoutTotal(decimal montantTtc) => Math.Round(montantTtc * (1 + tauxAnnuel * dureeMois / 12m), 2);
    public decimal Mensualite(decimal montantTtc) => Math.Round(CoutTotal(montantTtc) / dureeMois, 2);
}

public class LocationAvecOptionAchat : IFinancement
{
    private const int Duree = 36;
    private const decimal TauxLoyer = 0.022m;        
    private const decimal TauxOptionAchat = 0.40m;   

    public string Nom => $"LOA {Duree} mois";
    public int DureeMois => Duree;

    public decimal Mensualite(decimal montantTtc) => Math.Round(montantTtc * TauxLoyer, 2);

    public decimal CoutTotal(decimal montantTtc) =>
        Duree * Mensualite(montantTtc) + Math.Round(montantTtc * TauxOptionAchat, 2);
}
