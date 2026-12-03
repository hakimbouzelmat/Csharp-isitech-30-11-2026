using AutoNova.Creation.Configurateur;
using AutoNova.Creation.Financement;
using AutoNova.Creation.Parametres;
using Microsoft.Extensions.DependencyInjection;

namespace AutoNova.Creation;

public static class Composition
{
   
    public static IServiceCollection AjouterAutoNova(this IServiceCollection services)
    {
        return services;
    }
}
