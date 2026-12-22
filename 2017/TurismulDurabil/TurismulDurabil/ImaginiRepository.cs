using Microsoft.Data.SqlClient;

namespace TurismulDurabil;

internal static class ImaginiRepository
{
    public static void salveazaImagini(List<Imagine> imagini)
    {
        char[] cifre = { '0', '1', '2', '3', '4', '5', '6', '7', '8', '9' };
        var connStr = Utils.ConnStr();
        var conn = new SqlConnection()
        {
            ConnectionString = connStr
        };
        conn.Open();
        var cmd = new SqlCommand()
        {
            Connection = conn,
            CommandText = "INSERT INTO Imagini (IDLocalitate, CaleFisier) VALUES (@IdLocalitate, @CaleFisier)"
        };
        foreach (var imagine in imagini)
        {
            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@IdLocalitate", imagine.Localitate.Id);
            cmd.Parameters.AddWithValue("@CaleFisier", imagine.CaleFisier);
            cmd.ExecuteNonQuery();
        }
    }
}
