using System;
using System.Collections.ObjectModel;
using System.Data;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLookupTool
{
    internal class OleConnector
    {
        const string SCHEMATABLENAMECOLUMN = "TABLE_NAME";

        private OleDbConnection oleConnection = null;
        private OleDbCommand oleCommand = null;

        public ReadOnlyObservableCollection<string> Tables
        {
            get
            {
                return new ReadOnlyObservableCollection<string>( _tables);
            }
        }
        private ObservableCollection<string> _tables;

        public void CreateOleConnection(string ConnectionString)
        {
            try
            {
                if (oleConnection?.State != ConnectionState.Closed)
                {
                    try
                    {
                        oleConnection.Close();
                    }
                    catch (Exception)
                    {
                        oleConnection = null;
                    }
                }
                oleConnection = new OleDbConnection(ConnectionString);
                oleCommand = new OleDbCommand()
                {
                    Connection = oleConnection
                };
                oleConnection.Open();
                DataTable dtExcelSchema;
                dtExcelSchema = oleConnection.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
                oleConnection.Close();
                _tables = new ObservableCollection<string>();
                if (dtExcelSchema == null) throw new OleSchemaTableNotFoundException("Failed to pull table schema.");
                if (dtExcelSchema.Rows.Count == 0) return;
                for (int i = 0; i < dtExcelSchema.Rows.Count; i++)
                {
                    DataRow rw = dtExcelSchema.Rows[i];
                    _tables.Add(rw[SCHEMATABLENAMECOLUMN].ToString());
                }
            }
            catch (Exception)
            {
                throw;
            }
            
        }
        
    }

    [Serializable]
    public class OleSchemaTableNotFoundException : Exception
    {
        public OleSchemaTableNotFoundException() { }
        public OleSchemaTableNotFoundException(string message) : base(message) { }
        public OleSchemaTableNotFoundException(string message, Exception inner) : base(message, inner) { }
        protected OleSchemaTableNotFoundException(
          System.Runtime.Serialization.SerializationInfo info,
          System.Runtime.Serialization.StreamingContext context) : base(info, context) { }
    }
}
