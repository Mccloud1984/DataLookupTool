using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLookupTool
{
    internal static class Variables
    {
        public static string ExcelDataConnection = ConfigurationManager.AppSettings.AllKeys.Contains("ExcelDataConnection") ?
            ConfigurationManager.AppSettings["ExcelDataConnection"] : "Provider=Microsoft.Jet.OLEDB.4.0;Data Source={FilePath};Extended Properties='Excel 8.0;HDR=Yes'";
    }
}
