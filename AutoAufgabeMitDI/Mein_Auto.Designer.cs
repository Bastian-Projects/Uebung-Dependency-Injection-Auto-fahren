namespace AutoAufgabeMitDI
{
    partial class Mein_Auto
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
            ausgabeTextBox = new RichTextBox();
            ausgabe = new TextBox();
            starteMotor = new Button();
            stoppeMotor = new Button();
            bremsen = new Button();
            beschleunigen = new Button();
            info = new Button();
            typDropdown = new ComboBox();
            markeDropdown = new ComboBox();
            infoTextBox = new RichTextBox();
            SuspendLayout();
            // 
            // ausgabeTextBox
            // 
            ausgabeTextBox.BackColor = SystemColors.ControlLightLight;
            ausgabeTextBox.Location = new Point(0, 206);
            ausgabeTextBox.Name = "ausgabeTextBox";
            ausgabeTextBox.ReadOnly = true;
            ausgabeTextBox.Size = new Size(748, 236);
            ausgabeTextBox.TabIndex = 2;
            ausgabeTextBox.Text = "";
            ausgabeTextBox.TextChanged += richTextBox_TextChanged;
            // 
            // ausgabe
            // 
            ausgabe.BackColor = SystemColors.Menu;
            ausgabe.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ausgabe.Location = new Point(12, 173);
            ausgabe.Name = "ausgabe";
            ausgabe.ReadOnly = true;
            ausgabe.Size = new Size(91, 27);
            ausgabe.TabIndex = 3;
            ausgabe.Text = "Ausgabe";
            // 
            // starteMotor
            // 
            starteMotor.BackColor = SystemColors.GradientInactiveCaption;
            starteMotor.Location = new Point(452, 12);
            starteMotor.Name = "starteMotor";
            starteMotor.Size = new Size(113, 33);
            starteMotor.TabIndex = 4;
            starteMotor.Text = "Motor starten";
            starteMotor.UseVisualStyleBackColor = false;
            starteMotor.Click += MotorStarten;
            // 
            // stoppeMotor
            // 
            stoppeMotor.BackColor = SystemColors.GradientInactiveCaption;
            stoppeMotor.Location = new Point(452, 51);
            stoppeMotor.Name = "stoppeMotor";
            stoppeMotor.Size = new Size(113, 33);
            stoppeMotor.TabIndex = 4;
            stoppeMotor.Text = "Motor stoppen";
            stoppeMotor.UseVisualStyleBackColor = false;
            stoppeMotor.Click += MotorStoppen;
            // 
            // bremsen
            // 
            bremsen.Location = new Point(571, 51);
            bremsen.Name = "bremsen";
            bremsen.Size = new Size(165, 33);
            bremsen.TabIndex = 4;
            bremsen.Text = "Geschwindigkeit verringern";
            bremsen.UseVisualStyleBackColor = true;
            bremsen.Click += GeschwindigkeitVerringern;
            // 
            // beschleunigen
            // 
            beschleunigen.Location = new Point(571, 12);
            beschleunigen.Name = "beschleunigen";
            beschleunigen.Size = new Size(165, 33);
            beschleunigen.TabIndex = 4;
            beschleunigen.Text = "Geschwindigkeit erhöhen";
            beschleunigen.UseVisualStyleBackColor = true;
            beschleunigen.Click += GeschwindigkeitErhoehen;
            // 
            // info
            // 
            info.BackColor = SystemColors.Info;
            info.Location = new Point(344, 12);
            info.Name = "info";
            info.Size = new Size(102, 33);
            info.TabIndex = 5;
            info.Text = "Info";
            info.UseVisualStyleBackColor = false;
            info.Click += Info_Click;
            // 
            // typDropdown
            // 
            typDropdown.DropDownWidth = 150;
            typDropdown.FormattingEnabled = true;
            typDropdown.Location = new Point(12, 12);
            typDropdown.Name = "typDropdown";
            typDropdown.Size = new Size(160, 23);
            typDropdown.TabIndex = 6;
            typDropdown.Text = "Typ";
            typDropdown.SelectedIndexChanged += typeDropdown_SelectedIndexChanged;
            // 
            // markeDropdown
            // 
            markeDropdown.DropDownWidth = 150;
            markeDropdown.FormattingEnabled = true;
            markeDropdown.Location = new Point(178, 12);
            markeDropdown.Name = "markeDropdown";
            markeDropdown.Size = new Size(160, 23);
            markeDropdown.TabIndex = 6;
            markeDropdown.Text = "Marke";
            markeDropdown.SelectedIndexChanged += brandDropdown_SelectedIndexChanged;
            // 
            // infoTextBox
            // 
            infoTextBox.Location = new Point(12, 51);
            infoTextBox.Name = "infoTextBox";
            infoTextBox.ReadOnly = true;
            infoTextBox.Size = new Size(326, 116);
            infoTextBox.TabIndex = 7;
            infoTextBox.Text = "Information:\n\nZuerst muss ein Typ und eine Marke ausgewählt werden.\nDanach kann das ausgewählte Fahrzeug gestartet und\ngefahren werden. \nDies kann über die Buttons rechts gesteuert werden.";
            // 
            // Mein_Auto
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(748, 442);
            Controls.Add(infoTextBox);
            Controls.Add(markeDropdown);
            Controls.Add(typDropdown);
            Controls.Add(info);
            Controls.Add(beschleunigen);
            Controls.Add(bremsen);
            Controls.Add(stoppeMotor);
            Controls.Add(starteMotor);
            Controls.Add(ausgabe);
            Controls.Add(ausgabeTextBox);
            Name = "Mein_Auto";
            Text = "Mein Auto";
            ResumeLayout(false);
            PerformLayout();
        }
        private void richTextBox_TextChanged(object sender, EventArgs e)
        {
            // set the current caret position to the end
            ausgabeTextBox.SelectionStart = ausgabeTextBox.Text.Length;
            // scroll it automatically
            ausgabeTextBox.ScrollToCaret();
        }
        #endregion
        private RichTextBox ausgabeTextBox;
        private TextBox ausgabe;
        private Button starteMotor;
        private Button stoppeMotor;
        private Button bremsen;
        private Button beschleunigen;
        private Button info;
        private ComboBox typDropdown;
        private ComboBox markeDropdown;
        private RichTextBox infoTextBox;
    }
}
