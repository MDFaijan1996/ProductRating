using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductRating.Models
{
    public partial class rat01rating_reviews
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Display(Name = "Id")] 
        public long rat01uin { get; set; }

        [Display(Name = "Rating")]
        public int rat01rating { get; set; }
        
        [Display(Name = "Review Message")] 
        public string? rat01message { get; set; }
        
        [Display(Name = "Rating Date")]
        public DateTime rat01created_date { get; set; }

        [Display(Name = "Rating Updated Date")]
        public DateTime rat01updated_date { get; set; }

        public long rat01prd02uin { get;set; }

        [Required]
        [MaxLength(255)]
        public string UserId { get;set; }

        [Required]
        [MaxLength(255)]
        public string UserName { get;set; }


        [ForeignKey(nameof(rat01prd02uin))]
        public virtual prd02product prd02product { get; set; } = null!;

    }
}
