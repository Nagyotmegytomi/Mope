namespace Mope
{
    public partial class Form : System.Windows.Forms.Form
    {

        void tablakitoltes()
        {
            dgadatok.Rows.Clear();
            string lekerdezes = "select * from termekek";
            Adatbazis ab = new Adatbazis(lekerdezes);
            while (ab.Dr.Read())
            {
                dgadatok.Rows.Add(ab.Dr["nev"], ab.Dr["termekszam"], ab.Dr["csoport_azon"], ab.Dr["leiras"], ab.Dr["raktaron"], ab.Dr["berleti_kod"], ab.Dr["kaucio"], ab.Dr["suly"], ab.Dr["meret"], ab.Dr["nettoar"], ab.Dr["afa_kod"], ab.Dr["kedvezmeny"]);
            }
        }
        public Form()
        {
            InitializeComponent();
            tablakitoltes();
            rbujfelvi.Checked = true;
        }

        private void dgadatok_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow sor = dgadatok.Rows[e.RowIndex];
                txnev.Text = sor.Cells["nev"].Value.ToString();
                txtermeksz.Text = sor.Cells["termekszam"].Value.ToString();
                txazon.Text = sor.Cells["csoport_azon"].Value.ToString();
                txleiras.Text = sor.Cells["leiras"].Value.ToString();
                txelerheto.Text = sor.Cells["raktaron"].Value.ToString();
                txberletik.Text = sor.Cells["berleti_kod"].Value.ToString();
                txkaucio.Text = sor.Cells["kaucio"].Value.ToString();
                txsuly.Text = sor.Cells["suly"].Value.ToString();
                txmeret.Text = sor.Cells["meret"].Value.ToString();
                txnetto.Text = sor.Cells["nettoar"].Value.ToString();
                txafa.Text = sor.Cells["afa_kod"].Value.ToString();
                txkedvezmeny.Text = sor.Cells["kedvezmeny"].Value.ToString();
            }

        }

        private void btmentes_Click(object sender, EventArgs e)
        {
            if (rbujfelvi.Checked)
            {
                string lekerdezes = "insert into termekek (termekszam, csoport_azon, nev, leiras, raktaron, berleti_kod, kaucio, suly, meret, nettoar, afa_kod, kedvezmeny) values ('" + txtermeksz.Text + "', '" + txazon.Text + "', '" + txnev.Text + "', '" + txleiras.Text + "', '" + txelerheto.Text + "', '" + txberletik.Text + "', '" + txkaucio.Text + "', '" + txsuly.Text + "','" + txmeret.Text + "', '" + txnetto.Text + "', '" + txafa.Text + "', '" + txkedvezmeny.Text + "')";
                Adatbazis ab = new Adatbazis(lekerdezes);
                ab.Dr.Read();
                MessageBox.Show("Sikeres mentés!");
            }
            else if (rbmodositas.Checked)
            {
                string lekerdezes = "update termekek set termekszam = '" + txtermeksz.Text + "', csoport_azon = '" + txazon.Text + "', nev = '" + txnev.Text + "', leiras = '" + txleiras.Text + "', raktaron = '" + txelerheto.Text + "', berleti_kod = '" + txberletik.Text + "', kaucio = '" + txkaucio.Text + "', suly = '" + txsuly.Text + "', meret = '" + txmeret.Text + "', nettoar = '" + txnetto.Text + "',afa_kod = '" + txafa.Text + "', kedvezmeny = '" + txkedvezmeny.Text + "' where termekszam = '" + txtermeksz.Text + "'";
                Adatbazis ab = new Adatbazis(lekerdezes);
                ab.Dr.Read();
                MessageBox.Show("Sikeres Módosítás!");
            }
            else
            {
                MessageBox.Show("Eltörted a programom te gonosz! :c");
            }
            tablakitoltes();
        }

        private void rbujfelvi_CheckedChanged(object sender, EventArgs e)
        {
            txnev.Text = "";
            txtermeksz.Text = "";
            txazon.Text = "";
            txleiras.Text = "";
            txelerheto.Text = "";
            txberletik.Text = "";
            txkaucio.Text = "";
            txsuly.Text = "";
            txmeret.Text = "";
            txnetto.Text = "";
            txafa.Text = "";
            txkedvezmeny.Text = "";
            dgadatok.Enabled = false;
        }

        private void rbmodositas_CheckedChanged(object sender, EventArgs e)
        {
            dgadatok.Enabled = true;
        }

        private void btkilepes_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
