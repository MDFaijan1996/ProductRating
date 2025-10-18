using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductRating.Models
{
    public partial class prd01category
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Display(Name = "Id")]
        public long prd01uin { get; set; }

        [Required]
        [MaxLength(255)] 
        [Display(Name = "Category Name")]
        public string prd01name { get; set; } = null!;

        [Required]
        [Display(Name = "Display Order")]
        public int prd01display_order { get; set; }

        [Display(Name = "Status")]
        public bool prd01status { get; set; }

        [Display(Name = "Deleted")]
        public bool prd01deleted { get; set; }

        [Display(Name = "Created Date")]
        public DateTime prd01created_date { get; set; }

        [Required]
        [MaxLength(255)]
        [Display(Name = "Created Name")]
        public string prd01created_name { get; set; } = null!;

        [Display(Name = "Updated Date")]
        public DateTime prd01updated_date { get; set; }

        [Required]
        [MaxLength(255)]
        [Display(Name = "Updated Name")]
        public string prd01updated_name { get; set; } = null!;

        [Display(Name = "Description")]
        public string? prd01description { get; set; }

        public virtual ICollection<prd02product> prd02products { get; set; } = new List<prd02product>();
    }
}