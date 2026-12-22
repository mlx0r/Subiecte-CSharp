using Microsoft.Data.SqlClient;
using System.Data;

namespace TurismulDurabil;

internal static class ExcursiiRepository
{
    public static List<Excursie> obtineExcursii()
    {
        var excursii = new List<Excursie>();
        var localitati = LocalitatiRepository.obtineLocalitati();
        var dtExcursii = new DataTable();
        var connStr = Utils.ConnStr();
        var conn = new SqlConnection()
        {
            ConnectionString = connStr
        };
        var adapter = new SqlDataAdapter();
        conn.Open();
        var cmd = new SqlCommand()
        {
            Connection = conn,
            CommandText = "SELECT * FROM Planificari"
        };
        adapter.SelectCommand = cmd;
        adapter.Fill(dtExcursii);

        foreach (DataRow rand in dtExcursii.Rows)
        {
            var frecvRaw = rand["Frecventa"].ToString();
            Enum.TryParse<FrecventaExcursie>(frecvRaw, ignoreCase: true, out var frecventa);
            var excursie = new Excursie
            {
                
                Id = (int)rand["IdVizita"],
                Frecventa = frecventa,
                DataStart =  rand["DataStart"] is DBNull ? null : DateOnly.FromDateTime(Convert.ToDateTime((rand["DataStart"]))),
                DataFinal = rand["DataStop"] is DBNull ? null : DateOnly.FromDateTime(Convert.ToDateTime((rand["DataStop"]))),
                
            };
            foreach (var localitate in localitati)
            {
                if(localitate.Id == (int) rand["IdLocalitate"])
                {
                    excursie.Oras = localitate;
                    break;
                }
            }
            excursii.Add(excursie);
        }
        return excursii;
    }

    public static void salveazaExcursii(List<Excursie> excursii)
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
        foreach (var excursie in excursii)
        {
            cmd.CommandText = "INSERT INTO Planificari (IDLocalitate, Frecventa, DataStart, DataStop, Ziua) VALUES (@IDLocalitate, @Frecv, @DataStart, @DataStop, @Ziua)";
            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@IDLocalitate", excursie.Oras.Id);
            cmd.Parameters.AddWithValue("@Frecv", excursie.Frecventa.ToString());
            cmd.Parameters.AddWithValue("@DataStart", excursie.DataStart);
            cmd.Parameters.AddWithValue("@DataStop", excursie.DataFinal);
            cmd.ExecuteNonQuery();
        }
    }
}