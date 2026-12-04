namespace TurismulDurabil
{
    partial class FormTurism
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            buttonInitializare = new Button();
            buttonFormGenPoster = new Button();
            buttonFormVizExcursie = new Button();
            SuspendLayout();
            // 
            // buttonInitializare
            // 
            buttonInitializare.Location = new Point(125, 212);
            buttonInitializare.Name = "buttonInitializare";
            buttonInitializare.Size = new Size(75, 23);
            buttonInitializare.TabIndex = 0;
            buttonInitializare.Text = "Initializare";
            buttonInitializare.UseVisualStyleBackColor = true;
            buttonInitializare.Click += buttonInitializare_Click;
            // 
            // buttonFormGenPoster
            // 
            buttonFormGenPoster.Location = new Point(337, 212);
            buttonFormGenPoster.Name = "buttonFormGenPoster";
            buttonFormGenPoster.Size = new Size(122, 23);
            buttonFormGenPoster.TabIndex = 1;
            buttonFormGenPoster.Text = "Genereaza Poster";
            buttonFormGenPoster.UseVisualStyleBackColor = true;
            buttonFormGenPoster.Click += buttonGenPoster_Click;
            // 
            // buttonFormVizExcursie
            // 
            buttonFormVizExcursie.Location = new Point(560, 212);
            buttonFormVizExcursie.Name = "buttonFormVizExcursie";
            buttonFormVizExcursie.Size = new Size(116, 23);
            buttonFormVizExcursie.TabIndex = 2;
            buttonFormVizExcursie.Text = "Vizualizare excursie";
            buttonFormVizExcursie.UseVisualStyleBackColor = true;
            buttonFormVizExcursie.Click += buttonVizExcursie_Click;
            // 
            // FormTurism
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonFormVizExcursie);
            Controls.Add(buttonFormGenPoster);
            Controls.Add(buttonInitializare);
            Name = "FormTurism";
            Text = "Turism";
            ResumeLayout(false);
        }

        #endregion

        private Button buttonInitializare;
        private Button buttonFormGenPoster;
        private Button buttonFormVizExcursie;
    }
}
