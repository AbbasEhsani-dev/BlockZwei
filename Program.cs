
using System;
class Program
{

    static void Main()
    {
        //Block Zwei

        /* Console.Write("Zahl1:");
        int zahl1 = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Zah2: ");
        int zahl2 = int.Parse(Console.ReadLine() ?? "0");

        if (zahl2 < zahl1 && zahl1 > 5)

        {
            int temp = zahl1;
            zahl1 = zahl2;
            zahl2 = temp;

        }

        else
        {

            if (zahl1 == zahl2)
                zahl1 = 5;
            zahl2 = 8;

        }
        Console.WriteLine("Ausgabe 1 = " + Convert.ToString(zahl1));
        Console.WriteLine("Ausgabe 2 " + Convert.ToString(zahl2)); */


        //Ringen ausgabe 4
        Console.Write("Bitte geben sie Ihre Geswcich ein: ");
        double Gewicht = double.Parse(Console.ReadLine() ?? "0");

        Console.Write("Please Enter yout Gender (m/w): ");

        char Geschlecht = Console.ReadKey().KeyChar;
        Console.ReadLine();

        switch (Geschlecht)
        {

            case 'w':
                if (Gewicht <= 48)
                {
                    Console.WriteLine("Ausgabe = " + "Frauen  " + "Fliegengewicht ");
                }
                else if (Gewicht < 55)
                {
                    Console.WriteLine("Ausgabe = " + "Frauen " + "Leichtgewicht  ");
                }
                else if (Gewicht <= 63)
                {
                    Console.WriteLine("Ausgabe = " + "Frauen " + "Mittelgewicht ");
                }
                else if (Gewicht >= 64)
                {
                    Console.WriteLine("Ausgabe = " + "Frauen " + "Schwergewicht ");
                }
                break;

            case 'm':
                if (Gewicht <= 55)
                {
                    Console.WriteLine("Ausgabe = " + "Männer  " + "Fliegengewicht ");
                }
                else if (Gewicht <= 66)
                {
                    Console.WriteLine("Ausgabe =" + "Männer " + "Leichtgewicht  ");
                }
                else if (Gewicht <= 84)
                {
                    Console.WriteLine("Ausgabe = " + "Männer " + "Mittelgewicht ");
                }
                else if (Gewicht >= 85)
                {
                    Console.WriteLine("Ausgabe = " + "Männer " + "Schwergewicht ");
                }
                break;
        }

        // jahreszeiten 
        Console.Write("Biite geben sie gewunscte monat ein: ");
        int monat = int.Parse(Console.ReadLine());
        if (monat >= 1 && monat <= 12)
        {
            switch (monat)
            {
                case int n when (n >= 3 && n <= 5):
                    Console.WriteLine("Das Zahl liegt im Frühling");
                    break;
                case int n when (n >= 6 && n <= 8):
                    Console.WriteLine("Das Zahl liegt im Summer");
                    break;
                case int n when (n >= 9 && n <= 11):
                    Console.WriteLine("Das Zahl liegt im Autumn");
                    break;
                case int n when (n >= 12 && n <= 2):
                    Console.WriteLine("Das Zahl liegt im Winter");
                    break;
            }
        }


        // Wochentag ermitteln 
        int t = int.Parse(Console.ReadLine() ?? "0");
        int m = int.Parse(Console.ReadLine() ?? "0");
        int j = int.Parse(Console.ReadLine() ?? "0");

        int tag0rig = t;
        int monat0rig = m;
        int jahr0rig = j;
        if (m <= 2)
        {
            m += 10;
            j -= 1;

        }
        else
        {
            m -= 2;
        }

        int c = j / 100;
        j = j % 100;

        int h = (((26 * m - 2) / 10) + t + j + j / 4 + c / 4 - 2 * c) % 7;

        if (h < 0)
        {
            h += 7;
        }
        string[] Wochentag = {"Sonntag", "Montag", "Dienstag", "Mittwoch",
                                "Donnerstag", "Freitag", "Samstag" };

        Console.WriteLine($"Der {tag0rig}.{monat0rig}.{jahr0rig} ist ein {Wochentag[h]}");


        //Ratspiel 11..

        Random random = new Random();
        int rand = random.Next(100);
        Console.Write("Please Enter a number between 0 and 100: ");
        int userGuess = int.Parse(Console.ReadLine() ?? "0");
        if (userGuess == rand)
        {
            Console.WriteLine("You won, you guessed right..");
        }
        else if (userGuess > rand)
        {
            Console.WriteLine("You Guessed too high.");
        }
        else if (userGuess < rand)
        {
            Console.WriteLine("You Guessed to low");
        }
        Console.WriteLine(rand);
        
    //////////////////////////////////////////////////////////
    }

}