using System;
using System.Collections.Generic;
using System.Text;

namespace Test4
{
    public class Synthetiseur
    {
        public const int MAX_NOTES = 6;

        public static List<string> Partition = [];

        public static int ObtenirFrequence(string note)
        {
            switch(note)
            {
                case "do": return 262;
                case "re": return 294;
                case "mi": return 330;
                case "fa": return 349;
                case "sol": return 392;
                case "la": return 440;
                case "si": return 494;
                default: return 0;
            }
        }

        public static void JouerPartition()
        {
            Console.WriteLine("--- PARTITION --");

            foreach(string note in Partition)
            {
                int freq = ObtenirFrequence(note);

                Console.WriteLine($"{note}-{freq}");

                Console.Beep(freq, 300);
            }
        }
    }
}
