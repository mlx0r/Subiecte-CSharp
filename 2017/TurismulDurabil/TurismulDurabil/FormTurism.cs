using Microsoft.Data.SqlClient;
using System.Globalization;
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



        var excursii = citesteDateDinFisier(pathFinal);
        var localitati = excursii.Select(x => x.Oras).ToList();
        if (LocalitatiRepository.obtineLocalitati().Count > 0)
        {
            MessageBox.Show("Localitatile au fost deja inserate!", "Atentie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        LocalitatiRepository.salveazaLocalitati(localitati);
        localitati = LocalitatiRepository.obtineLocalitati();
        foreach (var excursie in excursii)
        {
            excursie.Oras = localitati.Find(x => string.Equals(x.Denumire, excursie.Oras.Denumire))!;
        }
        ExcursiiRepository.salveazaExcursii(excursii);

        var imageFolderPath = dialog.SelectedPath;
        var listaFisiere = Directory.GetFiles(imageFolderPath, "*.jpg", SearchOption.AllDirectories);
        var imagini = new List<Imagine>();
        var cifre = Enumerable.Range(0, 10).Select(x => (char)(x + '0')).ToArray();

        foreach (var path in listaFisiere)
        {
            string fisierFaraExtensie = Path.GetFileNameWithoutExtension(path);
            string numeOras = fisierFaraExtensie.TrimEnd(cifre);
            var localitate = localitati.First(x => string.Equals(x.Denumire, numeOras));
            var imagine = new Imagine
            {
                CaleFisier = path,
                Localitate = localitate,
            };
            imagini.Add(imagine);
        }
        MessageBox.Show($"{imagini.Count()}");
        ImaginiRepository.salveazaImagini(imagini);
    }

    private List<Excursie> citesteDateDinFisier(string pathFinal)
    {
        var textFisier = File.ReadAllLines(pathFinal);
        List<Excursie> excursii = [];

        foreach (var rand in textFisier)
        {
            var tokens = rand.Split('*', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
            var numeLocalitate = tokens[0];
            var frecventa = Enum.Parse<FrecventaExcursie>(tokens[1], ignoreCase: true);
            var esteOcazional = frecventa == FrecventaExcursie.Ocazional;
            var dataStartRaw = esteOcazional ? tokens[2] : null;
            var dataFinalRaw = esteOcazional ? tokens[3] : null;
            var numarZiRaw = esteOcazional ? "0" : tokens[2];

            var localitate = new Localitate
            {
                Denumire = numeLocalitate
            };

            var excursie = new Excursie
            {
                Oras = localitate,
                Frecventa = frecventa,
                Zi = int.Parse(numarZiRaw),
                DataStart = dataStartRaw == null ? null : DateOnly.ParseExact(dataStartRaw, "dd.MM.yyyy"),
                DataFinal = dataFinalRaw == null ? null : DateOnly.ParseExact(dataFinalRaw, "dd.MM.yyyy")
            };

            excursii.Add(excursie);
        }
        return excursii;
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
