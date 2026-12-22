using Microsoft.Data.SqlClient;
using System.Data;

namespace TurismulDurabil;

internal static class LocalitatiRepository
{
    public static List<Localitate> obtineLocalitati()
    {
        List<Localitate> listaLocaltati = [];
        var dtLocalitati = new DataTable();
        var connStr = Utils.ConnStr();
        var conn = new SqlConnection()
        {
            ConnectionString = connStr
        };
        var cmd = new SqlCommand()
        {
            Connection = conn,
            CommandText = "SELECT IdLocalitate, Nume FROM Localitati"
        };
        conn.Open();
        var adapter = new SqlDataAdapter()
        {
            SelectCommand = cmd
        };
        adapter.Fill(dtLocalitati);
        foreach (DataRow rand in dtLocalitati.Rows)
        {
            var localitate = new Localitate
            {
                Id = (int)rand["IdLocalitate"],
                Denumire = (string) rand["Nume"]
            };
            listaLocaltati.Add(localitate);
        }

        return listaLocaltati;
    }

    public static void salveazaLocalitati(List<Localitate> localitati)
    {
        var connStr = Utils.ConnStr();
        var conn = new SqlConnection()
        {
            ConnectionString = connStr
        };
        conn.Open();
        var cmd = new SqlCommand()
        {
            Connection = conn
        };
        foreach (var localitate in localitati)
        {
            cmd.CommandText = "INSERT INTO Localitati (Nume) VALUES (@Nume)";
            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@Nume", localitate.Denumire);
            cmd.ExecuteNonQuery();
        }
    }
}
