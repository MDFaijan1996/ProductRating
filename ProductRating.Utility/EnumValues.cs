using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductRating.Utility
{
    public enum EnumReviewCategory
    {
        Good, // Rating >=3
        Bad,  // Rating >= 2 and Rating < 3
        Worst // Rating < 2
    }
}
