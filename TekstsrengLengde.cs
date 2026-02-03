/*Et program som sjekker lengden på en tekststreng 
(f.eks. med .Length på en string-variabel) og vurderer om det kan være et sterkt eller svakt passord.
*/

//Logic:
// - Bruker skriver in String passord
// Setter en int lengde som er passord.lenght 
// lage if og else. Hvis passorded er kortere enn 6 så er det svakt
// Hvis 6 eller 11 middels, 12 og større er sterkt

using System;
class TekststrengLengde
{
    static void Main(string[] args)
    {
        Console.Write("Skriv inn et passord: ");
        string passord = Console.ReadLine();

        int lengde = passord.Length;

        if (lengde < 6)
        {
            Console.WriteLine("Passordet er for kort og svakt.");
        }
        else if (lengde >= 6 && lengde < 12)
        {
            Console.WriteLine("Passordet er middels sterkt.");
        }
        else
        {
            Console.WriteLine("Passordet er sterkt.");
        }
    }
}