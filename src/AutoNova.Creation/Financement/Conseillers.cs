using AutoNova.Creation.Parametres;

namespace AutoNova.Creation.Financement;

public record Proposition(string Client, string Financement, int DureeMois, decimal Mensualite, decimal CoutTotal);


public abstract class Conseiller
{

    protected abstract IFinancement CreerFinancement();

    public Proposition Proposer(string client, decimal montantTtc)
    {
        IFinancement financement = CreerFinancement();

        return new Proposition(
            client,
            financement.Nom,
            financement.DureeMois,
            financement.Mensualite(montantTtc),
            financement.CoutTotal(montantTtc));
    }
}

public class ConseillerParticulier : Conseiller
{
    protected override IFinancement CreerFinancement() => new PaiementComptant();
}

public class ConseillerSociete(IParametresVente parametres) : Conseiller
{
    private const int DureeCreditMois = 48;

    protected override IFinancement CreerFinancement() =>
        new CreditClassique(parametres.TauxCreditSociete, DureeCreditMois);
}

// Partie A.3
public class ConseillerLoa : Conseiller
{
    protected override IFinancement CreerFinancement() => new LocationAvecOptionAchat();
}
