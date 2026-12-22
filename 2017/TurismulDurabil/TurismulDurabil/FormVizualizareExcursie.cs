using Microsoft.Data.SqlClient;
using System.Data;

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
        dataGridViewVizItinerariu.DataSource = genereazaItinerarii();
        dataGridViewVizItinerariu.Columns["Zi"].Visible = false;
        dataGridViewVizItinerariu.Columns["DataStop"].Visible = false;
        dataGridViewVizItinerariu.Columns["DataStart"].HeaderText = "Data";
    }

    private void inserarePerioadeDeVizitareInDGV()
    {

        var listaExcursiiView = ExcursiiRepository.obtineExcursii();

        dataGridViewPerioadeViz.DataSource = listaExcursiiView;
        dataGridViewPerioadeViz.Columns["Zi"].Visible = false;
    }

    private void inserareExcursiiInDGV()
    {
        var listaExcursii = ExcursiiRepository.obtineExcursii();
        dataGridViewPlanificari.DataSource = listaExcursii;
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

    private void buttonGenExcursie_Click(object sender, EventArgs e)
    {
        //genereazaItinerarii();
    }

    private List<Excursie> genereazaItinerarii()
    {
        var listaExcursiiItinerarii = ExcursiiRepository.obtineExcursii();
        return listaExcursiiItinerarii;
    }
}
