using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITFlow.Models
{
    internal class Varlik
    {
        public int ID { get; set; }
        public int ModelID { get; set; }
        public int KategoriID { get; set; }
        public int DurumID { get; set; }
        public int? ZimmetliKisiID { get; set; } // Soru işareti 'boş olabilir' (NULL) demek
        public string SeriNo { get; set; }
    }
}
