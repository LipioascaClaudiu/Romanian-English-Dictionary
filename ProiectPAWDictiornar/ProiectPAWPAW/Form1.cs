using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using System.Drawing.Printing;
using System.Drawing;

namespace ProiectPAWPAW
{
    public partial class Form1 : Form
    {
        List<Traducere> listaTraduceri = new List<Traducere>();
        PrintDocument documentDePrintat = new PrintDocument();
        int indexCurent = 0;


        public Form1()
        {
            InitializeComponent();
            this.KeyPreview = true;
            this.KeyDown += Form1_KeyDown;

            lbTraduceri.ContextMenuStrip = cmsMenu;


            lbTraduceri.MouseDown += (s, e) =>
            {
                if (e.Button == MouseButtons.Right)
                {
                    int index = lbTraduceri.IndexFromPoint(e.Location);
                    if (index != ListBox.NoMatches)
                    {
                        lbTraduceri.SelectedIndex = index;
                    }
                }
                else if (e.Button == MouseButtons.Left && lbTraduceri.SelectedItem != null)
                {
                    lbTraduceri.DoDragDrop(lbTraduceri.SelectedItem.ToString(), DragDropEffects.Copy);
                }
            };

            tbRomana.DragEnter += tbRomana_DragEnter;
            tbRomana.DragDrop += tbRomana_DragDrop;

            tbEngleza.DragEnter += tbEngleza_DragEnter;
            tbEngleza.DragDrop += tbEngleza_DragDrop;

            tbExplicatie.DragEnter += tbExplicatie_DragEnter;
            tbExplicatie.DragDrop += tbExplicatie_DragDrop;

            lbDeRetinut.DragEnter += lbDeRetinut_DragEnter;
            lbDeRetinut.DragDrop += lbDeRetinut_DragDrop;
        }

        private void btnAdauga_Click(object sender, EventArgs e)
        {
            string cuvRo = tbRomana.Text.Trim();
            string cuvEn = tbEngleza.Text.Trim();
            string explicatie = tbExplicatie.Text.Trim();

            if (string.IsNullOrEmpty(cuvRo) || string.IsNullOrEmpty(cuvEn) || string.IsNullOrEmpty(explicatie))
            {
                MessageBox.Show("Toate câmpurile trebuie completate!", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Traducere t = new Traducere(cuvRo, cuvEn, explicatie);
            listaTraduceri.Add(t);
            lbTraduceri.Items.Add(t.ToString());

            tbRomana.Clear();
            tbEngleza.Clear();
            tbExplicatie.Clear();
        }

        private void SalveazatoolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (StreamWriter sw = new StreamWriter("traduceri.txt"))
            {
                foreach (Traducere t in listaTraduceri)
                {
                    sw.WriteLine($"{t.CuvantRomana}|{t.CuvantEngleza}|{t.Explicatie}");
                }
            }
            MessageBox.Show("Date salvate!");
        }

        private void IncarcatoolStripMenuItem_Click(object sender, EventArgs e)
        {
            IncarcaDinFisier();
            MessageBox.Show("Date încărcate!");
        }

        private void btnSalveazaFisier_Click(object sender, EventArgs e)
        {
            using (StreamWriter sw = new StreamWriter("traduceri.txt"))
            {
                foreach (Traducere t in listaTraduceri)
                {
                    sw.WriteLine($"{t.CuvantRomana}|{t.CuvantEngleza}|{t.Explicatie}");
                }
            }
            MessageBox.Show("Date salvate cu succes!");
        }

        private void btnIncarcaFisier_Click(object sender, EventArgs e)
        {
            IncarcaDinFisier();
            MessageBox.Show("Date încărcate cu succes!");
        }

        private void IncarcaDinFisier()
        {
            if (File.Exists("traduceri.txt"))
            {
                listaTraduceri.Clear();
                lbTraduceri.Items.Clear();

                string[] linii = File.ReadAllLines("traduceri.txt");
                foreach (string linie in linii)
                {
                    string[] parti = linie.Split('|');
                    if (parti.Length == 3)
                    {
                        Traducere t = new Traducere(parti[0], parti[1], parti[2]);
                        listaTraduceri.Add(t);
                        lbTraduceri.Items.Add(t.ToString());
                    }
                }
            }
            else
            {
                MessageBox.Show("Fișierul nu există!");
            }
        }

        private void btnIncarcaFisier_Click_1(object sender, EventArgs e)
        {
            IncarcaDinFisier();
            MessageBox.Show("Date încărcate cu succes!");
        }
        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnAdauga.PerformClick();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Escape)
            {
                tbRomana.Clear();
                tbEngleza.Clear();
                tbExplicatie.Clear();
                e.Handled = true;
            }
        }

