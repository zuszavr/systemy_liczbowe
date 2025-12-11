using System.IO.Pipes;

menu();




void menu()
{
    Console.WriteLine("1 - oblicz liczbę dziesiętną z binarnego");
    Console.WriteLine("2 - oblicz liczbę binarną z dziesiętnego");
    Console.WriteLine("3 - oblicz liczbę dziesiętną z ósemkowego");
    Console.WriteLine("4 - oblicz liczbę ósemkową z dziesiętnego");
    Console.WriteLine("5 - oblicz liczbę dziesiętną z szesnastkowego");
    Console.WriteLine("6 - oblicz liczbę szesnastkową z dziesiętnego");
    int.TryParse(Console.ReadLine(), out int o);

    while (o < 1 || o > 6)
    {
        Console.WriteLine("nie ma takiej opcji");
        int.TryParse(Console.ReadLine() , out o);
    }

    switch (o)
    {
        case 1:
            Console.WriteLine(bin());
            break;
        case 2:
            Console.WriteLine(bzd());
            break;
        case 3:
            Console.WriteLine(osm());
            break;
        case 4:
            Console.WriteLine(ozd());
            break;
        case 5:
            Console.WriteLine(szes());
            break;
        case 6:
            Console.WriteLine(szd());
            break;
    }
}

int bin()
{
    Console.WriteLine("podaj liczbę binarną");
    string liczba = Console.ReadLine();
    int ld = 0;

    for (int i = 0; i < liczba.Length; i++)
    {
        if (liczba[i] == '0')
        {
            ld += 0;
        }
        if (liczba[i] == '1')
        {
            ld += (int)Math.Pow(2, i);
        }
        if (liczba[i] != '0' && liczba[i] != '1')
        {
            return 0;
        }
    }
    return ld;
}

string bzd()
{
    Console.WriteLine("podaj liczbę dziesiętną");
    int.TryParse(Console.ReadLine(), out int liczba);
    string bin = " ";
    while (liczba > 0)
    {
        bin += liczba % 2;
        liczba /= 2;
    }
    string bin_o = " ";
    for (int i = bin.Length - 1; i > -1; i--)
    {
        bin_o += bin[i];
    }
    
    return bin_o;
}

int osm()
{
    Console.WriteLine("podaj liczbę ósemkową");
    string liczba = Console.ReadLine();
    int ld = 0;
    int p = 0;

    for (int i = liczba.Length -1; i >= 0; i--)
    {
        char l = liczba[i];

        if (liczba[i] == '0')
        {
            ld += 0;
        }
        if (liczba[i] >= '1' && liczba[i] <= '7')
        {
            int pl = l - '0';
            ld += pl * (int)Math.Pow(8, p);
        }
        if (liczba[i] < '0' || liczba[i] >= '8')
        {
            return 0;
        }
        p++;
    }
    return ld;
}


string ozd()
{
    Console.WriteLine("podaj liczbę dziesiętną");
    int.TryParse(Console.ReadLine(), out int liczba);
    string osm = " ";
    while (liczba > 0)
    {
        osm += liczba % 8;
        liczba /= 8;
    }
    string osm_o = " ";
    for (int i = osm.Length - 1; i > -1; i--)
    {
        osm_o += osm[i];
    }

    return osm_o;
}

int szes()
{
    Console.WriteLine("Podaj liczbę szensastkową:");
    string liczba = Console.ReadLine();

    int ld = 0;
    int p = 0;

    for (int i = liczba.Length - 1; i >= 0; i--)
    {
        char l = liczba[i];
        int pl;

        if (l >= '0' && l <= '9')
        {
            pl = l - '0';
        }
        else if (l >= 'a' && l <= 'f')
        {
            pl = l - 'a' + 10;
        }
        else if (l >= 'A' &&  l <= 'F')
        {
            pl = l - 'A' + 10;
        }
        else
        {
            return 0;
        }

        ld += pl * (int)Math.Pow(16, p);
        p++;
    }
    return ld;
}

string szd()
{
    Console.WriteLine("podaj liczbę dziesiętną");
    int.TryParse(Console.ReadLine(), out int liczba);
    string szes = " ";
    while (liczba > 0)
    {
        int a = liczba % 16;
        if (a < 10)
        {
            szes += a;
        }
        else
        {
            szes += (char)(a - 10 + 'A');
        }
        liczba /= 16;
    }
    string szes_o = " ";
    for (int i = szes.Length - 1; i > -1; i--)
    {
        szes_o += szes[i];
    }

    return szes_o;
}