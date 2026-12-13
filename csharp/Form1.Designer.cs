namespace kütüphaneOtomasyonu
{
    partial class Form1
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
            this.dgvKitaplar = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtKitapAdi = new System.Windows.Forms.TextBox();
            this.txtYazar = new System.Windows.Forms.TextBox();
            this.txtSayfaSayisi = new System.Windows.Forms.TextBox();
            this.txtStok = new System.Windows.Forms.TextBox();
            this.btnKitapListele = new System.Windows.Forms.Button();
            this.btnKitapEkle = new System.Windows.Forms.Button();
            this.dgvOdunc = new System.Windows.Forms.DataGridView();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txtUyeID = new System.Windows.Forms.TextBox();
            this.txtOduncKitapID = new System.Windows.Forms.TextBox();
            this.txtIslemID = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.btnEnCokOkuyan = new System.Windows.Forms.Button();
            this.btnKitapİade = new System.Windows.Forms.Button();
            this.btnOduncVer = new System.Windows.Forms.Button();
            this.txtKitapID = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.btnKitapGüncelle = new System.Windows.Forms.Button();
            this.btnKitapSil = new System.Windows.Forms.Button();
            this.lblEnCokOkuyan = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKitaplar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOdunc)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvKitaplar
            // 
            this.dgvKitaplar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvKitaplar.Location = new System.Drawing.Point(25, 28);
            this.dgvKitaplar.Name = "dgvKitaplar";
            this.dgvKitaplar.Size = new System.Drawing.Size(415, 246);
            this.dgvKitaplar.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(496, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(49, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Kitap Adı";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(496, 49);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(34, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Yazar";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(496, 90);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(64, 13);
            this.label3.TabIndex = 3;
            this.label3.Text = "Sayfa Sayısı";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(496, 128);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(29, 13);
            this.label4.TabIndex = 4;
            this.label4.Text = "Stok";
            // 
            // txtKitapAdi
            // 
            this.txtKitapAdi.Location = new System.Drawing.Point(582, 6);
            this.txtKitapAdi.Name = "txtKitapAdi";
            this.txtKitapAdi.Size = new System.Drawing.Size(159, 20);
            this.txtKitapAdi.TabIndex = 5;
            // 
            // txtYazar
            // 
            this.txtYazar.Location = new System.Drawing.Point(582, 42);
            this.txtYazar.Name = "txtYazar";
            this.txtYazar.Size = new System.Drawing.Size(159, 20);
            this.txtYazar.TabIndex = 6;
            // 
            // txtSayfaSayisi
            // 
            this.txtSayfaSayisi.Location = new System.Drawing.Point(582, 83);
            this.txtSayfaSayisi.Name = "txtSayfaSayisi";
            this.txtSayfaSayisi.Size = new System.Drawing.Size(100, 20);
            this.txtSayfaSayisi.TabIndex = 7;
            // 
            // txtStok
            // 
            this.txtStok.Location = new System.Drawing.Point(582, 121);
            this.txtStok.Name = "txtStok";
            this.txtStok.Size = new System.Drawing.Size(100, 20);
            this.txtStok.TabIndex = 8;
            // 
            // btnKitapListele
            // 
            this.btnKitapListele.Location = new System.Drawing.Point(499, 326);
            this.btnKitapListele.Name = "btnKitapListele";
            this.btnKitapListele.Size = new System.Drawing.Size(75, 23);
            this.btnKitapListele.TabIndex = 9;
            this.btnKitapListele.Text = "Listele";
            this.btnKitapListele.UseVisualStyleBackColor = true;
            this.btnKitapListele.Click += new System.EventHandler(this.btnKitapListele_Click);
            // 
            // btnKitapEkle
            // 
            this.btnKitapEkle.Location = new System.Drawing.Point(616, 326);
            this.btnKitapEkle.Name = "btnKitapEkle";
            this.btnKitapEkle.Size = new System.Drawing.Size(75, 23);
            this.btnKitapEkle.TabIndex = 10;
            this.btnKitapEkle.Text = "Kitap Ekle";
            this.btnKitapEkle.UseVisualStyleBackColor = true;
            this.btnKitapEkle.Click += new System.EventHandler(this.btnKitapEkle_Click);
            // 
            // dgvOdunc
            // 
            this.dgvOdunc.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOdunc.Location = new System.Drawing.Point(25, 302);
            this.dgvOdunc.Name = "dgvOdunc";
            this.dgvOdunc.Size = new System.Drawing.Size(415, 228);
            this.dgvOdunc.TabIndex = 11;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(25, 277);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(119, 13);
            this.label5.TabIndex = 12;
            this.label5.Text = "Ödünç işlemleri Tablosu";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(25, 9);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(83, 13);
            this.label6.TabIndex = 13;
            this.label6.Text = "Kitaplar Tablosu";
            // 
            // txtUyeID
            // 
            this.txtUyeID.Location = new System.Drawing.Point(582, 154);
            this.txtUyeID.Name = "txtUyeID";
            this.txtUyeID.Size = new System.Drawing.Size(100, 20);
            this.txtUyeID.TabIndex = 14;
            // 
            // txtOduncKitapID
            // 
            this.txtOduncKitapID.Location = new System.Drawing.Point(582, 224);
            this.txtOduncKitapID.Name = "txtOduncKitapID";
            this.txtOduncKitapID.Size = new System.Drawing.Size(100, 20);
            this.txtOduncKitapID.TabIndex = 15;
            // 
            // txtIslemID
            // 
            this.txtIslemID.Location = new System.Drawing.Point(582, 263);
            this.txtIslemID.Name = "txtIslemID";
            this.txtIslemID.Size = new System.Drawing.Size(100, 20);
            this.txtIslemID.TabIndex = 16;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(496, 161);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(40, 13);
            this.label7.TabIndex = 17;
            this.label7.Text = "Üye ID";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(496, 231);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(80, 13);
            this.label8.TabIndex = 18;
            this.label8.Text = "Ödünç Kitap ID";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(496, 270);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(45, 13);
            this.label9.TabIndex = 19;
            this.label9.Text = "İşlem ID";
            // 
            // btnEnCokOkuyan
            // 
            this.btnEnCokOkuyan.Location = new System.Drawing.Point(539, 461);
            this.btnEnCokOkuyan.Name = "btnEnCokOkuyan";
            this.btnEnCokOkuyan.Size = new System.Drawing.Size(143, 23);
            this.btnEnCokOkuyan.TabIndex = 20;
            this.btnEnCokOkuyan.Text = "En Çok Okuyan Üye";
            this.btnEnCokOkuyan.UseVisualStyleBackColor = true;
            this.btnEnCokOkuyan.Click += new System.EventHandler(this.btnEnCokOkuyan_Click);
            // 
            // btnKitapİade
            // 
            this.btnKitapİade.Location = new System.Drawing.Point(616, 372);
            this.btnKitapİade.Name = "btnKitapİade";
            this.btnKitapİade.Size = new System.Drawing.Size(75, 23);
            this.btnKitapİade.TabIndex = 21;
            this.btnKitapİade.Text = "Kitap İade";
            this.btnKitapİade.UseVisualStyleBackColor = true;
            // 
            // btnOduncVer
            // 
            this.btnOduncVer.Location = new System.Drawing.Point(501, 372);
            this.btnOduncVer.Name = "btnOduncVer";
            this.btnOduncVer.Size = new System.Drawing.Size(75, 23);
            this.btnOduncVer.TabIndex = 22;
            this.btnOduncVer.Text = "Ödünç Ver";
            this.btnOduncVer.UseVisualStyleBackColor = true;
            this.btnOduncVer.Click += new System.EventHandler(this.btnOduncVer_Click);
            // 
            // txtKitapID
            // 
            this.txtKitapID.Location = new System.Drawing.Point(582, 190);
            this.txtKitapID.Name = "txtKitapID";
            this.txtKitapID.Size = new System.Drawing.Size(100, 20);
            this.txtKitapID.TabIndex = 23;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(496, 197);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(45, 13);
            this.label10.TabIndex = 24;
            this.label10.Text = "Kitap ID";
            // 
            // btnKitapGüncelle
            // 
            this.btnKitapGüncelle.Location = new System.Drawing.Point(499, 415);
            this.btnKitapGüncelle.Name = "btnKitapGüncelle";
            this.btnKitapGüncelle.Size = new System.Drawing.Size(98, 23);
            this.btnKitapGüncelle.TabIndex = 25;
            this.btnKitapGüncelle.Text = "Kitap Güncelle";
            this.btnKitapGüncelle.UseVisualStyleBackColor = true;
            this.btnKitapGüncelle.Click += new System.EventHandler(this.btnKitapGüncelle_Click);
            // 
            // btnKitapSil
            // 
            this.btnKitapSil.Location = new System.Drawing.Point(616, 415);
            this.btnKitapSil.Name = "btnKitapSil";
            this.btnKitapSil.Size = new System.Drawing.Size(75, 23);
            this.btnKitapSil.TabIndex = 26;
            this.btnKitapSil.Text = "Kitap Sil";
            this.btnKitapSil.UseVisualStyleBackColor = true;
            this.btnKitapSil.Click += new System.EventHandler(this.btnKitapSil_Click);
            // 
            // lblEnCokOkuyan
            // 
            this.lblEnCokOkuyan.AutoSize = true;
            this.lblEnCokOkuyan.Location = new System.Drawing.Point(512, 507);
            this.lblEnCokOkuyan.Name = "lblEnCokOkuyan";
            this.lblEnCokOkuyan.Size = new System.Drawing.Size(85, 13);
            this.lblEnCokOkuyan.TabIndex = 27;
            this.lblEnCokOkuyan.Text = "En Çok Okuyan;";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(861, 542);
            this.Controls.Add(this.lblEnCokOkuyan);
            this.Controls.Add(this.btnKitapSil);
            this.Controls.Add(this.btnKitapGüncelle);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.txtKitapID);
            this.Controls.Add(this.btnOduncVer);
            this.Controls.Add(this.btnKitapİade);
            this.Controls.Add(this.btnEnCokOkuyan);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.txtIslemID);
            this.Controls.Add(this.txtOduncKitapID);
            this.Controls.Add(this.txtUyeID);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.dgvOdunc);
            this.Controls.Add(this.btnKitapEkle);
            this.Controls.Add(this.btnKitapListele);
            this.Controls.Add(this.txtStok);
            this.Controls.Add(this.txtSayfaSayisi);
            this.Controls.Add(this.txtYazar);
            this.Controls.Add(this.txtKitapAdi);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgvKitaplar);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.dgvKitaplar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOdunc)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvKitaplar;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtKitapAdi;
        private System.Windows.Forms.TextBox txtYazar;
        private System.Windows.Forms.TextBox txtSayfaSayisi;
        private System.Windows.Forms.TextBox txtStok;
        private System.Windows.Forms.Button btnKitapListele;
        private System.Windows.Forms.Button btnKitapEkle;
        private System.Windows.Forms.DataGridView dgvOdunc;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtUyeID;
        private System.Windows.Forms.TextBox txtOduncKitapID;
        private System.Windows.Forms.TextBox txtIslemID;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button btnEnCokOkuyan;
        private System.Windows.Forms.Button btnKitapİade;
        private System.Windows.Forms.Button btnOduncVer;
        private System.Windows.Forms.TextBox txtKitapID;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Button btnKitapGüncelle;
        private System.Windows.Forms.Button btnKitapSil;
        private System.Windows.Forms.Label lblEnCokOkuyan;
    }
}

