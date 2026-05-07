namespace Text_Based_Adventure_C_
{
    internal class Program
    {
        /* 
        PLAN:
        Setting:Dinosaurus  Apocalypse
        Genre: Actie, Thriller, Survival
        Unieke Functie(s):HondDino Companion Mechanic(verzorgen, trainen, etc), Vecht Systeem, Inventory, Looting zoals een extraction shooter(Ambitieus).
        Immersive storytelling
        Goede Uitleg
        Speler status Systeem: Gezondheid, score, karma, status effects(bleeding, freezing, burning, etc)
        Meerdere eindes gebaseeerd op de keuzes en speelstijl van de speler
        Unieke soort "looming" vijand, Misschien een biologisch veranderde T-rex
        Alle interactie verloopt via de command line
        Een duidelijke tekstuele gebruikersinterface met consistente menu’s
        Bij ongeldige invoer krijgt de speler een duidelijke foutmelding zonder dat het spel crasht
        
        Verplichte technieken:
        Gebruik van meerdere klassen en objecten
        Duidelijke methodes met één verantwoordelijkheid
        Gebruik van Lists, arrays of Dictionaries
        Toepassing van overerving(bijv. base class en afgeleide classes)
        Encapsulatie met access modifiers(public, private, etc.)
        Gebruik van control structures zoals if, switch, while, for en/of foreach
        */

        static void Main(string[] args)
        {
            Console.WriteLine("=== Dinosaurus Apocalypse ===");
            Console.Write("Enter your name: ");

            string? playerName = Console.ReadLine();

            Player player = new Player(playerName);

            player.AddItem("Medkit");
            player.AddScore(10);
            player.ChangeKarma(5);

            player.ShowStatus();
        }
    }
}
