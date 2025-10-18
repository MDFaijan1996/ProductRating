using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductRating.Models
{
    public partial class prd03product_size
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Display(Name = "Id")]
        public long prd03uin { get; set; }

        [Display(Name = "Product Id")]
        public long prd03prd02uin { get; set; }

        [Display(Name = "Size Id")]
        public int prd03prd00uin { get; set; }

        [Display(Name = "Price")]
        public decimal prd03price { get; set; }

        [Display(Name = "Quantity")]
        public int prd03quantity { get; set; }

        [Display(Name = "Display Order")]
        public int prd03display_order { get; set; }

        
        [ForeignKey(nameof(prd03prd00uin))]
        public virtual prd00size prd00size { get; set; } = null!;


        [ForeignKey(nameof(prd03prd02uin))]
        public virtual prd02product prd02product { get; set; } = null!;
    }

}
