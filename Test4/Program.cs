using System.Collections.Concurrent;

namespace Test4
{
    public class Program
    {
        static void Main(string[] args)
        {
            do
            {
                Console.Write("Entrez une note (ou stop): ");
                string entree = Console.ReadLine().Trim();

                if (entree == "stop")
                {
                    break;
                }
                else if (Synthetiseur.ObtenirFrequence(entree) == 0)
                {
                    continue;
                }
                else
                {
                    Synthetiseur.Partition.Add(entree);
                    Console.WriteLine("Note " + entree + " ajoutée");
                }

            } while (Synthetiseur.Partition.Count < Synthetiseur.MAX_NOTES);

            Synthetiseur.JouerPartition();
        }
    }
}
