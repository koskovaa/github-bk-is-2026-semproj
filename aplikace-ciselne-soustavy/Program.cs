string again = "a";

// řídící cyklus programu
while(again.ToLower() == "a" )
{
    // vymazání konzole
    Console.Clear();
    
    // hlavička programu
    Console.WriteLine("*******************************************");
    Console.WriteLine("************ Číselné soustavy *************");
    Console.WriteLine("*******************************************");
    Console.WriteLine("************* Procvičování ****************");
    Console.WriteLine("*******************************************");
    Console.WriteLine("************ Barbora Košková***************");
    Console.WriteLine("*******************************************");
    Console.WriteLine();
    Console.WriteLine();

    // první etapa (základní kalkulačka)

    string choice = "";
    // načtení čísla, které chce uživatel převést (pouze v desetinné soustavě)
    Console.Write("Zadejte číslo (přirozené číslo): ");
    int convertable;
    while(!int.TryParse(Console.ReadLine(), out convertable) || convertable < 0) {
        Console.Write("Nezadali jste přirozené číslo. Zadejte číslo znovu: ");
    }

    // výběr do jaké soustavy chce uživatel číslo převést
    Console.WriteLine("Vyberte cílovou soustavu:");
    Console.WriteLine("2 - Dvojková soustava");
    Console.WriteLine("16 - Šestnáctková soustava");

    Console.Write("Tvá volba: ");
    choice = Console.ReadLine() ?? "";
    while(choice != "2" && choice != "16")
    {
        Console.Write("Neplatná volba! Zadejte výběr znovu: ");
        choice = Console.ReadLine() ?? "";
    }
    Console.WriteLine();

    // binární soustava
    if(choice == "2")
    {
        if(convertable == 0)
            {
                Console.WriteLine($"Binární zápis čísla ({convertable}): 0");
            }
        else
            {
                // Pracovní proměnná - abychom si nepřepsali původní hodnotu max
                int temp = convertable;
                int[] remain = new int[32];
                int count = 0;

                while(temp > 0)
                    {
                        remain[count] = temp % 2;
                        temp /= 2;
                        count++;
                    }
                
                Console.Write($"Binární zápis čísla ({convertable}):");
                for(int i = count - 1; i >= 0 ; i--)
                    {
                        Console.Write(remain[i]);
                    }
                Console.WriteLine();
            }       
    }

    if(choice == "16")
    {
        string result = "";
        string chars = "0123456789ABCDEF"; // čísla 10, 11, 12, 13, 14 a 15 se nahradí znaky

        if(convertable == 0)
        {
            Console.WriteLine("Číslo v šestnáctkové soustavě: 0");
        }

        while (convertable > 0)
            {
                int remain = convertable % 16;

                result = chars[remain] + result;

                convertable /= 16;

                Console.WriteLine("Číslo v šestnáctkové soustavě: " + result);
            }
    }
    // dotaz k opakování
    Console.WriteLine();
    Console.WriteLine();
    Console.WriteLine("Pro opakované procvičování stiskněte klávesu a. Následně potvrďte klávesou Enter. ");
    Console.WriteLine("Jakokouli jinou klávesou aplikaci ukončíte.");
    Console.WriteLine();
    Console.Write("Chcete aplikaci spustit znovu? ");
    again = Console.ReadLine() ?? "";
}
