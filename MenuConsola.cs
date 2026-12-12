using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace TidyCLI
{
    internal class MenuConsola
    {
        public void Iniciar() // metode principal
        {
            string ruta = DemanarRutaValida();
            bool sortir = false;

            do
            {
                Console.Clear();
                string opcio = Menu(ruta);
                Console.Clear();
                switch (opcio)
                {
                    case "1": // Eliminar duplicats
                        // Metode dels duplicats
                        Console.WriteLine("Has selecionat buscar i eliminar duplicats");
                        break;
                    case "2": // Organitzar fitxers
                        Console.WriteLine("Has selecionat organitzar fitxers");
                        OrganitzadorFitxers organitzar = new OrganitzadorFitxers();
                        organitzar.Organitzar(ruta, true);
                        List<string> movimments = organitzar.Organitzar(ruta, true);
                      
                        if(movimments.Count == 0)
                        {
                            Console.WriteLine("No hi ha cap fitxer per organitzar");
                        }
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        foreach (string org in movimments)
                        {
                            Console.WriteLine(org);
                        }
                        Console.ResetColor();

                        if (Confirmacio("Vols aplicar aquests canvis?"))
                        {
                            organitzar.Organitzar(ruta, false);

                            Console.ForegroundColor= ConsoleColor.Green;
                            Console.WriteLine("Canvis realitzats correctament");
                            Console.ResetColor();
                        }
                        break;
                    case "3": // Canviar de carpeta
                        Console.WriteLine("Has selecionat canviar de carpeta");
                        ruta = DemanarRutaValida();
                        break;
                    case "4": // Sortir programa
                        Console.WriteLine("Sortin del programa!");
                        sortir = true;
                        break;
                    default: // Opcio default
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("L'opció seleccionada no es valida! - Tria entre 1 i 4.");
                        Console.ResetColor();
                        break;
                }
                if (!sortir)
                {
                    Console.WriteLine("\nPrem ENTER per tornar al menú...");
                    Console.ReadLine();
                }
            }
            while (!sortir);
        }

        private string Menu(string rutaActual) // Mètode menú, mostra el menú i retorna l'opció seleccionada
        {
            Console.WriteLine($"\n--- TidyCLI | Carpeta: {rutaActual} ---");
            Console.WriteLine("1. Buscar i eliminar duplicats");
            Console.WriteLine("2. Organitzar fitxers per tipus");
            Console.WriteLine("3. Canviar de carpeta");
            Console.WriteLine("4. Sortir");
            Console.Write("Tria una opció: ");  

            return(Console.ReadLine() ??"").Trim();
        }

        private string DemanarRutaValida()  // Mètode que demana a l'usuari la ruta, la retorna i valida que sigui existent 
        {
            string ruta = "";
            do
            {
                Console.Write("Introdueix la ruta:");
                ruta = Console.ReadLine().ToString().Trim().Trim('"');

                if(!Directory.Exists(ruta))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("La ruta introduida no existeix - Torna a introduir-la");
                    Console.ResetColor();
                }
            }
            while (!Directory.Exists(ruta));

            return ruta;
        }

        private bool Confirmacio(string pregunta) // Metode Confirmacio 
        {
            string resposta = "";
            do
            {
                Console.WriteLine(pregunta + "(S/N)");
                resposta = Console.ReadLine().ToUpper().Trim();

                if (resposta != "S" && resposta != "N")
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Respon només amb S o N.");
                    Console.ResetColor();
                }
            }
            while (resposta != "S" && resposta != "N");
            return resposta == "S";
        }
        public void MostrarBanner()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(@"
  _______     __         ______   __      ____
 /_  __(_)___/ /_  __   / ____/  / /     /  _/
  / / / / __  / / / /  / /      / /      / /  
 / / / / /_/ / /_/ /  / /___   / /___  _/ /  
/_/ /_/\____/\__  /   \____/  /_____/ /___/  
            /____/                            ");

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("  ──────────────────────────────────────────────\n  ");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("Gestor de duplicats i organitzador de fitxers");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("\n  ──────────────────────────────────────────────\n");
            Console.ResetColor();
        }
    }
}
