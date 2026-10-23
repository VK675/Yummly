using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.OleDb;
using System.Data;

namespace Yummly.Controller
{
    class Query
    {
        OleDbConnection connection;
        OleDbCommand command;
        OleDbDataAdapter dataAdapter;
        DataTable bufferTable;

        public Query(string Conn)
        {
            connection = new OleDbConnection(Conn);
            bufferTable = new DataTable();
        }

        public DataTable UpdateInformation()
        {
            connection.Open();
            dataAdapter = new OleDbDataAdapter("SELECT * FROM PERSON", connection);

            bufferTable.Clear();
            dataAdapter.Fill(bufferTable);
            connection.Close();
            return bufferTable;
        }

        public void AddInformation(string tittle, string Recipe)
        {
            connection.Open();
            command = new OleDbCommand("INSERT INTO PERSON (TITTLE, RECIPE) VALUES (@tittle, @Recipe)", connection);
            command.Parameters.AddWithValue("@tittle", tittle);
            command.Parameters.AddWithValue("@Recipe", Recipe);

            command.ExecuteNonQuery();
            connection.Close();
        }
        public void EditInformation(string oldTittle, string newTittle, string newRecipe)
        {
            connection.Open();
            command = new OleDbCommand(
                "UPDATE PERSON SET TITTLE = @newTittle, RECIPE = @newRecipe WHERE TITTLE = @oldTittle", connection);
            command.Parameters.AddWithValue("@newTittle", newTittle);
            command.Parameters.AddWithValue("@newRecipe", newRecipe);
            command.Parameters.AddWithValue("@oldTittle", oldTittle);
            command.ExecuteNonQuery();
            connection.Close();
        }



        public void DeleteInformation(string tittle)
        {
            connection.Open();
            command = new OleDbCommand("DELETE FROM PERSON WHERE TITTLE = @tittle", connection);
            command.Parameters.AddWithValue("@tittle", tittle);
            command.ExecuteNonQuery();
            connection.Close();

        }
    }
}