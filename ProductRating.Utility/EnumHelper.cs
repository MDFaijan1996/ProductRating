using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ProductRating.Utility
{
    public struct _SelectListItem
    {
        public string BindField { get; set; }
        public string DisplayField { get; set; }
    }

    public class EnumHelper
    {
        public static List<_SelectListItem> GetEnumList<T>()
        {
            var list = new List<_SelectListItem>();
            foreach (var e in Enum.GetValues(typeof(T)))
            {
                list.Add(new _SelectListItem()
                {
                    DisplayField = e.ToString(),
                    BindField = ((int)e).ToString()
                });
            }
            return list;
        }
    }
}
