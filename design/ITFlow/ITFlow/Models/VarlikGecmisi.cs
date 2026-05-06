using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITFlow.Models
{
    internal class VarlikGecmisi
    {
        public int ID { get; set; }
        public int VarlikID { get; set; }
        public int? EskiKullaniciID { get; set; }
        public int YeniKullaniciID { get; set; }
        public DateTime IslemTarihi { get; set; }
        public string IslemNotu { get; set; }
    }
}
