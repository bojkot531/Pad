using System;

namespace HelloWorld
{
  class Program
  {
    static void Main(string[] args)
    {
      Console.WriteLine("Hello World!"); 

      Console.Write("Podaj swoje imie: ");
      string imie = Console.ReadLine();
      Console.WriteLine($"Witaj, {imie}!");
      Console.WriteLine("Twoje imię to "+ imie);

      Console.Write("Podaj pierwszą liczbę całkowitą: ");
      int liczba1 = int.Parse(Console.ReadLine());

      Console.Write("Podaj drugą liczbę całkowitą: ");
      int liczba2 = int.Parse(Console.ReadLine());

      int suma = liczba1 + liczba2;
      Console.WriteLine($"Suma tych liczb to: {suma}");

      Console.WriteLine("Wybierz działanie: 1-mnożenie, 2-dzielenie, 3-odejmowanie");
      string wybor = Console.ReadLine();

      switch (wybor)
      {
        case "1":
        Console.WriteLine($"Wynik mnozenia: {liczba1 * liczba2}");
        break;
        case "2":
        if(liczba2 != 0)
        Console.WriteLine($"Wynik dzielenia to: {(double) liczba1 / liczba2}");
        break;
        case "3":
        Console.WriteLine($"Wynik odejmowania to: {liczba1 - liczba2}");
        break;
        default:
        Console.WriteLine("Nieprawidłowy wybór");
        break;
      }


      Console.ReadKey();
    }
  }
}