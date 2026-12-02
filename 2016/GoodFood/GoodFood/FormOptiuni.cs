using Microsoft.Data.SqlClient;
using System.Data;
using System.Runtime.CompilerServices;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace GoodFood;

public partial class FormOptiuni : Form
{
    private const string headerCantitate = "Cantitate";
    private const string headerAdauga = "Adauga";
    public FormOptiuni()
    {
        InitializeComponent();
    }

    private void buttonCalcKcal_Click(object sender, EventArgs e)
    {
        int valAni = int.Parse(textBoxAni.Text);
        int valInaltime = int.Parse(textBoxInaltime.Text);
        int valGreutate = int.Parse(textBoxGreutate.Text);

        int suma = valAni + valInaltime + valGreutate;

        textBoxNecesarKcal.ReadOnly = true;

        if (suma < 250)
        {
            textBoxNecesarKcal.Text = "1800";
        }
        if (suma >= 250 && suma <= 275)
        {
            textBoxNecesarKcal.Text = "2200";
        }
        if (suma > 275)
        {
            textBoxNecesarKcal.Text = "2500";
        }
    }

    private List<Produs> extrageProduseDinFisier()
    {

        var lines = File.ReadAllLines("meniu.txt");
        var produse = new List<Produs>();
        for (int i = 1; i < lines.Length; i++)
        {
            var line = lines[i];
            if (lines[i] == "")
            {
                continue;
            }
            var tokens = line.Split(';');
            var produs = new Produs()
            {
                Id = int.Parse(tokens[0]),
                Denumire = tokens[1],
                Descriere = tokens[2],
                Pret = int.Parse(tokens[3]),
                Kcal = int.Parse(tokens[4]),
                Felul = int.Parse(tokens[5])
            };
            produse.Add(produs);
        }
        return produse;
    }

    private void insereazaProduseInDB(List<Produs> listProduse)
    {
        var connStr = Utils.ConnStr;
        var conn = new SqlConnection()
        {
            ConnectionString = connStr
        };
        conn.Open();
        const string sql = "SELECT COUNT(*) FROM Meniu";

        var cmd = new SqlCommand()
        {
            CommandText = sql,
            Connection = conn
        };
        int nrProduse = (int)cmd.ExecuteScalar();
        if (nrProduse > 0)
        {
            return;
        }

        foreach (var produs in listProduse)
        {
            cmd.CommandText =
                """
                INSERT INTO Meniu 
                (denumire_produs, descriere, pret, kcal, felul) 
                VALUES 
                (@Denumire, @Descriere, @Pret, @Kcal, @Felul)
                """;
            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@Denumire", produs.Denumire);
            cmd.Parameters.AddWithValue("@Descriere", produs.Descriere);
            cmd.Parameters.AddWithValue("@Pret", produs.Pret);
            cmd.Parameters.AddWithValue("@Kcal", produs.Kcal);
            cmd.Parameters.AddWithValue("@Felul", produs.Felul);
            cmd.ExecuteNonQuery();
        }
    }

    private void tabPageComanda_Click(object sender, EventArgs e)
    {

    }

