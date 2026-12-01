using AutoNova.Creation.Parametres;

namespace AutoNova.Creation.Financement;

public record Proposition(string Client, string Financement, int DureeMois, decimal Mensualite, decimal CoutTotal);

// Partie A.1 : le créateur (Creator)
public abstract class Conseiller
{
    // Méthode de fabrique : chaque conseiller concret décide QUEL financement créer.
    // abstract  -> chaque sous-classe est obligée de la fournir ;
    // protected -> c'est un détail interne, le client ne l'appelle pas directement.
    protected abstract IFinancement CreerFinancement();

    // Le calcul de la proposition est toujours le même : il est écrit une seule fois ici.
    // Pas de "virtual" : en C#, une méthode n'est pas redéfinissable par défaut,
    // donc aucune sous-classe ne peut changer l'algorithme.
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

// Partie A.2 : les créateurs concrets (ConcreteCreator)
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
