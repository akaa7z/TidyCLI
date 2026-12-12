using System;
using System.Collections.Generic;
using System.Configuration;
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
            //creo una variant per anar-ho guardant alla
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

    }
}
