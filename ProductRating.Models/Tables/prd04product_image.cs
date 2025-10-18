using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductRating.Models
{
    public partial class prd04product_image
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Display(Name = "Id")]
        public long prd04uin { get; set; }

        [Display(Name = "Prody=uct Id")]
        public long prd04prd02uin { get; set; }

        [Display(Name = "Image Path")]
        public string prd04image_path { get; set; } = null!;

        [Display(Name = "Image Name")]
        public string prd04image_name { get; set; } = null!;

        [ForeignKey(nameof(prd04prd02uin))]
        public virtual prd02product prd02product { get; set; } = null!;
    }

}
