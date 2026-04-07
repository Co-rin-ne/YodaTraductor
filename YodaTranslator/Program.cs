using System.Reflection.Metadata.Ecma335;
using System.Runtime.InteropServices.Marshalling;
using YodaTraducteur;

class Programme
{
    static void Main(string[] args)
    {
        Traducteur traducteur = new Traducteur();
        string phraseATraduire;

        if(args.Length > 0)
        {
            phraseATraduire = args[0];
        }
        else
        {
            Console.WriteLine("Padawan, ta phrase à traduire tu donneras :");
            phraseATraduire = Console.ReadLine() ?? string.Empty;
        }

        try
        {
            string traduction = traducteur.Traduire(phraseATraduire);
            Console.WriteLine($"Traduction : {traduction}");
        }
        catch(ForceObscureDetecteeException ex)
        {
            Console.WriteLine($"La Force obscure détectée ! {ex.Message}");
        }
    }
}
