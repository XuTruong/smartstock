using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using BusinessObjects.Base;
using BusinessObjects.Stock;

namespace BusinessObjects.Procurement
{
    public class ReceiptDetailSerial : BaseEntity
    {
        [Key]
        public int ReceiptDetailSerialID { get; set; }
        
        [ForeignKey("GoodsReceiptDetail")]
        public int ReceiptDetailID { get; set; }
        
        [ForeignKey("Serial")]
        public int SerialID { get; set; }

        public virtual GoodsReceiptDetail GoodsReceiptDetail { get; set; }
        public virtual Serial Serial { get; set; }
    }
}
