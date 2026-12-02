using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web;

namespace Couteau_Suisse
{
    internal class Program
    {
        static void Main(string[] args)
        {
           

            while (true)
            {
                
                Console.Write("Bienvenue, veuillez choisir une de ces 3 option: \n\n1. Chiffrement en Morse\n2. Conversion entre bases\n3. (A venir) \n0. Quitter \nVotre choix: ");
                string choix = Console.ReadLine();

                if (choix == "1")
                {

                    Console.Write("\n");
                    JouerMorse(ConvertToMorse());
                    Console.Write("\n\n");
                    
                }
                else if (choix == "2")
                {
                    Console.Write("Veillez choisir le type de conversion: \n1. Base 2 -> Base 10 \n2. Base 10 -> Base 2 \n3. Base 16 -> Base 10 \n4. Base 10 -> Base 16 \n3. Base 8 -> Base 10 \n3. Base 10 -> Base 8");
                    Console.Write("\n\nVotre choix: ");
                    string choixConversion = Console.ReadLine();

                    if (choixConversion == "1")
                    {
                        Console.Write($"Le résultat est: {BinaryToDecimal()}\n\n");
                    }
                    else if(choixConversion == "2")
                    {
                        Console.Write($"Le résultat est: {DecimalToBinary()}\n\n");
                    }
                    else if(choixConversion == "3")
                    {
                        Console.Write($"Le résultat est: {HexaToDecimal()}\n\n");
                    }
                    else if (choixConversion == "4")
                    {
                        Console.Write($"Le résultat est: {DecimalToHex()}\n\n");
                    }
                    else if (choixConversion == "5")
                    {

                    }
                    else if (choixConversion == "6")
                    {

                    }
                }
                else if (choix == "3")
                {
                    Console.Write("Choix disponible prochainement");
                }
                else if (choix == "0")
                {
                    Environment.Exit(0);
                }
                else
                {
                    Console.Write("Veuillez choisir 1, 2 ou 3\n");
                }
            }
        }

        //Joue le son de la phrase traduite en morse
        static void JouerMorse(string phrase)
        {
            Console.ForegroundColor = ConsoleColor.Green;

            foreach (char symbole in phrase)
            {

                switch (symbole)
                {
                    case '.': Console.Write(symbole); Console.Beep(800, 200); Thread.Sleep(200); break;
                    case '-': Console.Write(symbole); Console.Beep(800, 750); break;
                    case '/': Console.Write(symbole); Thread.Sleep(1000); break;
                    case ' ': Console.Write(symbole); break;
                }
            }

            Console.ResetColor();
        }

        //Traduit une phrase qu'on entre en morse
        static string ConvertToMorse()
        {

            Console.Clear();
            string phrase = "";

            Console.Write("Veuillez entrer une phrase a coder en morse: ");
            string phraseToTranslate = Console.ReadLine();
            phraseToTranslate = phraseToTranslate.ToUpper();
        
            foreach(char lettre in phraseToTranslate)
            {
                switch(lettre)
                {
                    case 'A': phrase += ".- "; break;
                    case 'B': phrase += "-... "; break;
                    case 'C': phrase += "-.-. "; break;
                    case 'D': phrase += "-.. "; break;
                    case 'E': phrase += ". "; break;
                    case 'F': phrase += "..-. "; break;
                    case 'G': phrase += "--. "; break;
                    case 'H': phrase += ".... "; break;
                    case 'I': phrase += ".. "; break;
                    case 'J': phrase += ".--- "; break;
                    case 'K': phrase += "-.- "; break;
                    case 'L': phrase += ".-.. "; break;
                    case 'M': phrase += "-- "; break;
                    case 'N': phrase += "-. "; break;
                    case 'O': phrase += "--- "; break;
                    case 'P': phrase += ".--. "; break;
                    case 'Q': phrase += "--.- "; break;
                    case 'R': phrase += ".-. "; break;
                    case 'S': phrase += "... "; break;
                    case 'T': phrase += "- "; break;
                    case 'U': phrase += "..- "; break;
                    case 'V': phrase += "...- "; break;
                    case 'W': phrase += ".-- "; break;
                    case 'X': phrase += "-..- "; break;
                    case 'Y': phrase += "-.-- "; break;
                    case 'Z': phrase += "--.. "; break;
                    case ' ': phrase += "/ "; break;
                    case '0': phrase += "----- "; break;
                    case '1': phrase += ".---- "; break;
                    case '2': phrase += "..--- "; break;
                    case '3': phrase += "...-- "; break;
                    case '4': phrase += "....- "; break;
                    case '5': phrase += "..... "; break;
                    case '6': phrase += "-.... "; break;
                    case '7': phrase += "--... "; break;
                    case '8': phrase += "---.. "; break;
                    case '9': phrase += "----. "; break;
                    case '.': phrase += ".-.-.- "; break;
                    case ',': phrase += "--..-- "; break;
                    case '?': phrase += "..--.. "; break;
                    case '!': phrase += "-.-.-- "; break;
                    case ';': phrase += "-.-.-. "; break;
                    case '*': phrase += "-..- "; break;
                    case ':': phrase += "---... "; break;
                    case '/': phrase += "-..-. "; break;
                    case '+': phrase += ".-.-. "; break;
                    case '-': phrase += "-....- "; break;
                    case '=': phrase += "-...- "; break;
                    case '(': phrase += "-.--.- "; break;
                    case ')': phrase += "-.--.- "; break;
                    case '@': phrase += ".--.-. "; break;
                    case '"': phrase += ".-..-. "; break;
                    case '&': phrase += ".-... "; break;
                    case '_': phrase += "..--.- "; break;
                    case '$': phrase += "...-..- "; break;
                    case 'É': phrase += "..-.. "; break;
                    case 'À': phrase += ".--.- "; break;
                    case 'È': phrase += ".-..- "; break;
                    default: Console.ForegroundColor = ConsoleColor.Red; Console.Write($"Le charactère {lettre} à été ignoré.\n"); Console.ResetColor(); break;

                }
            }

            return phrase;

        }

