namespace TurismulDurabil
{
    partial class FormGenereazaPoster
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
            comboBoxLocalitate = new ComboBox();
            comboBoxFisierImagine = new ComboBox();
            labelLocalitate = new Label();
            labelFisierImagine = new Label();
            buttonGenereazaPoster = new Button();
            pictureBoxLocalitate = new PictureBox();
            listBoxFisiereImagini = new ListBox();
            buttonAdauga = new Button();
            labelTitlu = new Label();
            textBoxNumeFisier = new TextBox();
            labelListaImagini = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBoxLocalitate).BeginInit();
            SuspendLayout();
            // 
            // comboBoxLocalitate
            // 
            comboBoxLocalitate.FormattingEnabled = true;
            comboBoxLocalitate.Location = new Point(41, 99);
            comboBoxLocalitate.Name = "comboBoxLocalitate";
            comboBoxLocalitate.Size = new Size(250, 23);
            comboBoxLocalitate.TabIndex = 0;
            // 
            // comboBoxFisierImagine
            // 
            comboBoxFisierImagine.FormattingEnabled = true;
            comboBoxFisierImagine.Location = new Point(41, 244);
            comboBoxFisierImagine.Name = "comboBoxFisierImagine";
            comboBoxFisierImagine.Size = new Size(250, 23);
            comboBoxFisierImagine.TabIndex = 1;
            // 
            // labelLocalitate
            // 
            labelLocalitate.AutoSize = true;
            labelLocalitate.Location = new Point(41, 70);
            labelLocalitate.Name = "labelLocalitate";
            labelLocalitate.Size = new Size(58, 15);
            labelLocalitate.TabIndex = 2;
            labelLocalitate.Text = "Localitate";
            // 
            // labelFisierImagine
            // 
            labelFisierImagine.AutoSize = true;
            labelFisierImagine.Location = new Point(41, 212);
            labelFisierImagine.Name = "labelFisierImagine";
            labelFisierImagine.Size = new Size(50, 15);
            labelFisierImagine.TabIndex = 3;
            labelFisierImagine.Text = "Imagine";
            // 
            // buttonGenereazaPoster
            // 
            buttonGenereazaPoster.Location = new Point(651, 435);
            buttonGenereazaPoster.Name = "buttonGenereazaPoster";
            buttonGenereazaPoster.Size = new Size(202, 34);
            buttonGenereazaPoster.TabIndex = 4;
            buttonGenereazaPoster.Text = "Genereaza Poster";
            buttonGenereazaPoster.UseVisualStyleBackColor = true;
            buttonGenereazaPoster.Click += buttonGenereazaPoster_Click;
            // 
            // pictureBoxLocalitate
            // 
            pictureBoxLocalitate.Location = new Point(466, 70);
            pictureBoxLocalitate.Name = "pictureBoxLocalitate";
            pictureBoxLocalitate.Size = new Size(610, 342);
            pictureBoxLocalitate.TabIndex = 5;
            pictureBoxLocalitate.TabStop = false;
            // 
            // listBoxFisiereImagini
            // 
            listBoxFisiereImagini.FormattingEnabled = true;
            listBoxFisiereImagini.Location = new Point(41, 318);
            listBoxFisiereImagini.Name = "listBoxFisiereImagini";
            listBoxFisiereImagini.Size = new Size(250, 139);
            listBoxFisiereImagini.TabIndex = 6;
            // 
            // buttonAdauga
            // 
            buttonAdauga.Location = new Point(165, 178);
            buttonAdauga.Name = "buttonAdauga";
            buttonAdauga.Size = new Size(126, 49);
            buttonAdauga.TabIndex = 7;
            buttonAdauga.Text = "Adauga";
            buttonAdauga.UseVisualStyleBackColor = true;
            buttonAdauga.Click += buttonAdauga_Click;
            // 
            // labelTitlu
            // 
            labelTitlu.AutoSize = true;
            labelTitlu.Location = new Point(41, 508);
            labelTitlu.Name = "labelTitlu";
            labelTitlu.Size = new Size(31, 15);
            labelTitlu.TabIndex = 8;
            labelTitlu.Text = "Titlu";
            // 
            // textBoxNumeFisier
            // 
            textBoxNumeFisier.Location = new Point(78, 505);
            textBoxNumeFisier.Name = "textBoxNumeFisier";
            textBoxNumeFisier.Size = new Size(440, 23);
            textBoxNumeFisier.TabIndex = 9;
            // 
            // labelListaImagini
            // 
            labelListaImagini.AutoSize = true;
            labelListaImagini.Location = new Point(41, 291);
            labelListaImagini.Name = "labelListaImagini";
            labelListaImagini.Size = new Size(74, 15);
            labelListaImagini.TabIndex = 10;
            labelListaImagini.Text = "Lista imagini";
            // 
            // FormGenereazaPoster
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1129, 557);
            Controls.Add(labelListaImagini);
            Controls.Add(textBoxNumeFisier);
            Controls.Add(labelTitlu);
            Controls.Add(buttonAdauga);
            Controls.Add(listBoxFisiereImagini);
            Controls.Add(pictureBoxLocalitate);
            Controls.Add(buttonGenereazaPoster);
            Controls.Add(labelFisierImagine);
            Controls.Add(labelLocalitate);
            Controls.Add(comboBoxFisierImagine);
            Controls.Add(comboBoxLocalitate);
            Name = "FormGenereazaPoster";
            Text = "GenereazaPoster";
            ((System.ComponentModel.ISupportInitialize)pictureBoxLocalitate).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox comboBoxLocalitate;
        private ComboBox comboBoxFisierImagine;
        private Label labelLocalitate;
        private Label labelFisierImagine;
        private Button buttonGenereazaPoster;
        private PictureBox pictureBoxLocalitate;
        private ListBox listBoxFisiereImagini;
        private Button buttonAdauga;
        private Label labelTitlu;
        private TextBox textBoxNumeFisier;
        private Label labelListaImagini;
    }
}