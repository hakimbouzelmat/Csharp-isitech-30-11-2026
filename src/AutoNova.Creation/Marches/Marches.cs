using AutoNova.Creation.Domaine;

namespace AutoNova.Creation.Marches;

public interface IMarche
{
}

public class MarcheFrance : IMarche
{
}

public class MarcheSuisse : IMarche
{
}

#pragma warning disable CS9113 
public class Vitrine(IMarche marche)
#pragma warning restore CS9113
{
    public string PrixAffiche(Modele modele) => throw new NotImplementedException();
}
