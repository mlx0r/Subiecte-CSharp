namespace TurismulDurabil
{
    partial class FormVizualizareExcursie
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
            labelStartExcursie = new Label();
            labelStopExcursie = new Label();
            dateTimePickerDataStart = new DateTimePicker();
            dateTimePickerDataFinal = new DateTimePicker();
            buttonGenExcursie = new Button();
            tabControlExcursie = new TabControl();
            tabPagePlanificari = new TabPage();
            dataGridViewPlanificari = new DataGridView();
            tabPagePerioadeViz = new TabPage();
            dataGridViewPerioadeViz = new DataGridView();
            tabPageVizItinerariu = new TabPage();
            dataGridViewVizItinerariu = new DataGridView();
            tabPageVizImagini = new TabPage();
            buttonVizualizareImagini = new Button();
            progressBarVizImagini = new ProgressBar();
            labelData = new Label();
            labelOras = new Label();
            pictureBoxVizImagini = new PictureBox();
            tabControlExcursie.SuspendLayout();
            tabPagePlanificari.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewPlanificari).BeginInit();
            tabPagePerioadeViz.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewPerioadeViz).BeginInit();
            tabPageVizItinerariu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewVizItinerariu).BeginInit();
            tabPageVizImagini.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxVizImagini).BeginInit();
            SuspendLayout();
            // 
            // labelStartExcursie
            // 
            labelStartExcursie.AutoSize = true;
            labelStartExcursie.Location = new Point(12, 24);
            labelStartExcursie.Name = "labelStartExcursie";
            labelStartExcursie.Size = new Size(92, 15);
            labelStartExcursie.TabIndex = 0;
            labelStartExcursie.Text = "Inceput excursie";
            // 
            // labelStopExcursie
            // 
            labelStopExcursie.AutoSize = true;
            labelStopExcursie.Location = new Point(342, 24);
            labelStopExcursie.Name = "labelStopExcursie";
            labelStopExcursie.Size = new Size(101, 15);
            labelStopExcursie.TabIndex = 1;
            labelStopExcursie.Text = "Finalizare excursie";
            // 
            // dateTimePickerDataStart
            // 
            dateTimePickerDataStart.Location = new Point(12, 52);
            dateTimePickerDataStart.Name = "dateTimePickerDataStart";
            dateTimePickerDataStart.Size = new Size(200, 23);
            dateTimePickerDataStart.TabIndex = 2;
            // 
            // dateTimePickerDataFinal
            // 
            dateTimePickerDataFinal.Location = new Point(342, 52);
            dateTimePickerDataFinal.Name = "dateTimePickerDataFinal";
            dateTimePickerDataFinal.Size = new Size(192, 23);
            dateTimePickerDataFinal.TabIndex = 3;
            // 
            // buttonGenExcursie
            // 
            buttonGenExcursie.Location = new Point(629, 15);
            buttonGenExcursie.Name = "buttonGenExcursie";
            buttonGenExcursie.Size = new Size(143, 32);
            buttonGenExcursie.TabIndex = 4;
            buttonGenExcursie.Text = "Genereaza excursie";
            buttonGenExcursie.UseVisualStyleBackColor = true;
            buttonGenExcursie.Click += buttonGenExcursie_Click;
            // 
            // tabControlExcursie
            // 
            tabControlExcursie.Controls.Add(tabPagePlanificari);
            tabControlExcursie.Controls.Add(tabPagePerioadeViz);
            tabControlExcursie.Controls.Add(tabPageVizItinerariu);
            tabControlExcursie.Controls.Add(tabPageVizImagini);
            tabControlExcursie.Location = new Point(12, 96);
            tabControlExcursie.Name = "tabControlExcursie";
            tabControlExcursie.SelectedIndex = 0;
            tabControlExcursie.Size = new Size(556, 342);
            tabControlExcursie.TabIndex = 5;
            tabControlExcursie.SelectedIndexChanged += tabControlExcursie_SelectedIndexChanged;
            // 
            // tabPagePlanificari
            // 
            tabPagePlanificari.Controls.Add(dataGridViewPlanificari);
            tabPagePlanificari.Location = new Point(4, 24);
            tabPagePlanificari.Name = "tabPagePlanificari";
            tabPagePlanificari.Padding = new Padding(3);
            tabPagePlanificari.Size = new Size(548, 314);
            tabPagePlanificari.TabIndex = 0;
            tabPagePlanificari.Text = "Planificari";
            tabPagePlanificari.UseVisualStyleBackColor = true;
            // 
            // dataGridViewPlanificari
            // 
            dataGridViewPlanificari.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewPlanificari.Location = new Point(6, 6);
            dataGridViewPlanificari.Name = "dataGridViewPlanificari";
            dataGridViewPlanificari.Size = new Size(536, 305);
            dataGridViewPlanificari.TabIndex = 0;
            // 
            // tabPagePerioadeViz
            // 
            tabPagePerioadeViz.Controls.Add(dataGridViewPerioadeViz);
            tabPagePerioadeViz.Location = new Point(4, 24);
            tabPagePerioadeViz.Name = "tabPagePerioadeViz";
            tabPagePerioadeViz.Padding = new Padding(3);
            tabPagePerioadeViz.Size = new Size(548, 314);
            tabPagePerioadeViz.TabIndex = 1;
            tabPagePerioadeViz.Text = "Perioade de vizitare";
            tabPagePerioadeViz.UseVisualStyleBackColor = true;
            // 
            // dataGridViewPerioadeViz
            // 
            dataGridViewPerioadeViz.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewPerioadeViz.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewPerioadeViz.Location = new Point(5, 5);
            dataGridViewPerioadeViz.Name = "dataGridViewPerioadeViz";
            dataGridViewPerioadeViz.Size = new Size(537, 305);
            dataGridViewPerioadeViz.TabIndex = 1;
            // 
            // tabPageVizItinerariu
            // 
            tabPageVizItinerariu.Controls.Add(dataGridViewVizItinerariu);
            tabPageVizItinerariu.Location = new Point(4, 24);
            tabPageVizItinerariu.Name = "tabPageVizItinerariu";
            tabPageVizItinerariu.Size = new Size(548, 314);
            tabPageVizItinerariu.TabIndex = 2;
            tabPageVizItinerariu.Text = "Vizualizare itinerariu";
            tabPageVizItinerariu.UseVisualStyleBackColor = true;
            // 
            // dataGridViewVizItinerariu
            // 
            dataGridViewVizItinerariu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewVizItinerariu.Location = new Point(5, 5);
            dataGridViewVizItinerariu.Name = "dataGridViewVizItinerariu";
            dataGridViewVizItinerariu.Size = new Size(540, 305);
            dataGridViewVizItinerariu.TabIndex = 1;
            // 
            // tabPageVizImagini
            // 
            tabPageVizImagini.Controls.Add(buttonVizualizareImagini);
            tabPageVizImagini.Controls.Add(progressBarVizImagini);
            tabPageVizImagini.Controls.Add(labelData);
            tabPageVizImagini.Controls.Add(labelOras);
            tabPageVizImagini.Controls.Add(pictureBoxVizImagini);
            tabPageVizImagini.Location = new Point(4, 24);
            tabPageVizImagini.Name = "tabPageVizImagini";
            tabPageVizImagini.Size = new Size(548, 314);
            tabPageVizImagini.TabIndex = 3;
            tabPageVizImagini.Text = "Vizualizare imagini";
            tabPageVizImagini.UseVisualStyleBackColor = true;
            // 
            // buttonVizualizareImagini
            // 
            buttonVizualizareImagini.Location = new Point(391, 120);
            buttonVizualizareImagini.Name = "buttonVizualizareImagini";
            buttonVizualizareImagini.Size = new Size(127, 54);
            buttonVizualizareImagini.TabIndex = 4;
            buttonVizualizareImagini.Text = "Start";
            buttonVizualizareImagini.UseVisualStyleBackColor = true;
            // 
            // progressBarVizImagini
            // 
            progressBarVizImagini.Location = new Point(374, 40);
            progressBarVizImagini.Name = "progressBarVizImagini";
            progressBarVizImagini.Size = new Size(162, 37);
            progressBarVizImagini.TabIndex = 3;
            // 
            // labelData
            // 
            labelData.AutoSize = true;
            labelData.Location = new Point(294, 12);
            labelData.Name = "labelData";
            labelData.Size = new Size(53, 15);
            labelData.TabIndex = 2;
            labelData.Text = "xx.xx.xxxx";
            // 
            // labelOras
            // 
            labelOras.AutoSize = true;
            labelOras.Location = new Point(3, 12);
            labelOras.Name = "labelOras";
            labelOras.Size = new Size(22, 15);
            labelOras.TabIndex = 1;
            labelOras.Text = "???";
            // 
            // pictureBoxVizImagini
            // 
            pictureBoxVizImagini.Location = new Point(3, 40);
            pictureBoxVizImagini.Name = "pictureBoxVizImagini";
            pictureBoxVizImagini.Size = new Size(344, 271);
            pictureBoxVizImagini.TabIndex = 0;
            pictureBoxVizImagini.TabStop = false;
            // 
            // FormVizualizareExcursie
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(tabControlExcursie);
            Controls.Add(buttonGenExcursie);
            Controls.Add(dateTimePickerDataFinal);
            Controls.Add(dateTimePickerDataStart);
            Controls.Add(labelStopExcursie);
            Controls.Add(labelStartExcursie);
            Name = "FormVizualizareExcursie";
            Text = "VizualizareExcursie";
            tabControlExcursie.ResumeLayout(false);
            tabPagePlanificari.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewPlanificari).EndInit();
            tabPagePerioadeViz.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewPerioadeViz).EndInit();
            tabPageVizItinerariu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewVizItinerariu).EndInit();
            tabPageVizImagini.ResumeLayout(false);
            tabPageVizImagini.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxVizImagini).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelStartExcursie;
        private Label labelStopExcursie;
        private DateTimePicker dateTimePickerDataStart;
        private DateTimePicker dateTimePickerDataFinal;
        private Button buttonGenExcursie;
        private TabControl tabControlExcursie;
        private TabPage tabPagePlanificari;
        private DataGridView dataGridViewPlanificari;
        private TabPage tabPagePerioadeViz;
        private TabPage tabPageVizItinerariu;
        private TabPage tabPageVizImagini;
        private DataGridView dataGridViewPerioadeViz;
        private DataGridView dataGridViewVizItinerariu;
        private Label labelData;
        private Label labelOras;
        private PictureBox pictureBoxVizImagini;
        private Button buttonVizualizareImagini;
        private ProgressBar progressBarVizImagini;
    }
}