using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace TidyCLI
{
    public class DetectorDuplicats
    {
        // Atributs
        private string _directori;
        private long _espaiAlliberar;
        private long _espaiAlliberat;
        private List<string> _fitxersDuplicats;
        private List<string> _llistaErrors;

        // Accessors
        public string Directori
        {
            get { return _directori; }
            set { _directori = value; }
        }
        public long EspaiAlliberar
        {
            get { return _espaiAlliberar; }
            private set { _espaiAlliberar = value; }
        }
        public long EspaiAlliberat
        {
            get { return _espaiAlliberat; }
            private set { _espaiAlliberat = value; }
        }
        public List<string> FitxersDuplicats
        {
            get { return _fitxersDuplicats; }
            private set { _fitxersDuplicats = value; }
        }
        public List<string> LlistaErrors
        {
            get { return _llistaErrors; }
            private set { _llistaErrors = value; }
        }

        // Constructors
        public DetectorDuplicats() : this(string.Empty) // constructor per defecte
        {
        }
        public DetectorDuplicats(string directori) // constructor parametritzat
        {
            this.Directori = directori;
            this.EspaiAlliberar = 0;
            this.EspaiAlliberat = 0;
            this.FitxersDuplicats = new List<string>();
            this.LlistaErrors = new List<string>();
        }

        // Mètodes
        public void BuscarDuplicats()   // Mètode que recorre tots els fitxers d'un directori i detecta fitxers duplicats
        {                               // afegint-los a una llista i incrementant l'espai que s'alliberara
            EspaiAlliberar = 0;
            EspaiAlliberat = 0;
            FitxersDuplicats.Clear();
            LlistaErrors.Clear();
            string[] fitxers = null;

            try
            {
                fitxers = Directory.GetFiles(Directori);
            }
            catch (DirectoryNotFoundException ex)
            {
                LlistaErrors.Add($"No s'ha pogut trobar el directori: {ex.Message}");
            }
            catch (Exception ex)
            {
                LlistaErrors.Add($"Excepcio general buscant duplicats: {ex.Message}");
            }

            if (fitxers != null && fitxers.Length > 0)
            {
                // diccionari per relacionar els hashes amb el nom dels fitxers
                Dictionary<string, string> diccionariHashes = new Dictionary<string, string>();
                foreach (string fitxer in fitxers)
                {
                    string hash = CalcularHash(fitxer);
                    if (hash != null)
                    {
                        if (diccionariHashes.ContainsKey(hash))
                        {
                            FileInfo fileInfo = new FileInfo(fitxer);
                            EspaiAlliberar += fileInfo.Length;          // sumem l'espai que alliberarem i afegim el fitxer a la llista de duplicats
                            FitxersDuplicats.Add(fitxer);
                        }
                        else
                        {
                            diccionariHashes.Add(hash, fitxer);
                        }
                    }
                }
            }
        }

        public void BorrarDuplicats() // Mètode que esborra els fitxers duplicats del disc.
        {
            LlistaErrors.Clear();
            List<string> fitxersEsborrats = new List<string>();
            foreach (string fitxer in FitxersDuplicats)
            {
                try
                {
                    FileInfo fileInfo = new FileInfo(fitxer);
                    long midaFitxer = fileInfo.Length;
                    File.Delete(fitxer);                    // suma la mida dels fitxers borrats i els afegeix a una llista de fitxers esborrats
                    EspaiAlliberat += midaFitxer;
                    fitxersEsborrats.Add(fitxer);
                }
                catch (UnauthorizedAccessException ex)
                {
                    LlistaErrors.Add($"No tinc permís: {ex.Message}");
                }
                catch (IOException ex)
                {
                    LlistaErrors.Add($"Un altre programa esta utilitzant el fitxer: {ex.Message}");
                }
                catch (Exception ex )
                {
                    LlistaErrors.Add($"Excepcio general borrant duplicats: {ex.Message}");
                }
            }

            EspaiAlliberar -= EspaiAlliberat; // restem l'espai que hem alliberat del que s'havia d'alliberar

            foreach (string fitxerEsborrat in fitxersEsborrats)
            {
                FitxersDuplicats.Remove(fitxerEsborrat); // eliminem de la llista fitxers duplicats els que hem esborrat
            }
        }

        private string CalcularHash(string nomFitxer)   // Funció que calcula i retorna el hash SHA256 com a string.
        {
            using (SHA256 mySHA256 = SHA256.Create())
            {
                FileInfo fitxer = new FileInfo(nomFitxer);
                try
                {
                    // calcular hash
                    using (FileStream fileStream = fitxer.OpenRead())
                    {
                        fileStream.Position = 0;
                        byte[] bytesHash = mySHA256.ComputeHash(fileStream);
                        string hash = HashToString(bytesHash);
                        return hash;
                    }
                }
                catch (UnauthorizedAccessException ex)
                {
                    LlistaErrors.Add($"No tinc permís: {ex.Message}");
                }
                catch (IOException ex)
                {
                    LlistaErrors.Add($"Un altre programa esta utilitzant el fitxer: {ex.Message}");
                }
                catch (Exception ex)
                {
                    LlistaErrors.Add($"Excepcio general generant el hash: {ex.Message}");
                }
            }

            return null;
        }

        private string HashToString(byte[] hash) // Funció que convertei i retorna el hash transformat a string.
        {
            StringBuilder sb = new StringBuilder();
            foreach (byte b in hash)
            {
                sb.Append(b.ToString("X2"));
            }

            return sb.ToString();
        }
    }
}