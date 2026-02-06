using System;
using System.Collections.Generic;
using System.Linq; // Required for Concat and Max()
using cake_factory_IECL.Src.application;
using cake_factory_IECL.Src.core.entities;

namespace cake_factory_IECL
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(@"
  ██████╗  █████╗  ██╗   ██╗███████╗     ███████╗ █████╗  ██████╗ ████████╗ ██████╗  ██████╗ ██╗   ██╗
  ██╔══██╗██╔══██╗ ██║   ██║██╔════╝     ██╔════╝██╔══██╗██╔═══██╗╚══██╔══╝██╔═══██╗██╔═══██╗╚██╗ ██╔╝
  ██████╔╝███████║ ██║   ██║█████╗       █████╗  ███████║██║   ██║   ██║   ██║   ██║██║   ██║ ╚████╔╝ 
  ██╔══██╗██╔══██║ ██║   ██║██╔════╝     ██╔════╝██╔══██║██║   ██║   ██║   ██║   ██║██║   ██║  ╚██╔╝  
  ██████╔╝██║  ██║ ╚██████╔╝███████╗     ██║     ██║  ██║╚██████╔╝   ██║   ╚██████╔╝╚██████╔╝   ██║   
  ╚═════╝ ╚═╝  ╚═╝  ╚═════╝ ╚══════╝     ╚═╝     ╚═╝  ╚═╝ ╚═════╝    ╚═╝    ╚═════╝  ╚═════╝    ╚═╝   
");
            Console.ResetColor();

            Console.WriteLine();
            Console.WriteLine("╔═══════════════════════════════════════════════════╗");
            Console.WriteLine("║        ¡Bienvenido a la Fábrica de Pasteles!      ║");
            Console.WriteLine("╚═══════════════════════════════════════════════════╝");
            Console.WriteLine();

            // Instantiate the service
            IPostreService postreService = new PostreService();

            DisplaySection("Todas las Frutas Disponibles", ConsoleColor.Magenta, () =>
            {
                IEnumerable<Fruta> todasLasFrutas = postreService.FiltrarFrutasPorPais("España")
                                                            .Concat(postreService.FiltrarFrutasPorPais("Noruega"))
                                                            .Concat(postreService.FiltrarFrutasPorPais("India"))
                                                            .Concat(postreService.FiltrarFrutasPorPais("Ecuador"));
                DrawTable(todasLasFrutas);
            });

            DisplaySection("Frutas Nativas de Noruega", ConsoleColor.Magenta, () =>
            {
                IEnumerable<Fruta> frutasDeNoruega = postreService.FiltrarFrutasPorPais("Noruega");
                DrawTable(frutasDeNoruega);
            });

            DisplaySection("Postres que Contienen Mango", ConsoleColor.Yellow, () =>
            {
                IEnumerable<Postre> postresConMango = postreService.BuscarPorIngrediente("Mango");
                DrawTable(postresConMango);
            });

            DisplaySection("Postres Originarios de Ecuador", ConsoleColor.Cyan, () =>
            {
                IEnumerable<Postre> postresDeEcuador = postreService.FiltrarPorPais("Ecuador");
                DrawTable(postresDeEcuador);
            });

            Console.WriteLine();
            Console.WriteLine("╔═══════════════════════════════════════════════════╗");
            Console.WriteLine("║        ¡Gracias por visitar la Fábrica!           ║");
            Console.WriteLine("╚═══════════════════════════════════════════════════╝");
            Console.ResetColor();
            Console.WriteLine("\nAplicación finalizada. Presione cualquier tecla para salir.");
            Console.ReadKey();
        }

        static void DisplaySection(string title, ConsoleColor color, Action displayAction)
        {
            Console.ForegroundColor = color;
            Console.WriteLine($"\n--- {title} ---");
            Console.ResetColor();
            displayAction();
            Console.WriteLine();
            Console.ResetColor();
        }

        static void DrawTable(IEnumerable<Fruta> frutas)
        {
            if (!frutas.Any())
            {
                Console.WriteLine("  No hay frutas para mostrar.");
                return;
            }

            // Calculate column widths
            int nameWidth = "Nombre".Length;
            int typeWidth = "Tipo".Length;
            int originWidth = "Origen".Length;
            int flavorWidth = "Sabor".Length;
            int colorWidth = "Color".Length;

            foreach (var fruta in frutas)
            {
                nameWidth = Math.Max(nameWidth, fruta.Nombre.Length);
                typeWidth = Math.Max(typeWidth, fruta.Tipo.Length);
                originWidth = Math.Max(originWidth, fruta.PaisOrigen.Length);
                flavorWidth = Math.Max(flavorWidth, fruta.Sabor.Length);
                colorWidth = Math.Max(colorWidth, fruta.Color.Length);
            }

            string separator = $"+-{new string('-', nameWidth + 2)}-+-{new string('-', typeWidth + 2)}-+-{new string('-', originWidth + 2)}-+-{new string('-', flavorWidth + 2)}-+-{new string('-', colorWidth + 2)}-+";
            string header = $"| {"Nombre".PadRight(nameWidth)}  | {"Tipo".PadRight(typeWidth)}  | {"Origen".PadRight(originWidth)}  | {"Sabor".PadRight(flavorWidth)}  | {"Color".PadRight(colorWidth)}  |";

            Console.WriteLine(separator);
            Console.WriteLine(header);
            Console.WriteLine(separator);

            foreach (var fruta in frutas)
            {
                Console.WriteLine($"| {fruta.Nombre.PadRight(nameWidth)}  | {fruta.Tipo.PadRight(typeWidth)}  | {fruta.PaisOrigen.PadRight(originWidth)}  | {fruta.Sabor.PadRight(flavorWidth)}  | {fruta.Color.PadRight(colorWidth)}  |");
            }
            Console.WriteLine(separator);
        }

        static void DrawTable(IEnumerable<Postre> postres)
        {
            if (!postres.Any())
            {
                Console.WriteLine("  No hay postres para mostrar.");
                return;
            }

            // Calculate column widths
            int nameWidth = "Nombre".Length;
            int descWidth = "Descripción".Length;
            int originWidth = "Origen".Length;
            int caloriesWidth = "Calorías".Length;
            int priceWidth = "Precio".Length;

            foreach (var postre in postres)
            {
                nameWidth = Math.Max(nameWidth, postre.Nombre.Length);
                descWidth = Math.Max(descWidth, postre.Descripcion.Length);
                originWidth = Math.Max(originWidth, postre.PaisOrigen.Length);
                caloriesWidth = Math.Max(caloriesWidth, postre.Calorias.ToString().Length);
                priceWidth = Math.Max(priceWidth, postre.Precio.ToString("C").Length);
            }

            string separator = $"+-{new string('-', nameWidth + 2)}-+-{new string('-', descWidth + 2)}-+-{new string('-', originWidth + 2)}-+-{new string('-', caloriesWidth + 2)}-+-{new string('-', priceWidth + 2)}-+";
            string header = $"| {"Nombre".PadRight(nameWidth)}  | {"Descripción".PadRight(descWidth)}  | {"Origen".PadRight(originWidth)}  | {"Calorías".PadRight(caloriesWidth)}  | {"Precio".PadRight(priceWidth)}  |";

            Console.WriteLine(separator);
            Console.WriteLine(header);
            Console.WriteLine(separator);

            foreach (var postre in postres)
            {
                Console.WriteLine($"| {postre.Nombre.PadRight(nameWidth)}  | {postre.Descripcion.PadRight(descWidth)}  | {postre.PaisOrigen.PadRight(originWidth)}  | {postre.Calorias.ToString().PadRight(caloriesWidth)}  | {postre.Precio.ToString("C").PadRight(priceWidth)}  |");
            }
            Console.WriteLine(separator);
        }
    }
}