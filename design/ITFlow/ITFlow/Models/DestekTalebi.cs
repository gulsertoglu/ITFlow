using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITFlow.Models
{
    internal class DestekTalebi
    {
        public int ID { get; set; }
        public int KullaniciID { get; set; }
        public int? VarlikID { get; set; }
        public int TalepDurumID { get; set; }
        public string Baslik { get; set; }
        public string Aciklama { get; set; }
        public DateTime OlusturmaTarihi { get; set; }
    }
}
