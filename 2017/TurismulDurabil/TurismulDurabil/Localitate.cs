using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace TurismulDurabil;

internal class Localitate
{
    public string Denumire { get; set; }
    public string Tip { get; set; }
    public int Zi { get; set; }
    public string DataStart { get; set; }
    public string DataFinal { get; set; }
    public int obtineIdDinDB()
    {
        var connStr = Utils.ConnStr();
        var conn = new SqlConnection()
        {
            ConnectionString = connStr
        };
        conn.Open();
        var cmd = new SqlCommand()
        {
            Connection = conn,
            CommandText = "SELECT IDLocalitate FROM Localitati WHERE Nume = @NumeLocalitate"
        };
        cmd.Parameters.AddWithValue("@NumeLocalitate", this.Denumire);
        var id = cmd.ExecuteScalar();
        return (int)id;
    }
}
