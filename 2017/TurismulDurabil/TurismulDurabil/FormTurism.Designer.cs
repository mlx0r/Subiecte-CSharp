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
            button2 = new Button();
            button3 = new Button();
            SuspendLayout();
            // 
            // buttonInitializare
            // 
            buttonInitializare.Location = new Point(177, 318);
            buttonInitializare.Name = "buttonInitializare";
            buttonInitializare.Size = new Size(75, 23);
            buttonInitializare.TabIndex = 0;
            buttonInitializare.Text = "Initializare";
            buttonInitializare.UseVisualStyleBackColor = true;
            buttonInitializare.Click += buttonInitializare_Click;
            // 
            // button2
            // 
            button2.Location = new Point(336, 281);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 1;
            button2.Text = "button2";
            button2.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.Location = new Point(473, 281);
            button3.Name = "button3";
            button3.Size = new Size(75, 23);
            button3.TabIndex = 2;
            button3.Text = "button3";
            button3.UseVisualStyleBackColor = true;
            // 
            // FormTurism
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(buttonInitializare);
            Name = "FormTurism";
            Text = "Turism";
            ResumeLayout(false);
        }

        #endregion

        private Button buttonInitializare;
        private Button button2;
        private Button button3;
    }
}
