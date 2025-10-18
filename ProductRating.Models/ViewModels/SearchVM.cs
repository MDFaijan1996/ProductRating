using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductRating.Models.ViewModels
{
    public class SearchVM
    {
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public byte? ReviewCategoryId { get; set; }
    }
}
