using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TidyCLI
{
    internal class OrganitzadorFitxers
    {

        // Aixo del Dictionary es com un diccionari que funciona amb dos claus, la primera seria la paraula que vol buscar i la segona la definicio"
        private Dictionary<string, string> OrganitzadorExtensions = new Dictionary<string, string>()
        {
            //Extencions d'Imatges
            {".jpg", "Imatges"},
            {".jpeg", "Imatges"},
            {".png", "Imatges"},
            {".gif", "Imatges"},
            {".bmp", "Imatges"},
            {".webp", "Imatges"},
            {".svg", "Imatges"},

            //Extencions de Documents
            {".pdf", "Documents"},
            {".doc", "Documents"},
            {".docx", "Documents"},
            {".txt", "Documents"},
            {".odt", "Documents"},
            {".xls", "Documents"},
            {".xlsx", "Documents"},
            {".ppt", "Documents"},
            {".pptx", "Documents"},
            {".csv", "Documents"},

            //Extencions de Comprimits
            {".zip", "Comprimits"},
            {".rar", "Comprimits"},
            {".7z", "Comprimits"},
            {".tar", "Comprimits"},
            {".gz", "Comprimits"},

            //Extencions de Codi
            {".cs", "Codi"},
            {".java", "Codi"},
            {".py", "Codi"},
            {".js", "Codi"},
            {".html", "Codi"},
            {".css", "Codi"},
            {".json", "Codi"},
            {".xml", "Codi"},
            {".sql", "Codi"},

        };


        private string ObtenirCategoria(string ext)
        {
            //El ToLowerInvariant fa que pasi a miniscules el text ex: Si em pasen FOTO.JPG pasaria el JPG a jpg
            //creo una variable per anar-ho guardant alla
            string extMinuscules;

            extMinuscules = ext.ToLowerInvariant();

            //El TryGetValue agafa la info que hi ha al diccionari i fa la pregunta de: Hi ha l'extensio .pdf? Si es aixi deixa-m'ho a la carpeta
            //I si no te carpeta o no esta en el diccionari va a altres
            if (OrganitzadorExtensions.TryGetValue(extMinuscules, out string carpeta))
            {
                return carpeta;
            }
            return "Altres";
        }




        //Aixo es el metode que donara la llista per veure com quedarien els arxius
        public List<string> Organitzar(string ruta, bool simulacio)
        {
            List<string> llista = new List<string>();

            string[] fitxers;

            fitxers = Directory.GetFiles(ruta);

            Dictionary<string, List<string>> perCategoria = new Dictionary<string, List<string>>();

            int total = 0;

            //El foreach agafa cada fitxer de tota la carpeta on estigui i afaga la extencio que te l'arxiu
            //despres diu a quina carpeta correspon i finalment agafa el nom de arxiu

            //Quan no sigui simulacio creo un directori a la carpeta desti que es la combinacio de la ruta + la categoria "Documents, Codi ..."
            //Despres moc el fitxer a la ruta del desti

            foreach (string fitxer in fitxers)
            {
                string ext;
                ext = Path.GetExtension(fitxer);

                string cat;
                cat = ObtenirCategoria(ext);

                string nom;
                nom = Path.GetFileName(fitxer);

                string carpetaDesti = Path.Combine(ruta, cat);
                string rutaDesti = ObtenirRutaLliure(carpetaDesti, nom);

                try
                {
                    if (!simulacio)
                    {
                        Directory.CreateDirectory(carpetaDesti);
                        File.Move(fitxer, rutaDesti);
                    }
                    
                    if (!perCategoria.ContainsKey(cat))
                    {
                        perCategoria.Add(cat, new List<string>());
                    }

                    perCategoria[cat].Add(nom );
                }
                
                catch (FileNotFoundException e)
                {
                    llista.Add("ERROR: " + nom + " ── " + " El fitxer ja no hi és " + e.Message);
                }
                catch (IOException e) when ((e.HResult & 0xFFFF) == 32)
                {
                    llista.Add("ERROR: " + nom + " ── " + " El fitxer esta obert a un altre programa " + e.Message);
                }
                catch (IOException e) when ((e.HResult & 0xFFFF) == 112 || ((e.HResult & 0xFFFF) == 39))
                {
                    llista.Add("ERROR: " + nom + " ── " + " El disc està ple " + e.Message); ;
                }
                catch (UnauthorizedAccessException e)
                {
                    llista.Add("ERROR: " + nom + " ── " + " No tens permisos sobre el fitxer o la carpeta " + e.Message);
                }
                catch (IOException e)
                {
                    llista.Add("ERROR: " + nom + " ── " + " Error de lectura/escriptura " + e.Message);
                }
                catch (Exception e)
                {
                    llista.Add("ERROR a " + nom + ": " + e.Message);
                }
            }
            foreach (var grup in perCategoria)
            {
                llista.Add("── " + grup.Key + " ──");

                foreach (string linia in grup.Value)
                {
                    llista.Add(linia);
                    total++;
                }

                llista.Add("");
            }

            llista.Add("──────────────────────────────");
            llista.Add("Total: " + total + " fitxers");

            return llista;
        }


        //Aquest metode el que fa es buscar si en la ruta que s'ha triat hi ha un arxiu amb el mateix nom
        //Si existeix li posa al final del nom "_1" i el numero va augmentant a mesura que els fitxers esta creats
        private string ObtenirRutaLliure(string carpetaDesti, string nom)
        {
            string nomNoExt = Path.GetFileNameWithoutExtension(nom);
            string ext = Path.GetExtension(nom);
            string rutaFinal = Path.Combine(carpetaDesti, nom);
            int comptador = 1;

            while (File.Exists(rutaFinal))
            {

                rutaFinal = Path.Combine(carpetaDesti, nomNoExt + "_" + comptador + ext);
                comptador++;

            }

            return rutaFinal;
        }

    }
}
