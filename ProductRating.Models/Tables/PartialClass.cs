using Microsoft.AspNetCore.Http;
using ProductRating.Models.ViewModels;
using ProductRating.Utility;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductRating.Models
{
    public partial class prd04product_image
    {
        [NotMapped]
        public IFormFile SelectedFile { get; set; }
        public string image_full_path => prd04image_path + prd04image_name;
    }

    public partial class prd02product
    {
        [NotMapped]
        public string? prd_price => prd02has_size ? string.Join(" | ", prd03product_sizes.OrderByDescending(x => x.prd03price).Select(x => x.prd03price)) : prd02price.ToString();

        [NotMapped]
        public int TotalRating => rat01rating_reviews.Count();
        [NotMapped]
        public double averageRating => rat01rating_reviews.Any() ? rat01rating_reviews.Average(x => x.rat01rating) : 0;

        [NotMapped]
        public string GetRatingStar
        {
            get
            {
                string rating = "";
                for (int i = 1; i <= 5; i++)
                {
                    if (i <= Math.Floor(averageRating))
                    {
                        rating += "<i class='fas fa-star text-gold'></i>";
                    }
                    else if (i == Math.Ceiling(averageRating) && averageRating % 1 != 0)
                    {
                        rating += "<i class='fas fa-star-half text-gold'></i>";
                    }
                    else
                    {
                        rating += "<i class='fas fa-star'></i>";
                    }
                }
                return rating;
            }
        }
    }

    public partial class rat01rating_reviews
    {
        [NotMapped]
        public string GetRatingStar
        {
            get
            {
                string rating = "";
                for (int i = 1; i <= 5; i++)
                {
                    if (i <= rat01rating)
                    {
                        rating += "<i class='fas fa-star text-gold'></i>";
                    }
                    else
                    {
                        rating += "<i class='fas fa-star'></i>";
                    }
                }
                return rating;
            }
        }

        [NotMapped]
        public string GetCategory
        {
            get
            {
                string category = "";
                if (rat01rating >= 0 && rat01rating < 2)
                {
                    category = "Worst";
                }
                else if (rat01rating >= 2 && rat01rating < 3)
                {
                    category = "Bad";
                }
                else
                {
                    category = "Good";
                }
                return category;
            }
        }
    }
}