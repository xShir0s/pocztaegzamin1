namespace pocztaegzamin1
{
    partial class Form1
    {
        /// <summary>
        /// Wymagana zmienna projektanta.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Wyczyść wszystkie używane zasoby.
        /// </summary>
        /// <param name="disposing">prawda, jeżeli zarządzane zasoby powinny zostać zlikwidowane; Fałsz w przeciwnym wypadku.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Kod generowany przez Projektanta formularzy systemu Windows

        /// <summary>
        /// Metoda wymagana do obsługi projektanta — nie należy modyfikować
        /// jej zawartości w edytorze kodu.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.pocztowka = new System.Windows.Forms.RadioButton();
            this.list = new System.Windows.Forms.RadioButton();
            this.paczka = new System.Windows.Forms.RadioButton();
            this.cena = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.ulica = new System.Windows.Forms.TextBox();
            this.cenalabel = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.kodpocztowy = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.miasto = new System.Windows.Forms.TextBox();
            this.zatwierdz = new System.Windows.Forms.Button();
            this.alert = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.paczka);
            this.groupBox1.Controls.Add(this.list);
            this.groupBox1.Controls.Add(this.pocztowka);
            this.groupBox1.Location = new System.Drawing.Point(40, 40);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(200, 101);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Rodzaj Przesyłki";
            // 
            // pocztowka
            // 
            this.pocztowka.AutoSize = true;
            this.pocztowka.Location = new System.Drawing.Point(7, 20);
            this.pocztowka.Name = "pocztowka";
            this.pocztowka.Size = new System.Drawing.Size(78, 17);
            this.pocztowka.TabIndex = 0;
            this.pocztowka.TabStop = true;
            this.pocztowka.Text = "Pocztówka";
            this.pocztowka.UseVisualStyleBackColor = true;
            // 
            // list
            // 
            this.list.AutoSize = true;
            this.list.Location = new System.Drawing.Point(7, 44);
            this.list.Name = "list";
            this.list.Size = new System.Drawing.Size(41, 17);
            this.list.TabIndex = 1;
            this.list.TabStop = true;
            this.list.Text = "List";
            this.list.UseVisualStyleBackColor = true;
            // 
            // paczka
            // 
            this.paczka.AutoSize = true;
            this.paczka.Location = new System.Drawing.Point(7, 68);
            this.paczka.Name = "paczka";
            this.paczka.Size = new System.Drawing.Size(61, 17);
            this.paczka.TabIndex = 2;
            this.paczka.TabStop = true;
            this.paczka.Text = "Paczka";
            this.paczka.UseVisualStyleBackColor = true;
            // 
            // cena
            // 
            this.cena.Location = new System.Drawing.Point(40, 147);
            this.cena.Name = "cena";
            this.cena.Size = new System.Drawing.Size(200, 23);
            this.cena.TabIndex = 1;
            this.cena.Text = "Sprawdź cenę";
            this.cena.UseVisualStyleBackColor = true;
            this.cena.Click += new System.EventHandler(this.cena_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(40, 176);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(109, 68);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.miasto);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.kodpocztowy);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.ulica);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Location = new System.Drawing.Point(360, 40);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(216, 204);
            this.groupBox2.TabIndex = 4;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "groupBox2";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(7, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(88, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Ulica z numerem:";
            // 
            // ulica
            // 
            this.ulica.Location = new System.Drawing.Point(6, 35);
            this.ulica.Name = "ulica";
            this.ulica.Size = new System.Drawing.Size(116, 20);
            this.ulica.TabIndex = 1;
            // 
            // cenalabel
            // 
            this.cenalabel.AutoSize = true;
            this.cenalabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.cenalabel.Location = new System.Drawing.Point(156, 177);
            this.cenalabel.Name = "cenalabel";
            this.cenalabel.Size = new System.Drawing.Size(56, 20);
            this.cenalabel.TabIndex = 5;
            this.cenalabel.Text = "Cena:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(6, 62);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(75, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Kod Pocztowy";
            // 
            // kodpocztowy
            // 
            this.kodpocztowy.Location = new System.Drawing.Point(6, 79);
            this.kodpocztowy.Name = "kodpocztowy";
            this.kodpocztowy.Size = new System.Drawing.Size(116, 20);
            this.kodpocztowy.TabIndex = 3;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(7, 106);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(38, 13);
            this.label4.TabIndex = 4;
            this.label4.Text = "Miasto";
            // 
            // miasto
            // 
            this.miasto.Location = new System.Drawing.Point(6, 122);
            this.miasto.Name = "miasto";
            this.miasto.Size = new System.Drawing.Size(116, 20);
            this.miasto.TabIndex = 5;
            // 
            // zatwierdz
            // 
            this.zatwierdz.Location = new System.Drawing.Point(12, 246);
            this.zatwierdz.Name = "zatwierdz";
            this.zatwierdz.Size = new System.Drawing.Size(569, 23);
            this.zatwierdz.TabIndex = 6;
            this.zatwierdz.Text = "Zatwierdź";
            this.zatwierdz.UseVisualStyleBackColor = true;
            this.zatwierdz.Click += new System.EventHandler(this.zatwierdz_Click);
            // 
            // alert
            // 
            this.alert.AutoSize = true;
            this.alert.Location = new System.Drawing.Point(205, 272);
            this.alert.Name = "alert";
            this.alert.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.alert.Size = new System.Drawing.Size(0, 13);
            this.alert.TabIndex = 7;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(593, 290);
            this.Controls.Add(this.alert);
            this.Controls.Add(this.zatwierdz);
            this.Controls.Add(this.cenalabel);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.cena);
            this.Controls.Add(this.groupBox1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton paczka;
        private System.Windows.Forms.RadioButton list;
        private System.Windows.Forms.RadioButton pocztowka;
        private System.Windows.Forms.Button cena;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox ulica;
        private System.Windows.Forms.Label cenalabel;
        private System.Windows.Forms.TextBox kodpocztowy;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox miasto;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button zatwierdz;
        private System.Windows.Forms.Label alert;
    }
}

