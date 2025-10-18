using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductRating.Models
{
    public partial class prd00size
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int prd00uin { get; set; }
        
        [Required]
        [MaxLength(255)]
        public string prd00size_name { get; set; } = null!;
        
        [Required]
        public DateTime prd00created_date { get; set; }
        
        [Required]
        [MaxLength(255)] 
        public string prd00created_name { get; set; } = null!;
        
        [Required]
        public DateTime prd00updated_date { get; set; }
        
        [Required]
        [MaxLength(255)] 
        public string prd00updated_name { get; set; } = null!;

        public bool prd00status { get; set; }

        public bool prd00deleted { get; set; }


        public virtual ICollection<prd03product_size> prd03product_sizes { get; set; } = new List<prd03product_size>();
    }

}