    private void tabControlOptiuni_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (tabControlOptiuni.SelectedTab == tabPageComanda)
        {
            afiseazaMeniuri();
        }
        if (tabControlOptiuni.SelectedTab == tabPageGenMeniu)
        {
            textBoxNecesarZilnicKcal.Text = UserLogged.Current.Kcal.ToString();
        }
        if(tabControlOptiuni.SelectedTab == tabPageGraficKcal)
        {
            afisareGraficKcal();
        }
    }

    private void afisareGraficKcal()
    {
        
    }

    private void afiseazaMeniuri()
    {
        List<Produs> listaProduse = extrageProduseDinFisier();
        insereazaProduseInDB(listaProduse);
        dgvComanda.DataSource = listaProduse;
        dgvComanda.ReadOnly = false;

        DataGridViewTextBoxColumn colCantitate = new()
        {
            Name = headerCantitate,
            HeaderText = headerCantitate,
            ReadOnly = false,
            ValueType = typeof(int),
            CellTemplate = new DataGridViewTextBoxCell
            {
                Value = 0,
                ValueType = typeof(int)
            },
            //DefaultCellStyle = new DataGridViewCellStyle
            //{
            //    NullValue = "0"
            //}
        };
        dgvComanda.Columns.Add(colCantitate);
        DataGridViewButtonColumn colBtnAdauga = new()
        {
            Name = headerAdauga,
            UseColumnTextForButtonValue = true,
            Text = headerAdauga,
            HeaderText = headerAdauga
        };
        dgvComanda.Columns.Add(colBtnAdauga);
        foreach (DataGridViewColumn col in dgvComanda.Columns)
        {
            if (col.HeaderText == headerCantitate)
            {
                continue;
            }
            col.ReadOnly = true;
        }
        foreach (DataGridViewRow row in dgvComanda.Rows)
        {
            row.Cells[headerCantitate].Value = 0;
        }
        textBoxKcal.Text = UserLogged.Current.Kcal.ToString();
    }


    private void dgvComanda_CellContentClick(object sender, DataGridViewCellEventArgs e)
    {
        DataGridViewColumn? currColumn = null;
        foreach (DataGridViewColumn col in dgvComanda.Columns)
        {
            if (col.Index == e.ColumnIndex)
            {
                currColumn = col;
            }
        }
        if (currColumn?.HeaderText != headerAdauga)
        {
            return;
        }

        dgvComanda_CellAdaugaClick(e);
    }

    private void dgvComanda_CellAdaugaClick(DataGridViewCellEventArgs e)
    {
        var colCantitate = getColumnByText(dgvComanda, headerCantitate);
        if (colCantitate == null)
        {
            return;
        }

        var cantitateRaw = dgvComanda.Rows[e.RowIndex].Cells[colCantitate.Index].Value;
        if (!int.TryParse(cantitateRaw?.ToString(), out var cantitate))
        {
            cantitate = 0;
        }
        cantitate++;

        dgvComanda.Rows[e.RowIndex].Cells[colCantitate.Index].Value = cantitate;
        refreshTotaluri();
    }

    private static DataGridViewColumn? getColumnByText(DataGridView dgv, string text)
    {
        foreach (DataGridViewColumn col in dgv.Columns)
        {
            if (string.Equals(col.HeaderText, text, StringComparison.OrdinalIgnoreCase))
            {
                return col;
            }
        }

        return null;
    }

    private void dgvMeniuri_CellValueChanged(object sender, DataGridViewCellEventArgs e)
    {
        if (e.ColumnIndex != getColumnByText(dgvComanda, headerCantitate)?.Index)
        {
            return;
        }

        refreshTotaluri();
    }

    private void refreshTotaluri()
    {
        var colPret = getColumnByText(dgvComanda, "pret")!;
        var colKcal = getColumnByText(dgvComanda, "kcal")!;

        int sumKcal = 0;
        int sumPret = 0;
        foreach (DataGridViewRow row in dgvComanda.Rows)
        {
            int.TryParse(row.Cells[headerCantitate].Value?.ToString(), out var cantitate);
            int kcal = (int)row.Cells[colKcal.Index].Value!;
            int pret = (int)row.Cells[colPret.Index].Value!;
            sumKcal += cantitate * kcal;
            sumPret += cantitate * pret;
        }

        textBoxTotalKcal.Text = sumKcal.ToString();
        textBoxPretTotal.Text = sumPret.ToString();
    }

    private void dgvMeniuri_DataError(object sender, DataGridViewDataErrorEventArgs e)
    {
        if (e.ColumnIndex == getColumnByText(dgvComanda, headerCantitate)!.Index)
        {
            MessageBox.Show("Cantitate invalida", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void buttonComanda_Click(object sender, EventArgs e)
    {
        var articole = new List<ArticolComanda>();
        var idToCantitate = new Dictionary<int, int>();

        var colId = getColumnByText(dgvComanda, "Id")!;
        var colCantitate = getColumnByText(dgvComanda, headerCantitate)!;
        foreach (DataGridViewRow row in dgvComanda.Rows)
        {
            int id = (int)row.Cells[colId.Index].Value!;
            int cantitate = (int)row.Cells[colCantitate.Index].Value!;

            idToCantitate[id] = cantitate;
        }

        var meniuri = (List<Produs>)dgvComanda.DataSource!;
        foreach (var meniu in meniuri)
        {
            if (idToCantitate[meniu.Id] == 0)
            {
                continue;
            }

            articole.Add(new ArticolComanda
            {
                MeniuArticol = meniu,
                Cantitate = idToCantitate[meniu.Id]
            });
        }
        UserLogged.Current.ArticoleComandate = articole;
        var formVizualizare = new VizualizareComanda();
        this.Hide();
        formVizualizare.Show();

    }

    private void buttonGenreazaMeniuri_Click(object sender, EventArgs e)
    {
        bool esteBugetValid = int.TryParse(textBoxBuget.Text.ToString(), out var buget);
        if (!esteBugetValid)
        {
            MessageBox.Show("Buget invalid", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }
        var meniuri = GenereazaMeniuri(buget);

        var meniuViews = meniuri.Select(x => new MeniuView(x)).ToList();
        dgvMeniuri.DataSource = meniuViews;

        DataGridViewButtonColumn colAlege = new()
        {
            HeaderText = "Alege",
            Text = "Alege",
            UseColumnTextForButtonValue = true
        };
        dgvMeniuri.Columns.Add(colAlege);
    }

    private List<Meniu> GenereazaMeniuri(int buget)
    {
        var produse = citesteProduseDinDB();
        var listaMeniuri = new List<Meniu>();
        var produseFelul1 = produse.Where(x => x.Felul == 1).ToList();
        var produseFelul2 = produse.Where(x => x.Felul == 2).ToList();
        var produseFelul3 = produse.Where(x => x.Felul == 3).ToList();

        foreach (var produsFel1 in produseFelul1)
        {
            foreach (var produsFel2 in produseFelul2)
            {
                foreach (var produsFel3 in produseFelul3)
                {
                    var meniu = new Meniu
                    {
                        Felul1 = produsFel1,
                        Felul2 = produsFel2,
                        Felul3 = produsFel3
                    };
                    if (meniu.KcalTotal > UserLogged.Current.Kcal)
                    {
                        continue;
                    }
                    if (meniu.PretTotal > buget)
                    {
                        continue;
                    }
                    listaMeniuri.Add(meniu);
                }
            }
        }
        return listaMeniuri;
    }

    private List<Produs> citesteProduseDinDB()
    {
        var listaProduse = new List<Produs>();

        var connStr = Utils.ConnStr;
        var conn = new SqlConnection()
        {
            ConnectionString = connStr
        };
        conn.Open();
        var cmd = new SqlCommand
        {
            CommandText = "SELECT * From Meniu",
            Connection = conn
        };
        var adapter = new SqlDataAdapter
        {
            SelectCommand = cmd
        };
        var dt = new DataTable();
        adapter.Fill(dt);
        foreach (DataRow rand in dt.Rows)
        {
            var produs = new Produs
            {
                Id = int.Parse(rand["id_produs"].ToString()!),
                Descriere = rand["descriere"].ToString()!,
                Denumire = rand["denumire_produs"].ToString()!,
                Kcal = int.Parse(rand["kcal"].ToString()!),
                Pret = int.Parse(rand["pret"].ToString()!),
                Felul = int.Parse(rand["felul"].ToString()!)
            };
            listaProduse.Add(produs);
        }
        return listaProduse;
    }

    private void dgvMeniuri_CellContentClick(object sender, DataGridViewCellEventArgs e)
    {
        DataGridViewColumn? currColumn = null;
        foreach (DataGridViewColumn col in dgvMeniuri.Columns)
        {
            if (col.Index == e.ColumnIndex)
            {
                currColumn = col;
            }
        }
        if (currColumn?.HeaderText != "Alege")
        {
            return;
        }

        dgvMeniuri_CellAlegeClick(e);
    }

    private void dgvMeniuri_CellAlegeClick(DataGridViewCellEventArgs e)
    {
        MessageBox.Show("Comanda trimisa!", "Informatie", MessageBoxButtons.OK, MessageBoxIcon.Information);
        FormStart form = new();
        this.Close();
        form.Show();
    }
}
