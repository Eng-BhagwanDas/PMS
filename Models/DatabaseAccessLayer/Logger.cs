using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;

namespace Property_Management_System.Models.DatabaseAccessLayer
{
    public class Logger
    {

        public void LogCreation(string message, string type)
        {
            try
            {
                if (!Directory.Exists(HttpContext.Current.Server.MapPath("\\Log")))
                {
                    Directory.CreateDirectory(HttpContext.Current.Server.MapPath("\\Log"));
                }
                string logFilename = "Log_" + DateTime.Now.ToLongDateString() + ".txt";
                string logFilePath = @"\Log\" + logFilename;
                //Validate log file exist or not
                if (!File.Exists(HttpContext.Current.Server.MapPath(logFilePath)))
                {
                    File.Create(HttpContext.Current.Server.MapPath(logFilePath));
                }
                message = DateTime.Now.ToString() + " : " + type + ":" + message;
                using (StreamWriter file = new StreamWriter(HttpContext.Current.Server.MapPath(logFilePath), true))
                {
                    file.Write(message + "\r\n");

                    file.Close();
                }
            }
            catch (Exception ex)
            {
                
            }
        }
    }
}