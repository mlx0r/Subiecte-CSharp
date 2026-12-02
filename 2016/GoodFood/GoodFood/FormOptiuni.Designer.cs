namespace GoodFood;

partial class FormOptiuni
{
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    /// Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        tabControlOptiuni = new TabControl();
        tabPageCalcKcal = new TabPage();
        buttonCalcKcal = new Button();
        textBoxInaltime = new TextBox();
        textBoxGreutate = new TextBox();
        textBoxNecesarKcal = new TextBox();
        textBoxAni = new TextBox();
        labelKcalNecesari = new Label();
        labelGreutate = new Label();
        labelInaltime = new Label();
        labelVarsta = new Label();
        tabPageComanda = new TabPage();
        labelNecesarKcal = new Label();
        labelTotalKcal = new Label();
        buttonComanda = new Button();
        textBoxKcal = new TextBox();
        textBoxTotalKcal = new TextBox();
        textBoxPretTotal = new TextBox();
        labelPretTotal = new Label();
        dgvComanda = new DataGridView();
        tabPageGenMeniu = new TabPage();
        buttonGenreazaMeniuri = new Button();
        textBoxBuget = new TextBox();
        textBoxNecesarZilnicKcal = new TextBox();
        labelBuget = new Label();
        labelNecesarZilnicKcal = new Label();
        labelMeniuri = new Label();
        dgvMeniuri = new DataGridView();
        tabPageGraficKcal = new TabPage();
        tabControlOptiuni.SuspendLayout();
        tabPageCalcKcal.SuspendLayout();
        tabPageComanda.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvComanda).BeginInit();
        tabPageGenMeniu.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvMeniuri).BeginInit();
        SuspendLayout();
        // 
        // tabControlOptiuni
        // 
        tabControlOptiuni.Controls.Add(tabPageCalcKcal);
        tabControlOptiuni.Controls.Add(tabPageComanda);
        tabControlOptiuni.Controls.Add(tabPageGenMeniu);
        tabControlOptiuni.Controls.Add(tabPageGraficKcal);
        tabControlOptiuni.Location = new Point(8, 35);
        tabControlOptiuni.Margin = new Padding(2);
        tabControlOptiuni.Name = "tabControlOptiuni";
        tabControlOptiuni.SelectedIndex = 0;
        tabControlOptiuni.Size = new Size(869, 639);
        tabControlOptiuni.TabIndex = 0;
        tabControlOptiuni.SelectedIndexChanged += tabControlOptiuni_SelectedIndexChanged;
        // 
        // tabPageCalcKcal
        // 
        tabPageCalcKcal.Controls.Add(buttonCalcKcal);
        tabPageCalcKcal.Controls.Add(textBoxInaltime);
        tabPageCalcKcal.Controls.Add(textBoxGreutate);
        tabPageCalcKcal.Controls.Add(textBoxNecesarKcal);
        tabPageCalcKcal.Controls.Add(textBoxAni);
        tabPageCalcKcal.Controls.Add(labelKcalNecesari);
        tabPageCalcKcal.Controls.Add(labelGreutate);
        tabPageCalcKcal.Controls.Add(labelInaltime);
        tabPageCalcKcal.Controls.Add(labelVarsta);
        tabPageCalcKcal.Location = new Point(4, 24);
        tabPageCalcKcal.Margin = new Padding(2);
        tabPageCalcKcal.Name = "tabPageCalcKcal";
        tabPageCalcKcal.Padding = new Padding(2);
        tabPageCalcKcal.Size = new Size(861, 611);
        tabPageCalcKcal.TabIndex = 0;
        tabPageCalcKcal.Text = "CalculatorKcal";
        tabPageCalcKcal.UseVisualStyleBackColor = true;
        // 
        // buttonCalcKcal
        // 
        buttonCalcKcal.Location = new Point(74, 121);
        buttonCalcKcal.Margin = new Padding(2);
        buttonCalcKcal.Name = "buttonCalcKcal";
        buttonCalcKcal.Size = new Size(78, 20);
        buttonCalcKcal.TabIndex = 8;
        buttonCalcKcal.Text = "Calculeaza";
        buttonCalcKcal.UseVisualStyleBackColor = true;
        buttonCalcKcal.Click += buttonCalcKcal_Click;
        // 
        // textBoxInaltime
        // 
        textBoxInaltime.Location = new Point(120, 44);
        textBoxInaltime.Margin = new Padding(2);
        textBoxInaltime.Name = "textBoxInaltime";
        textBoxInaltime.Size = new Size(106, 23);
        textBoxInaltime.TabIndex = 7;
        // 
        // textBoxGreutate
        // 
        textBoxGreutate.Location = new Point(120, 73);
        textBoxGreutate.Margin = new Padding(2);
        textBoxGreutate.Name = "textBoxGreutate";
        textBoxGreutate.Size = new Size(106, 23);
        textBoxGreutate.TabIndex = 6;
        // 
        // textBoxNecesarKcal
        // 
        textBoxNecesarKcal.Location = new Point(402, 71);
        textBoxNecesarKcal.Margin = new Padding(2);
        textBoxNecesarKcal.Name = "textBoxNecesarKcal";
        textBoxNecesarKcal.Size = new Size(106, 23);
        textBoxNecesarKcal.TabIndex = 5;
        // 
        // textBoxAni
        // 
        textBoxAni.Location = new Point(120, 16);
        textBoxAni.Margin = new Padding(2);
        textBoxAni.Name = "textBoxAni";
        textBoxAni.Size = new Size(106, 23);
        textBoxAni.TabIndex = 4;
        // 
        // labelKcalNecesari
        // 
        labelKcalNecesari.AutoSize = true;
        labelKcalNecesari.Location = new Point(309, 75);
        labelKcalNecesari.Margin = new Padding(2, 0, 2, 0);
        labelKcalNecesari.Name = "labelKcalNecesari";
        labelKcalNecesari.Size = new Size(79, 15);
        labelKcalNecesari.TabIndex = 3;
        labelKcalNecesari.Text = "Necesar zilnic";
        // 
        // labelGreutate
        // 
        labelGreutate.AutoSize = true;
        labelGreutate.Location = new Point(20, 75);
        labelGreutate.Margin = new Padding(2, 0, 2, 0);
        labelGreutate.Name = "labelGreutate";
        labelGreutate.Size = new Size(76, 15);
        labelGreutate.TabIndex = 2;
        labelGreutate.Text = "Greutate (kg)";
        // 
        // labelInaltime
        // 
        labelInaltime.AutoSize = true;
        labelInaltime.Location = new Point(20, 46);
        labelInaltime.Margin = new Padding(2, 0, 2, 0);
        labelInaltime.Name = "labelInaltime";
        labelInaltime.Size = new Size(78, 15);
        labelInaltime.TabIndex = 1;
        labelInaltime.Text = "Inaltime (cm)";
        // 
        // labelVarsta
        // 
        labelVarsta.AutoSize = true;
        labelVarsta.Location = new Point(20, 17);
        labelVarsta.Margin = new Padding(2, 0, 2, 0);
        labelVarsta.Name = "labelVarsta";
        labelVarsta.Size = new Size(65, 15);
        labelVarsta.TabIndex = 0;
        labelVarsta.Text = "Varsta (ani)";
        // 
        // tabPageComanda
        // 
        tabPageComanda.Controls.Add(labelNecesarKcal);
        tabPageComanda.Controls.Add(labelTotalKcal);
        tabPageComanda.Controls.Add(buttonComanda);
        tabPageComanda.Controls.Add(textBoxKcal);
        tabPageComanda.Controls.Add(textBoxTotalKcal);
        tabPageComanda.Controls.Add(textBoxPretTotal);
        tabPageComanda.Controls.Add(labelPretTotal);
        tabPageComanda.Controls.Add(dgvComanda);
        tabPageComanda.Location = new Point(4, 24);
        tabPageComanda.Margin = new Padding(2);
        tabPageComanda.Name = "tabPageComanda";
        tabPageComanda.Padding = new Padding(2);
        tabPageComanda.Size = new Size(861, 611);
        tabPageComanda.TabIndex = 1;
        tabPageComanda.Text = "Comanda";
        tabPageComanda.UseVisualStyleBackColor = true;
        tabPageComanda.Click += tabPageComanda_Click;
        // 
        // labelNecesarKcal
        // 
        labelNecesarKcal.AutoSize = true;
        labelNecesarKcal.Location = new Point(8, 504);
        labelNecesarKcal.Name = "labelNecesarKcal";
        labelNecesarKcal.Size = new Size(74, 15);
        labelNecesarKcal.TabIndex = 8;
        labelNecesarKcal.Text = "Necesar Kcal";
        // 
        // labelTotalKcal
        // 
        labelTotalKcal.AutoSize = true;
        labelTotalKcal.Location = new Point(5, 549);
        labelTotalKcal.Name = "labelTotalKcal";
        labelTotalKcal.Size = new Size(58, 15);
        labelTotalKcal.TabIndex = 2;
        labelTotalKcal.Text = "Total Kcal";
        // 
        // buttonComanda
        // 
        buttonComanda.Location = new Point(246, 542);
        buttonComanda.Name = "buttonComanda";
        buttonComanda.Size = new Size(102, 29);
        buttonComanda.TabIndex = 7;
        buttonComanda.Text = "Comanda";
        buttonComanda.UseVisualStyleBackColor = true;
        buttonComanda.Click += buttonComanda_Click;
        // 
        // textBoxKcal
        // 
        textBoxKcal.Location = new Point(99, 496);
        textBoxKcal.Name = "textBoxKcal";
        textBoxKcal.Size = new Size(100, 23);
        textBoxKcal.TabIndex = 4;
        // 
        // textBoxTotalKcal
        // 
        textBoxTotalKcal.Location = new Point(99, 541);
        textBoxTotalKcal.Name = "textBoxTotalKcal";
        textBoxTotalKcal.Size = new Size(100, 23);
        textBoxTotalKcal.TabIndex = 5;
        // 
        // textBoxPretTotal
        // 
        textBoxPretTotal.Location = new Point(99, 579);
        textBoxPretTotal.Name = "textBoxPretTotal";
        textBoxPretTotal.Size = new Size(100, 23);
        textBoxPretTotal.TabIndex = 6;
        // 
        // labelPretTotal
        // 
        labelPretTotal.AutoSize = true;
        labelPretTotal.Location = new Point(8, 582);
        labelPretTotal.Name = "labelPretTotal";
        labelPretTotal.Size = new Size(55, 15);
        labelPretTotal.TabIndex = 3;
        labelPretTotal.Text = "Pret total";
        // 
        // dgvComanda
        // 
        dgvComanda.AllowUserToAddRows = false;
        dgvComanda.AllowUserToDeleteRows = false;
        dgvComanda.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvComanda.Location = new Point(5, 3);
        dgvComanda.Name = "dgvComanda";
        dgvComanda.ReadOnly = true;
        dgvComanda.Size = new Size(849, 458);
        dgvComanda.TabIndex = 0;
        dgvComanda.CellContentClick += dgvComanda_CellContentClick;
        dgvComanda.CellValueChanged += dgvMeniuri_CellValueChanged;
        dgvComanda.DataError += dgvMeniuri_DataError;
        // 
        // tabPageGenMeniu
        // 
        tabPageGenMeniu.Controls.Add(buttonGenreazaMeniuri);
        tabPageGenMeniu.Controls.Add(textBoxBuget);
        tabPageGenMeniu.Controls.Add(textBoxNecesarZilnicKcal);
        tabPageGenMeniu.Controls.Add(labelBuget);
        tabPageGenMeniu.Controls.Add(labelNecesarZilnicKcal);
        tabPageGenMeniu.Controls.Add(labelMeniuri);
        tabPageGenMeniu.Controls.Add(dgvMeniuri);
        tabPageGenMeniu.Location = new Point(4, 24);
        tabPageGenMeniu.Margin = new Padding(2);
        tabPageGenMeniu.Name = "tabPageGenMeniu";
        tabPageGenMeniu.Size = new Size(861, 611);
        tabPageGenMeniu.TabIndex = 2;
        tabPageGenMeniu.Text = "Generare Meniu";
        tabPageGenMeniu.UseVisualStyleBackColor = true;
        // 
        // buttonGenreazaMeniuri
        // 
        buttonGenreazaMeniuri.Location = new Point(244, 120);
        buttonGenreazaMeniuri.Name = "buttonGenreazaMeniuri";
        buttonGenreazaMeniuri.Size = new Size(75, 23);
        buttonGenreazaMeniuri.TabIndex = 6;
        buttonGenreazaMeniuri.Text = "Genereaza";
        buttonGenreazaMeniuri.UseVisualStyleBackColor = true;
        buttonGenreazaMeniuri.Click += buttonGenreazaMeniuri_Click;
        // 
        // textBoxBuget
        // 
        textBoxBuget.Location = new Point(142, 75);
        textBoxBuget.Name = "textBoxBuget";
        textBoxBuget.Size = new Size(100, 23);
        textBoxBuget.TabIndex = 5;
        // 
        // textBoxNecesarZilnicKcal
        // 
        textBoxNecesarZilnicKcal.Location = new Point(142, 22);
        textBoxNecesarZilnicKcal.Name = "textBoxNecesarZilnicKcal";
        textBoxNecesarZilnicKcal.ReadOnly = true;
        textBoxNecesarZilnicKcal.Size = new Size(100, 23);
        textBoxNecesarZilnicKcal.TabIndex = 4;
        // 
        // labelBuget
        // 
        labelBuget.AutoSize = true;
        labelBuget.Location = new Point(20, 78);
        labelBuget.Name = "labelBuget";
        labelBuget.Size = new Size(41, 15);
        labelBuget.TabIndex = 3;
        labelBuget.Text = "Buget:";
        // 
        // labelNecesarZilnicKcal
        // 
        labelNecesarZilnicKcal.AutoSize = true;
        labelNecesarZilnicKcal.Location = new Point(20, 30);
        labelNecesarZilnicKcal.Name = "labelNecesarZilnicKcal";
        labelNecesarZilnicKcal.Size = new Size(106, 15);
        labelNecesarZilnicKcal.TabIndex = 2;
        labelNecesarZilnicKcal.Text = "Necesar zilnic kcal:";
        // 
        // labelMeniuri
        // 
        labelMeniuri.AutoSize = true;
        labelMeniuri.Font = new Font("Segoe UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
        labelMeniuri.Location = new Point(3, 162);
        labelMeniuri.Name = "labelMeniuri";
        labelMeniuri.Size = new Size(359, 37);
        labelMeniuri.TabIndex = 1;
        labelMeniuri.Text = "Meniurile optime pentru dvs:";
        // 
        // dgvMeniuri
        // 
        dgvMeniuri.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvMeniuri.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvMeniuri.Location = new Point(3, 202);
        dgvMeniuri.Name = "dgvMeniuri";
        dgvMeniuri.Size = new Size(855, 406);
        dgvMeniuri.TabIndex = 0;
        dgvMeniuri.CellContentClick += dgvMeniuri_CellContentClick;
        // 
        // tabPageGraficKcal
        // 
        tabPageGraficKcal.Location = new Point(4, 24);
        tabPageGraficKcal.Margin = new Padding(2);
        tabPageGraficKcal.Name = "tabPageGraficKcal";
        tabPageGraficKcal.Size = new Size(861, 611);
        tabPageGraficKcal.TabIndex = 3;
        tabPageGraficKcal.Text = "Grafic Kcal";
        tabPageGraficKcal.UseVisualStyleBackColor = true;
        // 
        // FormOptiuni
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(882, 670);
        Controls.Add(tabControlOptiuni);
        Margin = new Padding(2);
        Name = "FormOptiuni";
        Text = "Optiuni";
        tabControlOptiuni.ResumeLayout(false);
        tabPageCalcKcal.ResumeLayout(false);
        tabPageCalcKcal.PerformLayout();
        tabPageComanda.ResumeLayout(false);
        tabPageComanda.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvComanda).EndInit();
        tabPageGenMeniu.ResumeLayout(false);
        tabPageGenMeniu.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvMeniuri).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private TabControl tabControlOptiuni;
    private TabPage tabPageCalcKcal;
    private TabPage tabPageComanda;
    private TabPage tabPageGenMeniu;
    private TabPage tabPageGraficKcal;
    private Button buttonCalcKcal;
    private TextBox textBoxInaltime;
    private TextBox textBoxGreutate;
    private TextBox textBoxNecesarKcal;
    private TextBox textBoxAni;
    private Label labelKcalNecesari;
    private Label labelGreutate;
    private Label labelInaltime;
    private Label labelVarsta;
    private DataGridView dgvComanda;
    private Label labelTotalKcal;
    private Label labelPretTotal;
    private TextBox textBoxKcal;
    private TextBox textBoxTotalKcal;
    private TextBox textBoxPretTotal;
    private Button buttonComanda;
    private Label labelNecesarKcal;
    private DataGridView dgvMeniuri;
    private Button buttonGenreazaMeniuri;
    private TextBox textBoxBuget;
    private TextBox textBoxNecesarZilnicKcal;
    private Label labelBuget;
    private Label labelNecesarZilnicKcal;
    private Label labelMeniuri;
}