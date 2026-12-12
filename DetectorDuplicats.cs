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
        private int _numFitxersDuplicats;
        private long _espaiAllibrar;
        private List<string> _fitxersDuplicats;

        // Accessors
        public string Directori
        {
            get { return _directori; }
            set { _directori = value; }
        }
        public int NumFitxersDuplicats
        {
            get { return _numFitxersDuplicats; }
            set { _numFitxersDuplicats = value; }
        }
        public long EspaiAlliberar
        {
            get { return _espaiAllibrar; }
            set { _espaiAllibrar = value; }
        }
        public List<string> FitxersDuplicats
        {
            get { return _fitxersDuplicats; }
            set { _fitxersDuplicats = value; }
        }

        // Constructors
        public DetectorDuplicats() // constructor per defecte
        {
            this.Directori = string.Empty;
            this.NumFitxersDuplicats = 0;
            this.EspaiAlliberar = 0;
            this.FitxersDuplicats = new List<string>();
        }
        public DetectorDuplicats(string directori) // constructor parametritzat
        {
            this.Directori = directori;
            this.NumFitxersDuplicats = 0;
            this.EspaiAlliberar = 0;
            this.FitxersDuplicats = new List<string>();
        }
    }
}
