# Test 4 — Synthétiseur

Écrivez un programme qui enregistre une mélodie d'au plus **6 notes**, puis affiche la partition.

Respectez les textes exactement, casse comprise.

## Les notes

| Note | Fréquence (`Hz`) |
| :--- | ---: |
| `do` | 262 |
| `re` | 294 |
| `mi` | 330 |
| `fa` | 349 |
| `sol` | 392 |
| `la` | 440 |
| `si` | 494 |

## Classe `Synthetiseur` (`Synthetiseur.cs`)

Dans le même `namespace` que `Program`, créez la classe `Synthetiseur` avec :

- `MAX_NOTES` : constante qui vaut `6` ;
- `Partition` : `List<string>` vide au départ ;
- `ObtenirFrequence(string note)` : retourne la fréquence avec un `switch` (`0` dans `default`) ;
- `JouerPartition()` : affiche `--- PARTITION ---`, puis chaque note et sa fréquence avec un `foreach`.

## Déroulement (`Program.cs`)

Un **`do-while`** demande des notes tant que `Partition` en compte moins de `MAX_NOTES` :

```text
Entrez une note (ou stop): 
```

| Saisie | Effet |
| :--- | :--- |
| `stop` | Quitter la boucle. |
| Note inconnue | Afficher `Note inconnue`, puis passer directement à l'itération suivante. |
| Note valide | Ajouter à `Partition` et afficher `Note do ajoutée`. |

Après la boucle, appelez `JouerPartition()`.

## Exemple

```text
Entrez une note (ou stop): do
Note do ajoutée
Entrez une note (ou stop): allo
Note inconnue
Entrez une note (ou stop): mi
Note mi ajoutée
Entrez une note (ou stop): sol
Note sol ajoutée
Entrez une note (ou stop): stop
--- PARTITION ---
do (262 Hz)
mi (330 Hz)
sol (392 Hz)
```

## Fichiers à remettre

Faites un **push** sur votre dépôt *Classroom50* avec `Program.cs` (nom et prénom en haut) et `Synthetiseur.cs`.

## Bonus — Jouer le son

Faites d'abord un **commit** et un **push** de votre version fonctionnelle.

Dans `JouerPartition()`, faites jouer chaque note (`300` ms) après l'avoir affichée :

```csharp
Console.Beep(frequence, 300);
```

## Critères d’évaluation — 10 points

| Critère | Points |
| --- | ---: |
| Identification : nom et prénom dans `Program.cs` | 1 |
| Classe `Synthetiseur` (`Synthetiseur.cs`, `namespace`, `public static`) | 2 |
| `ObtenirFrequence` (`switch`) et `JouerPartition` (`foreach`) | 3 |
| Boucle d’enregistrement (`do-while`, `break`, `continue`) | 2 |
| Lisibilité : noms clairs (variables, méthodes) et indentation | 2 |
| **Total** | **10** |
| **Bonus** — jouer les notes avec `Console.Beep` | **+1** |

Un programme qui ne compile pas ne reçoit pas les points de fonctionnement. La note maximale est **10**.