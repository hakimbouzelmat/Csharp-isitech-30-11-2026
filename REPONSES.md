# TP 1 · Réponses

Binôme :

## Partie A · Factory Method

1. Diagramme de classes et participants :

```mermaid
classDiagram
  class Conseiller {
    <<abstract>>
    +Proposer(client, montantTtc) Proposition
    #CreerFinancement()* IFinancement
  }
  class ConseillerParticulier {
    #CreerFinancement() IFinancement
  }
  class ConseillerSociete {
    -parametres : IParametresVente
    #CreerFinancement() IFinancement
  }
  class ConseillerLoa {
    #CreerFinancement() IFinancement
  }
  class IFinancement {
    <<interface>>
    +Nom : string
    +DureeMois : int
    +Mensualite(montantTtc) decimal
    +CoutTotal(montantTtc) decimal
  }
  class PaiementComptant
  class CreditClassique
  class LocationAvecOptionAchat

  Conseiller <|-- ConseillerParticulier
  Conseiller <|-- ConseillerSociete
  Conseiller <|-- ConseillerLoa
  IFinancement <|.. PaiementComptant
  IFinancement <|.. CreditClassique
  IFinancement <|.. LocationAvecOptionAchat
  Conseiller ..> IFinancement : utilise
  ConseillerParticulier ..> PaiementComptant : crée
  ConseillerSociete ..> CreditClassique : crée
  ConseillerLoa ..> LocationAvecOptionAchat : crée
  ConseillerSociete --> IParametresVente
```

| Participant | Classe(s) |
|---|---|
| Creator | `Conseiller` (déclare la méthode de fabrique `CreerFinancement()` et l'utilise dans `Proposer`) |
| ConcreteCreator | `ConseillerParticulier`, `ConseillerSociete`, `ConseillerLoa` |
| Product | `IFinancement` |
| ConcreteProduct | `PaiementComptant`, `CreditClassique`, `LocationAvecOptionAchat` |

2. Pour ajouter la LOA, on a seulement **ajouté du code** : la classe `LocationAvecOptionAchat` (dans `Financements.cs`) et la classe `ConseillerLoa` (dans `Conseillers.cs`). Aucune classe existante n'a été modifiée : ni `Conseiller.Proposer`, ni les autres conseillers, ni les autres financements, ni le code client qui manipule des `Conseiller`. C'est le **principe ouvert/fermé (O de SOLID)** : le code est ouvert à l'extension (un nouveau financement = une nouvelle paire de classes) mais fermé à la modification (l'algorithme de `Proposer` n'est jamais retouché). On peut citer aussi l'inversion des dépendances (D) : `Conseiller` ne dépend que de l'abstraction `IFinancement`, jamais d'une classe concrète.

3. La méthode de fabrique est un **détail d'implémentation** de l'algorithme `Proposer` ; elle ne fait pas partie du contrat offert au client. En la rendant `protected` :
   - le client ne peut passer que par `Proposer`, donc chaque proposition passe forcément par le calcul commun (impossible de court-circuiter l'algorithme) ;
   - les sous-classes, elles, peuvent la redéfinir (ce que `private` interdirait, et `private abstract` ne compile d'ailleurs pas) ;
   - on garde l'interface publique minimale (encapsulation) : on peut changer la manière de créer le financement sans casser le code client.

## Partie B · Builder

4.

| Participant | Classe(s) |
|---|---|
| Builder | `IConfigurateur<TResultat>` |
| ConcreteBuilder | `ConfigurationBuilder` (et `FicheTexteBuilder`, pas fini) |
| Director | `Packs` |
| Product | `Configuration` |

5. Normalement rien, car Packs travaille avec l'interface IConfigurateur et pas avec ConfigurationBuilder directement. (pas eu le temps de finir FicheTexteBuilder pour vérifier)

6. C'est le ConfigurationBuilder qui refuse, dans Resultat(), parce que l'attelage est réservé aux automobiles. Le directeur ne fait qu'enchaîner les étapes, ce n'est pas son rôle de connaître les règles des options.

## Partie C · Singleton

Version naïve : nombre d'instances créées, et explication :

7.

8.

## Bonus · Abstract Factory

9.
