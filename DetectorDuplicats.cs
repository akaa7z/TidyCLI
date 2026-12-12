using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TidyCLI
{
    public class DetectorDuplicats
    {
        // Atributs
        private string _directori;
        private long _espaiAllibrar;
        private List<string> _fitxersDuplicats;

        // Accessors
        public string Directori
        {
            get { return _directori; }
            set { _directori = value; }
        }
        public long EspaiAlliberar
        {
            get { return _espaiAllibrar; }
            private set { _espaiAllibrar = value; }
        }
        public List<string> FitxersDuplicats
        {
            get { return _fitxersDuplicats; }
            private set { _fitxersDuplicats = value; }
        }

        // Constructors
        public DetectorDuplicats() : this (string.Empty) // constructor per defecte
        {
        }
        public DetectorDuplicats(string directori) // constructor parametritzat
        {
            this.Directori = directori;
            this.EspaiAlliberar = 0;
            this.FitxersDuplicats = new List<string>();
        }
    }
}
