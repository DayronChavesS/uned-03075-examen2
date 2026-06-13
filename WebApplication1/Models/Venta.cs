using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace PIZZAGRILL_WEB.Models
{
    [Table("Venta")]
    public class Venta
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }
        
        [ForeignKey("ID")]
        public virtual Producto Producto { get; set; }
        public int PrecioVenta { get; set; }
        [Range(1, 10)]
        public int CostoDeProduccion { get; set; }
        public int Ganancia { get; set; }
    }
}
