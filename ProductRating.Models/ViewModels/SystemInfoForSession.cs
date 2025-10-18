using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductRating.Models.ViewModels
{
    public class SystemInfoForSession
    {
        private readonly ISession _ActiveSession;

        public SystemInfoForSession(IHttpContextAccessor httpContextAccessor)
        {
            _ActiveSession = httpContextAccessor.HttpContext.Session;
        }

        public bool IsLoggedIn
        {
            get => Boolean.Parse(_ActiveSession.GetString("IsLoggedIn")??"false");
            set => _ActiveSession.SetString("IsLoggedIn", value.ToString());
        }

        public string UserId
        {
            get => _ActiveSession.GetString("UserId");
            set => _ActiveSession.SetString("UserId", value);
        }

        public string UserName
        {
            get => _ActiveSession.GetString("UserName");
            set => _ActiveSession.SetString("UserName", value);
        }

        public bool IsSuperAdmin
        {
            get => Boolean.Parse(_ActiveSession.GetString("IsSuperAdmin")??"false");
            set => _ActiveSession.SetString("IsSuperAdmin", value.ToString());
        }

        public DateTime CurrentDate
        {
            get => DateTime.Now;
        }

        public void ClearAll()
        {
            _ActiveSession.Clear();
        }
    }
}
