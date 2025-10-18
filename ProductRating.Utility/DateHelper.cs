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
    public static class DateHelper
    {
        public static string GetDate(DateTime? value)
        {
            return (value != null ? value.Value.ToString("yyyy-MM-dd") : "");
        }
        public static string GetDateTime(DateTime? value)
        {
            return (value != null ? value.Value.ToString("yyyy-MM-dd HH:mm") : "");
        }
        public static string GetDate(DateTime value) => value.ToString("yyyy-MM-dd");
        public static string GetDate_ddMMyyyy(DateTime? value)
        {
            return (value != null ? value.Value.ToString("dd-MM-yyyy") : "");
        }
        public static string FantasyUnicodeDate(String value) => value != null ? value.Replace("-", "÷") : "";

    }
}