        static double BinaryToDecimal()
        {
            double resultat = 0;

            List<int> binaire = new List<int>();
            Console.Write("Veillez entrer un chiffre a convertir: ");
            string nbrToConvert = Console.ReadLine();
            int puissance = 0;

            foreach(char c in nbrToConvert)
            {
                if(c == 1 || c == 0)
                {
                    int bit = c - '0';
                    binaire.Add(bit);
                }
            }
            
            for(int i = binaire.Count - 1; i >= 0; i--)
            {
                resultat += binaire[i] * (int)Math.Pow(2, puissance);
                puissance++;
            }

            return resultat;
        }

        static string DecimalToBinary()
        {
            int resultat = 0;
            Console.Write("Veillez entrer un chiffre a convertir: ");
            int nbrToConvert = int.Parse(Console.ReadLine());
            List<int> binaire = new List<int>();

            while(nbrToConvert > 0)
            {
                resultat = nbrToConvert % 2;
                nbrToConvert = nbrToConvert / 2;
                binaire.Insert(0, resultat);
            }

            string resultatColle = string.Join("", binaire);
            return resultatColle;
        }

        static int HexaToDecimal()
        {
            Console.Write("Veillez entrer un chiffre a convertir: ");
            string nbrToConvert = Console.ReadLine();
            nbrToConvert = nbrToConvert.ToUpper();
            List<int> hexa = new List<int>();

            foreach(char c in nbrToConvert)
            {
                if (c >= '0' && c <= '9')
                { 
                    int bit = c - '0';
                    hexa.Add(bit);
                }
                else if(c >= 'A' && c <= 'F')
                {
                    hexa.Add(c - 'A' + 10);
                }
            }

            int resultat = 0;

            for(int i = 0;  i < hexa.Count; i++)
            {
                if(i == 0)
                {
                    resultat = hexa[i];
                }

                else 
                {
                    resultat = (resultat*16) + hexa[i];
                }
            }

            return resultat;

        }

        static string DecimalToHex()
        {
            int resultat = 0;
            
            string resultatLettre = "";
            Console.Write("Veillez entrer un chiffre a convertir: ");
            int nbrToConvert = int.Parse(Console.ReadLine());
            List<string> dec = new List<string>();

            while (nbrToConvert > 0)
            {
               
                resultat = nbrToConvert % 16;
                if (nbrToConvert >= 10 && nbrToConvert <= 15)
                {
                    resultat = (char)('A' + (resultat - 10));
                    resultatLettre = resultat.ToString();
                    dec.Insert(0, resultatLettre);
                }
                else
                {
                    dec.Insert(0, resultat.ToString());
                }
                
                nbrToConvert = nbrToConvert / 16;
            }

            string resultatColle = string.Join("", dec);
            return resultatColle;
        }
    }
}
