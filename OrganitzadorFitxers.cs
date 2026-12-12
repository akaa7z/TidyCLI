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

    }
}
