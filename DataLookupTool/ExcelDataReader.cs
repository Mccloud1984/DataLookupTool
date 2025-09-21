using System;
using System.Collections.ObjectModel;

namespace DataLookupTool
{

    public class ExcelDataReader
    {
        const string FILEPATHREPLACEMENT = "{FilePath}";

        private OleConnector ExcelConnector = null;

        public string ExcelPath { get; private set; }

        public ReadOnlyObservableCollection<string> ExcelSheets { get; private set; }

	    private ExcelDataReader(string excelPath)
	    {
            ExcelConnector = new OleConnector();
            ExcelConnector.CreateOleConnection(getExcelConnectin(excelPath));
            ExcelSheets = ExcelConnector.Tables;

	    }

        private string getExcelConnectin(string excelPath)
        {
            return (Variables.ExcelDataConnection ?? "").Replace(FILEPATHREPLACEMENT, excelPath);
        }
        
        public static ExcelDataReader CreateReader(string excelPath)
        {
            return new ExcelDataReader(excelPath);
        }
    }
}