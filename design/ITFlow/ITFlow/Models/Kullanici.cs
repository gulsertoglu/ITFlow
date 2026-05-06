using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITFlow.Models
{
    internal class Kullanici
    {
        
            public int ID { get; set; }
            public string Ad { get; set; }
            public string Soyad { get; set; }
            public string Email { get; set; }
            public string Sifre { get; set; }
            public int BolumID { get; set; }
            public int RolID { get; set; }

            public string TamAd => $"{Ad} {Soyad}";
       
     }
}
