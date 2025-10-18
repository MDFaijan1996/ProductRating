using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductRating.Models
{
    public partial class prd02product
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Display(Name = "Id")]
        public long prd02uin { get; set; }

        [Display(Name = "Category Id")]
        public long prd02prd01uin { get; set; }

        [Required]
        [MaxLength(255)]
        [Display(Name = "Product Name")]
        public string prd02name { get; set; } = null!;

        [Display(Name = "Quantity")]
        public long prd02quantity { get; set; }

        [Display(Name = "Descripion")]
        public string? prd02description { get; set; }

        [Display(Name = "Price")]
        public decimal prd02price { get; set; }

        [Display(Name = "Display Order")]
        public int prd02display_order { get; set; }

        [Display(Name = "Has Size")]
        public bool prd02has_size { get; set; }

        [Display(Name = "Status")]
        public bool prd02status { get; set; }

        [Display(Name = "Deleted")]
        public bool prd02deleted { get; set; }

        [Display(Name = "Created Date")]
        public DateTime prd02created_date { get; set; }

        [Required]
        [MaxLength(255)]
        [Display(Name = "Created Name")]
        public string prd02created_name { get; set; } = null!;

        [Display(Name = "Updated Date")]
        public DateTime prd02updated_date { get; set; }

        [Required]
        [MaxLength(255)]
        [Display(Name = "Updated Name")]
        public string prd02updated_name { get; set; } = null!;


        [ForeignKey(nameof(prd02prd01uin))]
        public virtual prd01category prd01category { get; set; } = null!;

        public virtual ICollection<prd03product_size> prd03product_sizes { get; set; } = new List<prd03product_size>();

        public virtual ICollection<prd04product_image> prd04product_images { get; set; } = new List<prd04product_image>();
        public virtual ICollection<rat01rating_reviews> rat01rating_reviews { get; set; } = new List<rat01rating_reviews>();
    }
}