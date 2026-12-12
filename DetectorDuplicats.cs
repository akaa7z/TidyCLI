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
        private long _espaiAllibrar;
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
            get { return _espaiAllibrar; }
            private set { _espaiAllibrar = value; }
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
            this.FitxersDuplicats = new List<string>();
            this.LlistaErrors = new List<string>();
        }

        // Mètodes
        public void BuscarDuplicats()
        {
            EspaiAlliberar = 0;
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
                LlistaErrors.Add($"Excepcio general: {ex.Message}");
            }

            if (fitxers != null && fitxers.Length > 0)
            {
                Dictionary<string, string> DiccionariHashes = new Dictionary<string, string>();
                foreach (string fitxer in fitxers)
                {
                    string hash = CalcularHash(fitxer);
                    if (hash != null)
                    {
                        if (DiccionariHashes.ContainsKey(hash))
                        {
                            FileInfo fileInfo = new FileInfo(fitxer);
                            EspaiAlliberar += fileInfo.Length;
                            FitxersDuplicats.Add(fitxer);
                        }
                        else
                        {
                            DiccionariHashes.Add(hash, fitxer);
                        }
                    }
                }
            }
        }

        private string CalcularHash(string nomFitxer)   // Funció que retorna el hash SHA256 com a string.
        {
            using (SHA256 mySHA256 = SHA256.Create())
            {
                FileInfo fitxer = new FileInfo(nomFitxer);
                try
                {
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
                    LlistaErrors.Add($"Excepcio general: {ex.Message}");
                }
            }

            return null;
        }

        private string HashToString(byte[] hash)
        {
            StringBuilder sb = new StringBuilder();
            foreach (byte b in hash)
                sb.Append(b.ToString("X2"));

            return sb.ToString();
        }
    }
}