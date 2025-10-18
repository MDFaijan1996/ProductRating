using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductRating.Models.ViewModels
{
    public class DashboardVM
    {
        public int CategoryCount {  get; set; }
        public int ProductCount {  get; set; }
        public int TotalRating {  get; set; }
    }
}
