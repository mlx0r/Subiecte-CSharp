using Microsoft.Data.SqlClient;
using System.Globalization;
namespace TurismulDurabil;

public partial class FormTurism : System.Windows.Forms.Form
{
    public FormTurism()
    {
        InitializeComponent();
    }
    //TODO: managing to insert image file paths into DB
    private void buttonInitializare_Click(object sender, EventArgs e)
    {
        FolderBrowserDialog dialog = new();
        DialogResult result = dialog.ShowDialog();
        if (result != DialogResult.OK)
        {
            MessageBox.Show("Alege un folder", "Atentie", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
            dialog.ShowDialog();
            return;
        }
        var pathFinal = dialog.SelectedPath + @"/planificari.txt";
        if (!File.Exists(pathFinal))
        {
            MessageBox.Show("Nu exista fisierul planificari.txt in acest folder", "Atentie", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }
        var listaLocalitati = citesteDateDinFisier(pathFinal);
        incarcaFisierTxtInDB(listaLocalitati);
        var listaFisiere = Directory.GetFiles(dialog.SelectedPath, "*.jpg", SearchOption.AllDirectories);
        incarcaImaginiInDB(listaFisiere, dialog.SelectedPath);
    }

    private void incarcaImaginiInDB(string[] listaFisiere, string path)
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
        foreach (var fisier in listaFisiere)
        {
            string fisierFaraExtensie = Path.GetFileNameWithoutExtension(fisier);
            string numeOras = fisierFaraExtensie.TrimEnd(cifre);
            var loc = new Excursie
            {
                Denumire = numeOras
            };
            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@IdLocalitate", loc.obtineIdDinDB());
            cmd.Parameters.AddWithValue("@CaleFisier", fisier);
            cmd.ExecuteNonQuery();
        }
    }

    private void incarcaFisierTxtInDB(List<Excursie> listaExcursii)
    {
        incarcaInLocalitati(listaExcursii);
        incarcaInPlanificari(listaExcursii);
    }

    private void incarcaInPlanificari(List<Excursie> listaExcursii)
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
        if(listaExcursii.Count > 0)
        {
            return;
        }
        foreach (var excursie in listaExcursii)
        {
            if (excursie.Tip == "ocazional")
            {
                var dataStart = DateOnly.ParseExact(excursie.DataStart, "dd.MM.yyyy", CultureInfo.InvariantCulture);
                var dataStop = DateOnly.ParseExact(excursie.DataFinal, "dd.MM.yyyy", CultureInfo.InvariantCulture);
                cmd.CommandText = "INSERT INTO Planificari (IDLocalitate, Frecventa, DataStart, DataStop) VALUES (@IDLocalitate, @Frecv, @DataStart, @DataStop)";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@IDLocalitate", excursie.obtineIdDinDB());
                cmd.Parameters.AddWithValue("@Frecv", excursie.Tip);
                cmd.Parameters.AddWithValue("@DataStart", dataStart);
                cmd.Parameters.AddWithValue("@DataStop", dataStop);
                cmd.ExecuteNonQuery();
                continue;
            }
            cmd.CommandText = "INSERT INTO Planificari (IDLocalitate, Frecventa, Ziua) VALUES (@IDLocalitate, @Frecv, @Ziua)";
            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@IDLocalitate", excursie.obtineIdDinDB());
            cmd.Parameters.AddWithValue("@Frecv", excursie.Tip);
            cmd.Parameters.AddWithValue("@Ziua", excursie.Zi);
            cmd.ExecuteNonQuery();
        }
    }
    private void incarcaInLocalitati(List<Excursie> listaExcursii)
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
            CommandText = "INSERT INTO Localitati (Nume) VALUES (@Nume)"
        };
        if(listaExcursii.Count > 0)
        {
            return;
        }
        for (int i = 0; i < listaExcursii.Count; i++)
        {
            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@Nume", listaExcursii[i].Denumire);
            cmd.ExecuteNonQuery();
        }
    }

    private List<Excursie> citesteDateDinFisier(string pathFinal)
    {
        var textFisier = File.ReadAllLines(pathFinal);
        List<Excursie> listaLocalitati = new();

        foreach (var rand in textFisier)
        {
            var tokens = rand.Split('*');
            var localitate = new Excursie()
            {
                Denumire = tokens[0].Trim(),
                Tip = tokens[1].Trim()
            };
            if (tokens[1].Trim() == "ocazional")
            {
                localitate.DataStart = tokens[2].Trim();
                localitate.DataFinal = tokens[3].Trim();
                listaLocalitati.Add(localitate);
                continue;
            }
            else
            {
                localitate.Zi = int.Parse(tokens[2].Trim());
            }
            listaLocalitati.Add(localitate);
        }
        return listaLocalitati;
    }

    private void buttonGenPoster_Click(object sender, EventArgs e)
    {
        var form = new FormGenereazaPoster();
        this.Hide();
        form.Show();
    }

    private void buttonVizExcursie_Click(object sender, EventArgs e)
    {
        var form = new FormVizualizareExcursie();
        this.Hide();
        form.Show();
    }
}
