using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductRating.Utility.ViewModel
{
    public class SMTPSettings
    {
        public string SMTPServer { get; set; }
        public string SMTPFrom { get; set; }
        public string SMTPUser { get; set; }
        public int SMTPPort { get; set; }
        public string SMTPPassword { get; set; }
        public bool EnableSSL { get; set; }
        public bool HasEmailNotification { get; set; }
    }
}
