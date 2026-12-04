namespace GIK299_L1_h26idrda;

class Program
{        
    
    static void Main(string[] args)
    {
        // Anger variablerna namn och datatyp
        bool run = true;
        double temperatur;
        double hastighetKm;
        double hastighetMs;
        
        // En while loop för att hålla menyn öppen även vid fel input av användaren.
        while (run)
        {
            // Text för att skapa en psuedo meny.
            Console.WriteLine("===============MENY================");
            Console.WriteLine("1. Beräkna Wind Chill-faktorn(km/h)");
            Console.WriteLine("2. Beräkna Wind Chill-faktorn(m/s)");
            Console.WriteLine("3. Avsluta programmet");
            
            // En switch sats för att ta in olika val.
            string choice = Console.ReadLine();
            switch (choice)
            {
                // Val att börja beräkningen och beräkna WCT med km/h.
                case "1":
                    // Anropning av värden för variablerna(Km/h)
                    Console.WriteLine("Ange temperaturen i C:");
                    temperatur = Convert.ToDouble(Console.ReadLine());
                    Console.WriteLine("Hastigheten i km/h:");
                    hastighetKm = Convert.ToDouble(Console.ReadLine()); 
        
                    // WCT beräkning i Km/h.
                    double WCT1 = 13.12 + 0.6215 * temperatur - 11.37 * Math.Pow(hastighetKm, 0.16) + 0.3965 * 
                        temperatur * Math.Pow(hastighetKm, 0.16);
                    // Tar WCT svaret och ger den en beräkning i hur kall den är.
                    if (WCT1 < -60)
                    {
                        Console.WriteLine("Stor risk för frostskada");
                    }
                    else if (WCT1 < -35)
                    {
                        Console.WriteLine("Risk för frostskada");
                    }
                    else if (WCT1 <= -25)
                    {
                        Console.WriteLine("Mycket kallt");
                    }
                    else
                    {
                        Console.WriteLine("Kallt");
                    }
        
                    // Resultatet. F1 hjälper att bara visa en decimaltal.
                    Console.WriteLine($"Wind Chill-faktorn är: {WCT1.ToString("F1")}");
                    
                    return;
                
                // Val att börja beräkningen och beräkna WCT med m/s.
                case "2":
                    
                    // Anropning av värden för variablerna(m/s)
                    Console.WriteLine("Ange temperaturen i C:");
                    temperatur = Convert.ToDouble(Console.ReadLine());
                    Console.WriteLine("Hastigheten i m/s:");
                    hastighetMs = Convert.ToDouble(Console.ReadLine()); 
        
                    // WCT beräkning i m/s.
                    double WCT2 = 13.12 + 0.6215 * temperatur - 11.37 * Math.Pow((hastighetMs * 3.6), 0.16) + 0.3965 * 
                        temperatur * Math.Pow((hastighetMs * 3.6), 0.16);
                    
                    // Tar WCT svaret och ger den en beräkning i hur kall den är.
                    if (WCT2 < -60)
                    {
                        Console.WriteLine("Stor risk för frostskada");
                    }
                    else if (WCT2 < -35)
                    {
                        Console.WriteLine("Risk för frostskada");
                    }
                    else if (WCT2 <= -25)
                    {
                        Console.WriteLine("Mycket kallt");
                    }
                    else
                    {
                        Console.WriteLine("Kallt");
                    }
        
                    // Resultatet. F1 hjälper att bara visa en decimaltal.
                    Console.WriteLine($"Wind Chill-faktorn är: {WCT2.ToString("F1")}");
                    
                    return;
                // Om användaren vill stänga programmet.
                case "3":
                    Console.WriteLine("Du har avslutat programmet.");
                    return;
                // Om användaren anger ett fel svar vid menyvvalet.
                default:
                    Console.WriteLine("Ogiltig alternativ. Ange 1 eller 2");
                    break;
              
                
            }
            
        }
        // Debugging
        // Jag la en debug point på anropningarna av variabel värde och fick se hur de tog in talet jag skrev.
        // Beräkningnen av WCT beräknade rätt och avrundade till första decimal.
        // La en punkt vid if satserna för att testa om jag hade gjort rätt med vilkoren.
    }
}


      