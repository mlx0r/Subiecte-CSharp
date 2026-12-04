using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace TurismulDurabil;

public partial class FormVizualizareExcursie : Form
{
    public FormVizualizareExcursie()
    {
        InitializeComponent();
        inserareExcursiiInDGV();
    }

    private void tabControlExcursie_TabIndexChanged(object sender, EventArgs e)
    {

    }
    //TODO: rezolvarea celor 4 functii + functiile de generare excursii si derulare de imagini
    private void afisareImaginiExcursie()
    {
        //derulare imagini + modificare label-uri in functie de imaginea afisata
    }

    private void afisareItinerarii()
    {
        //afisarea rezultatului generarii excursiilor
    }

    private void inserarePerioadeDeVizitareInDGV()
    {
        //afisare doar localitate + datastart + datastop + tipul excursiei(frecventa)
        //derivarea datei calendaristice din numarul zilei anuale

        var listaExcursiiView = ExcursiiInPerioadeDeVizitare();
        dataGridViewPerioadeViz.DataSource = listaExcursiiView;
        dataGridViewPerioadeViz.Columns["Zi"].Visible = false;
    }

    private List<Excursie> ExcursiiInPerioadeDeVizitare()
    {
        var listaExcursii = obtineExcursiiDinDB();
        var an = dateTimePickerDataStart.Value.Year;
        var luna = dateTimePickerDataStart.Value.Month;
        for(int i = 0; i < listaExcursii.Count; i++)
        {
            if (listaExcursii[i].Tip == "lunar")
            {
                listaExcursii[i].DataStart = ($"{listaExcursii[i].Zi} {luna} {an}");
                listaExcursii[i].DataFinal = listaExcursii[i].DataStart;
                continue;
            }
            if (listaExcursii[i].Tip == "anual")
            {
                var zi = listaExcursii[i].Zi;
                var dataAnuala = new DateOnly(an, 1, 1).AddDays((int) zi - 1);
                var result = dataAnuala.ToString("dd.MM.yyyy");
                listaExcursii[i].DataStart = $"{result}";
                listaExcursii[i].DataFinal = listaExcursii[i].DataStart;
            }
        }
        return listaExcursii;
    }

    private void inserareExcursiiInDGV()
    {
        var listaExcursii = obtineExcursiiDinDB();
        dataGridViewPlanificari.DataSource = listaExcursii;
    }

    private List<Excursie> obtineExcursiiDinDB()
    {
        List<Excursie> listaExcursii = new();
        DataTable dtPlanificari = new();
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
        adapter.Fill(dtPlanificari);
        foreach (DataRow rand in dtPlanificari.Rows)
        {
            var loc = new Excursie()
            {
                DataStart = rand["DataStart"] == DBNull.Value ? "" : Convert.ToDateTime(rand["DataStart"]).ToString("dd.MM.yyyy"),
                DataFinal = rand["DataSTop"] == DBNull.Value ? "" : Convert.ToDateTime(rand["DataStop"]).ToString("dd.MM.yyyy"),
                Tip = rand["Frecventa"].ToString(),
                Zi = rand["Ziua"] == DBNull.Value ? null : (int)rand["Ziua"]
            };
            loc.Denumire = loc.obtineNumeDinDB((int)rand["IDLocalitate"]);
            listaExcursii.Add(loc);
        }
        return listaExcursii;
    }

    private void tabControlExcursie_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (tabControlExcursie.SelectedTab == tabPagePerioadeViz)
        {
            inserarePerioadeDeVizitareInDGV();
            return;
        }
        if (tabControlExcursie.SelectedTab == tabPageVizItinerariu)
        {
            afisareItinerarii();
            return;
        }
        if (tabControlExcursie.SelectedTab == tabPageVizImagini)
        {
            afisareImaginiExcursie();
        }
    }
}
