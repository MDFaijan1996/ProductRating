using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data.Entity.Validation;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductRating.Utility
{
    public static class ErrorHelper
    {
        public static string GetMsg(Exception ex)
        {
            string msg = "";
            if (ex.InnerException?.InnerException?.InnerException?.InnerException != null)
            {
                msg = msg + ex.InnerException.InnerException.InnerException.InnerException.Message;
            }
            if (ex.InnerException?.InnerException?.InnerException != null)
            {
                msg = msg + ex.InnerException.InnerException.InnerException.Message;
            }
            if (ex.InnerException?.InnerException != null)
            {
                msg = msg + ex.InnerException.InnerException.Message;
            }
            if (ex.InnerException != null)
            {
                msg = msg + ex.InnerException.Message;
            }
            msg = msg + ex.Message;
            return msg;
        }

        public static string GetMsg(DbEntityValidationException ex)
        {
            StringBuilder sb = new StringBuilder();
            foreach (var eve in ex.EntityValidationErrors)
            {
                sb.AppendFormat("Entity of type \"{0}\" in state \"{1}\" has the following validation errors:",
                    eve.Entry.Entity.GetType().Name, eve.Entry.State);
                foreach (var ve in eve.ValidationErrors)
                {
                    sb.AppendFormat("- Property: \"{0}\", Error: \"{1}\"",
                        ve.PropertyName, ve.ErrorMessage);
                }
            }
            return sb.ToString();
        }

        public static void LogException(Exception ex, DbEntityValidationException validationException = null, long? StoreId = null)
        {
            try
            {
                string msg = "";
                if (validationException != null)
                {
                    StringBuilder sb = new StringBuilder();
                    foreach (var eve in validationException.EntityValidationErrors)
                    {
                        sb.AppendFormat("Entity of type \"{0}\" in state \"{1}\" has the following validation errors:",
                            eve.Entry.Entity.GetType().Name, eve.Entry.State);
                        foreach (var ve in eve.ValidationErrors)
                        {
                            sb.AppendFormat("- Property: \"{0}\", Error: \"{1}\"",
                                ve.PropertyName, ve.ErrorMessage);
                        }
                    }
                    msg = sb.ToString();
                }
                else
                {
                    msg = JsonConvert.SerializeObject(ex, Newtonsoft.Json.Formatting.Indented,
                                    new JsonSerializerSettings
                                    {
                                        ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                                    });
                }

                SaveErrorLog(msg, StoreId);
            }
            catch (Exception exc)
            {

            }
        }

        private static void SaveErrorLog(string msg, long? StoreId)
        {
            try
            {
                string basePath = AppDomain.CurrentDomain.BaseDirectory;
                string path = Path.Combine(basePath, "Private", "Error", "StoreId_" + StoreId, "ErrorLog_" + DateTime.Now.ToString("yyyyMMdd") + ".txt");

                File.AppendAllText(path, DateTime.Now.ToString());
                File.AppendAllText(path, Environment.NewLine);

                File.AppendAllText(path, msg);
                File.AppendAllText(path, Environment.NewLine);
            }
            catch (Exception ex)
            {
            }
        }
    }
}
