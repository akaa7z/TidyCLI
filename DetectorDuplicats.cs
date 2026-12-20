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
        private readonly List<string> _fitxersDuplicats;
        private readonly List<string> _llistaErrors;

        // Accessors
        public string Directori
        {
            get { return _directori; }
            set 
            {
                string nouDirectori = value ?? string.Empty;

                if (!string.Equals(_directori, nouDirectori, StringComparison.OrdinalIgnoreCase))
                {
                    _directori = nouDirectori;
                    NetejarEstat();
                }
            }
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
        public IReadOnlyList<string> FitxersDuplicats
        {
            get { return _fitxersDuplicats.AsReadOnly(); }
        }
        public IReadOnlyList<string> LlistaErrors
        {
            get { return _llistaErrors.AsReadOnly(); }
        }

        // Constructors
        public DetectorDuplicats() : this(string.Empty) // constructor per defecte
        {
        }
        public DetectorDuplicats(string directori) // constructor parametritzat
        {
            _fitxersDuplicats = new List<string>();
            _llistaErrors = new List<string>();
            Directori = directori;
            EspaiAlliberar = 0;
            EspaiAlliberat = 0;
        }



        // Mètodes
        public void BuscarDuplicats()   // Mètode que recorre tots els fitxers d'un directori i detecta fitxers duplicats
        {                               // afegint-los a una llista i incrementant l'espai que s'alliberara
            NetejarEstat();
            string[] fitxers = null;

            if (!string.IsNullOrWhiteSpace(Directori))
            {
                try
                {
                    fitxers = Directory.GetFiles(Directori);
                }
                catch (DirectoryNotFoundException)
                {
                    _llistaErrors.Add($"No s'ha trobat la carpeta '{Directori}': comprova que la ruta existeixi.");
                }
                catch (UnauthorizedAccessException)
                {
                    _llistaErrors.Add($"No s'ha pogut accedir a la carpeta '{Directori}': no hi ha permisos suficients.");
                }
                catch (IOException)
                {
                    _llistaErrors.Add($"No s'ha pogut llegir la carpeta '{Directori}': comprova que estigui disponible.");
                }
                catch (Exception)
                {
                    _llistaErrors.Add($"No s'ha pogut completar l'anàlisi de la carpeta '{Directori}': s'ha produït un problema inesperat.");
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
                                _fitxersDuplicats.Add(fitxer);
                            }
                            else
                            {
                                diccionariHashes.Add(hash, fitxer);
                            }
                        }
                    }
                }
            }
            else
            {
                _llistaErrors.Add("No s'ha indicat cap carpeta per analitzar.");
            }
        }



        public void BorrarDuplicats() // Mètode que esborra els fitxers duplicats del disc.
        {
            EspaiAlliberat = 0;
            _llistaErrors.Clear();
            List<string> fitxersEsborrats = new List<string>();
            foreach (string fitxer in _fitxersDuplicats)
            {
                try
                {
                    FileInfo fileInfo = new FileInfo(fitxer);
                    long midaFitxer = fileInfo.Length;
                    File.Delete(fitxer);                    // suma la mida dels fitxers borrats i els afegeix a una llista de fitxers esborrats
                    EspaiAlliberat += midaFitxer;
                    fitxersEsborrats.Add(fitxer);
                }
                catch (UnauthorizedAccessException)
                {
                    _llistaErrors.Add($"No s'ha pogut esborrar '{Path.GetFileName(fitxer)}': no hi ha permisos suficients.");
                }
                catch (IOException)
                {
                    _llistaErrors.Add($"No s'ha pogut esborrar '{Path.GetFileName(fitxer)}': pot ser que estigui en ús o ja no existeixi.");
                }
                catch (Exception)
                {
                    _llistaErrors.Add($"No s'ha pogut esborrar '{Path.GetFileName(fitxer)}': s'ha produït un problema inesperat.");
                }
            }

            EspaiAlliberar = Math.Max(0, EspaiAlliberar - EspaiAlliberat); // restem l'espai que hem alliberat del que s'havia d'alliberar

            foreach (string fitxerEsborrat in fitxersEsborrats)
            {
                _fitxersDuplicats.Remove(fitxerEsborrat); // eliminem de la llista fitxers duplicats els que hem esborrat
            }
        }



        private string CalcularHash(string nomFitxer)   // Funció que calcula i retorna el hash SHA256 com a string.
        {
            string hash = null;
            using (SHA256 mySHA256 = SHA256.Create())
            {
                try
                {
                    // calcular hash
                    using (FileStream fileStream = File.OpenRead(nomFitxer))
                    {
                        byte[] bytesHash = mySHA256.ComputeHash(fileStream);
                        hash = HashToString(bytesHash);
                    }
                }
                catch (UnauthorizedAccessException)
                {
                    _llistaErrors.Add($"No s'ha pogut llegir '{Path.GetFileName(nomFitxer)}': no hi ha permisos suficients.");
                }
                catch (IOException)
                {
                    _llistaErrors.Add($"No s'ha pogut llegir '{Path.GetFileName(nomFitxer)}': pot ser que estigui en ús o ja no existeixi.");
                }
                catch (Exception)
                {
                    _llistaErrors.Add($"No s'ha pogut llegir '{Path.GetFileName(nomFitxer)}': s'ha produït un problema inesperat.");
                }
            }

            return hash;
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



        private void NetejarEstat()
        {
            EspaiAlliberar = 0;
            EspaiAlliberat = 0;
            _fitxersDuplicats.Clear();
            _llistaErrors.Clear();
        }
    }
}