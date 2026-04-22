using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProiectPAWPAW
{
    public class Traducere
    {
        public string CuvantRomana { get; set; }
        public string CuvantEngleza { get; set; }
        public string Explicatie { get; set; }

        public Traducere(string cuvantRo, string cuvantEn, string explicatie)
        {
            CuvantRomana = cuvantRo;
            CuvantEngleza = cuvantEn;
            Explicatie = explicatie;
        }

        public override string ToString()
        {
            return $"{CuvantRomana} → {CuvantEngleza} ({Explicatie})";
        }
    }
}
