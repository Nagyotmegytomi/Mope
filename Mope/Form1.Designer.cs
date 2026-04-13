namespace Mope
{
    partial class Form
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
            dgadatok = new DataGridView();
            nev = new DataGridViewTextBoxColumn();
            termekszam = new DataGridViewTextBoxColumn();
            csoport_azon = new DataGridViewTextBoxColumn();
            leiras = new DataGridViewTextBoxColumn();
            raktaron = new DataGridViewTextBoxColumn();
            berleti_kod = new DataGridViewTextBoxColumn();
            kaucio = new DataGridViewTextBoxColumn();
            suly = new DataGridViewTextBoxColumn();
            meret = new DataGridViewTextBoxColumn();
            nettoar = new DataGridViewTextBoxColumn();
            afa_kod = new DataGridViewTextBoxColumn();
            kedvezmeny = new DataGridViewTextBoxColumn();
            groupBox1 = new GroupBox();
            rbmodositas = new RadioButton();
            rbujfelvi = new RadioButton();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            label11 = new Label();
            label12 = new Label();
            txnev = new TextBox();
            txtermeksz = new TextBox();
            txazon = new TextBox();
            txleiras = new TextBox();
            txelerheto = new TextBox();
            txberletik = new TextBox();
            txkaucio = new TextBox();
            txsuly = new TextBox();
            txmeret = new TextBox();
            txnetto = new TextBox();
            txafa = new TextBox();
            txkedvezmeny = new TextBox();
            btmentes = new Button();
            btkilepes = new Button();
            ((System.ComponentModel.ISupportInitialize)dgadatok).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // dgadatok
            // 
            dgadatok.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgadatok.Columns.AddRange(new DataGridViewColumn[] { nev, termekszam, csoport_azon, leiras, raktaron, berleti_kod, kaucio, suly, meret, nettoar, afa_kod, kedvezmeny });
            dgadatok.Location = new Point(12, 12);
            dgadatok.Name = "dgadatok";
            dgadatok.Size = new Size(1244, 438);
            dgadatok.TabIndex = 0;
            dgadatok.CellClick += dgadatok_CellClick;
            // 
            // nev
            // 
            nev.HeaderText = "Termék Neve:";
            nev.Name = "nev";
            // 
            // termekszam
            // 
            termekszam.HeaderText = "Termék Szám";
            termekszam.Name = "termekszam";
            // 
            // csoport_azon
            // 
            csoport_azon.HeaderText = "Csoport Azonosító";
            csoport_azon.Name = "csoport_azon";
            csoport_azon.ReadOnly = true;
            // 
            // leiras
            // 
            leiras.HeaderText = "Leírás";
            leiras.Name = "leiras";
            // 
            // raktaron
            // 
            raktaron.HeaderText = "Eleérhetőség";
            raktaron.Name = "raktaron";
            // 
            // berleti_kod
            // 
            berleti_kod.HeaderText = "Bérleti Kód";
            berleti_kod.Name = "berleti_kod";
            // 
            // kaucio
            // 
            kaucio.HeaderText = "Kaució";
            kaucio.Name = "kaucio";
            // 
            // suly
            // 
            suly.HeaderText = "Temék Súly";
            suly.Name = "suly";
            suly.ReadOnly = true;
            // 
            // meret
            // 
            meret.HeaderText = "Méret";
            meret.Name = "meret";
            meret.ReadOnly = true;
            // 
            // nettoar
            // 
            nettoar.HeaderText = "Nettó Ár";
            nettoar.Name = "nettoar";
            nettoar.ReadOnly = true;
            // 
            // afa_kod
            // 
            afa_kod.HeaderText = "Áfa Kód";
            afa_kod.Name = "afa_kod";
            afa_kod.ReadOnly = true;
            // 
            // kedvezmeny
            // 
            kedvezmeny.HeaderText = "Kedvezmény";
            kedvezmeny.Name = "kedvezmeny";
            kedvezmeny.ReadOnly = true;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(rbmodositas);
            groupBox1.Controls.Add(rbujfelvi);
            groupBox1.Location = new Point(12, 489);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(200, 100);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "groupBox1";
            // 
            // rbmodositas
            // 
            rbmodositas.AutoSize = true;
            rbmodositas.Location = new Point(16, 65);
            rbmodositas.Name = "rbmodositas";
            rbmodositas.Size = new Size(133, 19);
            rbmodositas.TabIndex = 1;
            rbmodositas.TabStop = true;
            rbmodositas.Text = "Termék módosítása";
            rbmodositas.UseVisualStyleBackColor = true;
            rbmodositas.CheckedChanged += rbmodositas_CheckedChanged;
            // 
            // rbujfelvi
            // 
            rbujfelvi.AutoSize = true;
            rbujfelvi.Location = new Point(16, 31);
            rbujfelvi.Name = "rbujfelvi";
            rbujfelvi.Size = new Size(136, 19);
            rbujfelvi.TabIndex = 0;
            rbujfelvi.TabStop = true;
            rbujfelvi.Text = "Új termék felvétele";
            rbujfelvi.UseVisualStyleBackColor = true;
            rbujfelvi.CheckedChanged += rbujfelvi_CheckedChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(248, 481);
            label1.Name = "label1";
            label1.Size = new Size(84, 15);
            label1.TabIndex = 2;
            label1.Text = "Termék neve:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(248, 524);
            label2.Name = "label2";
            label2.Size = new Size(84, 15);
            label2.TabIndex = 3;
            label2.Text = "Termék szám:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(248, 569);
            label3.Name = "label3";
            label3.Size = new Size(111, 15);
            label3.TabIndex = 4;
            label3.Text = "Csoport Azonosító:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(482, 481);
            label4.Name = "label4";
            label4.Size = new Size(39, 15);
            label4.TabIndex = 5;
            label4.Text = "Leírás";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(482, 524);
            label5.Name = "label5";
            label5.Size = new Size(73, 15);
            label5.TabIndex = 6;
            label5.Text = "Elérhetőség";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(482, 574);
            label6.Name = "label6";
            label6.Size = new Size(69, 15);
            label6.TabIndex = 7;
            label6.Text = "Bérleti kód";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(715, 481);
            label7.Name = "label7";
            label7.Size = new Size(44, 15);
            label7.TabIndex = 8;
            label7.Text = "Kaució";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(715, 527);
            label8.Name = "label8";
            label8.Size = new Size(74, 15);
            label8.TabIndex = 9;
            label8.Text = "Termék sűly";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(717, 574);
            label9.Name = "label9";
            label9.Size = new Size(42, 15);
            label9.TabIndex = 10;
            label9.Text = "Méret";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(974, 481);
            label10.Name = "label10";
            label10.Size = new Size(56, 15);
            label10.TabIndex = 11;
            label10.Text = "Nettó Ár";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(974, 527);
            label11.Name = "label11";
            label11.Size = new Size(50, 15);
            label11.TabIndex = 12;
            label11.Text = "Áfa kód";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(974, 574);
            label12.Name = "label12";
            label12.Size = new Size(80, 15);
            label12.TabIndex = 13;
            label12.Text = "Kedvezmény";
            // 
            // txnev
            // 
            txnev.Location = new Point(365, 481);
            txnev.Name = "txnev";
            txnev.Size = new Size(100, 23);
            txnev.TabIndex = 14;
            // 
            // txtermeksz
            // 
            txtermeksz.Location = new Point(365, 520);
            txtermeksz.Name = "txtermeksz";
            txtermeksz.Size = new Size(100, 23);
            txtermeksz.TabIndex = 15;
            // 
            // txazon
            // 
            txazon.Location = new Point(365, 569);
            txazon.Name = "txazon";
            txazon.Size = new Size(100, 23);
            txazon.TabIndex = 16;
            // 
            // txleiras
            // 
            txleiras.Location = new Point(569, 478);
            txleiras.Name = "txleiras";
            txleiras.Size = new Size(100, 23);
            txleiras.TabIndex = 17;
            // 
            // txelerheto
            // 
            txelerheto.Location = new Point(569, 521);
            txelerheto.Name = "txelerheto";
            txelerheto.Size = new Size(100, 23);
            txelerheto.TabIndex = 18;
            // 
            // txberletik
            // 
            txberletik.Location = new Point(569, 574);
            txberletik.Name = "txberletik";
            txberletik.Size = new Size(100, 23);
            txberletik.TabIndex = 19;
            // 
            // txkaucio
            // 
            txkaucio.Location = new Point(806, 481);
            txkaucio.Name = "txkaucio";
            txkaucio.Size = new Size(100, 23);
            txkaucio.TabIndex = 20;
            // 
            // txsuly
            // 
            txsuly.Location = new Point(806, 524);
            txsuly.Name = "txsuly";
            txsuly.Size = new Size(100, 23);
            txsuly.TabIndex = 21;
            // 
            // txmeret
            // 
            txmeret.Location = new Point(806, 571);
            txmeret.Name = "txmeret";
            txmeret.Size = new Size(100, 23);
            txmeret.TabIndex = 22;
            // 
            // txnetto
            // 
            txnetto.Location = new Point(1060, 478);
            txnetto.Name = "txnetto";
            txnetto.Size = new Size(100, 23);
            txnetto.TabIndex = 23;
            // 
            // txafa
            // 
            txafa.Location = new Point(1060, 524);
            txafa.Name = "txafa";
            txafa.Size = new Size(100, 23);
            txafa.TabIndex = 24;
            // 
            // txkedvezmeny
            // 
            txkedvezmeny.Location = new Point(1060, 574);
            txkedvezmeny.Name = "txkedvezmeny";
            txkedvezmeny.Size = new Size(100, 23);
            txkedvezmeny.TabIndex = 25;
            // 
            // btmentes
            // 
            btmentes.Location = new Point(45, 595);
            btmentes.Name = "btmentes";
            btmentes.Size = new Size(149, 52);
            btmentes.TabIndex = 26;
            btmentes.Text = "Mentés";
            btmentes.UseVisualStyleBackColor = true;
            btmentes.Click += btmentes_Click;
            // 
            // btkilepes
            // 
            btkilepes.Location = new Point(1142, 617);
            btkilepes.Name = "btkilepes";
            btkilepes.Size = new Size(114, 30);
            btkilepes.TabIndex = 27;
            btkilepes.Text = "Kilépés";
            btkilepes.UseVisualStyleBackColor = true;
            btkilepes.Click += btkilepes_Click;
            // 
            // Form
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1268, 659);
            Controls.Add(btkilepes);
            Controls.Add(btmentes);
            Controls.Add(txkedvezmeny);
            Controls.Add(txafa);
            Controls.Add(txnetto);
            Controls.Add(txmeret);
            Controls.Add(txsuly);
            Controls.Add(txkaucio);
            Controls.Add(txberletik);
            Controls.Add(txelerheto);
            Controls.Add(txleiras);
            Controls.Add(txazon);
            Controls.Add(txtermeksz);
            Controls.Add(txnev);
            Controls.Add(label12);
            Controls.Add(label11);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(groupBox1);
            Controls.Add(dgadatok);
            Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            Name = "Form";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgadatok).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgadatok;
        private GroupBox groupBox1;
        private DataGridViewTextBoxColumn nev;
        private DataGridViewTextBoxColumn termekszam;
        private DataGridViewTextBoxColumn csoport_azon;
        private DataGridViewTextBoxColumn leiras;
        private DataGridViewTextBoxColumn raktaron;
        private DataGridViewTextBoxColumn berleti_kod;
        private DataGridViewTextBoxColumn kaucio;
        private DataGridViewTextBoxColumn suly;
        private DataGridViewTextBoxColumn meret;
        private DataGridViewTextBoxColumn nettoar;
        private DataGridViewTextBoxColumn afa_kod;
        private DataGridViewTextBoxColumn kedvezmeny;
        private RadioButton rbmodositas;
        private RadioButton rbujfelvi;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private Label label11;
        private Label label12;
        private TextBox txnev;
        private TextBox txtermeksz;
        private TextBox txazon;
        private TextBox txleiras;
        private TextBox txelerheto;
        private TextBox txberletik;
        private TextBox txkaucio;
        private TextBox txsuly;
        private TextBox txmeret;
        private TextBox txnetto;
        private TextBox txafa;
        private TextBox txkedvezmeny;
        private Button btmentes;
        private Button btkilepes;
    }
}