        private void salveazaToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            {
                using (StreamWriter sw = new StreamWriter("traduceri.txt"))
                {
                    foreach (Traducere t in listaTraduceri)
                    {
                        sw.WriteLine($"{t.CuvantRomana}|{t.CuvantEngleza}|{t.Explicatie}");
                    }
                }
                MessageBox.Show("Date salvate cu succes!");
            }
        }

        private void incarcaToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            if (File.Exists("traduceri.txt"))
            {
                listaTraduceri.Clear();
                lbTraduceri.Items.Clear();

                string[] linii = File.ReadAllLines("traduceri.txt");
                foreach (string linie in linii)
                {
                    string[] parti = linie.Split('|');
                    if (parti.Length == 3)
                    {
                        Traducere t = new Traducere(parti[0], parti[1], parti[2]);
                        listaTraduceri.Add(t);
                        lbTraduceri.Items.Add(t.ToString());
                    }
                }
            }
            else
            {
                MessageBox.Show("Fișierul nu există!");
            }
        }

        private void iesireToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void despreToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Aplicație dicționar realizată de Lipioasca Claudiu-George.");
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void stergeTraducereToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (lbTraduceri.SelectedIndex >= 0)
            {
                listaTraduceri.RemoveAt(lbTraduceri.SelectedIndex);
                lbTraduceri.Items.RemoveAt(lbTraduceri.SelectedIndex);
            }
        }

        private void golesteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            listaTraduceri.Clear();
            lbTraduceri.Items.Clear();
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void panouInformativToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormInformatii formInfo = new FormInformatii(listaTraduceri);
            formInfo.ShowDialog();
        }
        private void ImprimaPagina(object sender, PrintPageEventArgs e)
        {
            int y = 100;
            Font font = new Font("Arial", 12);

            while (indexCurent < listaTraduceri.Count)
            {
                Traducere t = listaTraduceri[indexCurent];
                string linie = $"{t.CuvantRomana} - {t.CuvantEngleza}: {t.Explicatie}";
                e.Graphics.DrawString(linie, font, Brushes.Black, 100, y);

                y += 30;
                indexCurent++;

                if (y > e.MarginBounds.Bottom) 
                {
                    e.HasMorePages = true;
                    return;
                }
            }

            indexCurent = 0;
            e.HasMorePages = false;
        }
        private void StartImprimare()
        {
            PrintDialog pd = new PrintDialog();
            pd.Document = documentDePrintat;

            documentDePrintat.PrintPage += ImprimaPagina;

            if (pd.ShowDialog() == DialogResult.OK)
            {
                documentDePrintat.Print();
            }

            documentDePrintat.PrintPage -= ImprimaPagina; 
        }



        private void imprimaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            StartImprimare();
        }

        private void lbTraduceri_MouseDown(object sender, MouseEventArgs e)
        {
            if (lbTraduceri.SelectedItem != null)
            {
                lbTraduceri.DoDragDrop(lbTraduceri.SelectedItem.ToString(), DragDropEffects.Copy);
            }
        }
        private void tbRomana_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.Text))
            {
                e.Effect = DragDropEffects.Copy;
            }
        }

        private void tbRomana_DragDrop(object sender, DragEventArgs e)
        {
            string text = (string)e.Data.GetData(DataFormats.Text);
            string[] parti = text.Split('-', ':');
            if (parti.Length >= 1)
                tbRomana.Text = parti[0].Trim();
        }
        private void tbEngleza_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.Text))
                e.Effect = DragDropEffects.Copy;
        }

        private void tbEngleza_DragDrop(object sender, DragEventArgs e)
        {
            string text = (string)e.Data.GetData(DataFormats.Text);
            string[] parti = text.Split(new[] { " - ", ": " }, StringSplitOptions.None);
            if (parti.Length >= 2)
                tbEngleza.Text = parti[1].Trim();
        }
        private void tbExplicatie_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.Text))
                e.Effect = DragDropEffects.Copy;
        }

        private void tbExplicatie_DragDrop(object sender, DragEventArgs e)
        {
            string text = (string)e.Data.GetData(DataFormats.Text);
            string[] parti = text.Split(new[] { " - ", ": " }, StringSplitOptions.None);
            if (parti.Length >= 3)
                tbExplicatie.Text = parti[2].Trim();
        }
        private void lbDeRetinut_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(typeof(string)))
                e.Effect = DragDropEffects.Copy;
            else
                e.Effect = DragDropEffects.None;
        }
        private void lbDeRetinut_DragDrop(object sender, DragEventArgs e)
        {
            string item = (string)e.Data.GetData(typeof(string));
            if (!lbDeRetinut.Items.Contains(item))  
                lbDeRetinut.Items.Add(item);
        }
    }
}
