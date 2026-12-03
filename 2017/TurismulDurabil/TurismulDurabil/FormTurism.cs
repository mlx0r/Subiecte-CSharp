namespace TurismulDurabil;

public partial class FormTurism : System.Windows.Forms.Form
{
    public FormTurism()
    {
        InitializeComponent();
    }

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
        MessageBox.Show("Nr localitati memorate:", $"{listaLocalitati.Count}");
    }

    private List<Localitate> citesteDateDinFisier(string pathFinal)
    {
        var textFisier = File.ReadAllLines(pathFinal);
        List<Localitate> listaLocalitati = new();

        foreach (var rand in textFisier)
        {
            var tokens = rand.Split('*');
            var localitate = new Localitate()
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
}
