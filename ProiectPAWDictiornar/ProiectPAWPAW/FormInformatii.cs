using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace ProiectPAWPAW
{
    public partial class FormInformatii : Form
    {
        public FormInformatii(List<Traducere> traduceri)
        {
            InitializeComponent();
            AfiseazaStatistici(traduceri);
        }

        private void AfiseazaStatistici(List<Traducere> traduceri)
        {
            var grupare = traduceri
                .GroupBy(t => t.CuvantRomana.Substring(0, 1).ToUpper())
                .OrderBy(g => g.Key)
                .Select(g => new { Litera = g.Key, Numar = g.Count() });

           chart1.Series.Clear();
            var serie = new Series("Număr traduceri");
            serie.ChartType = SeriesChartType.Column;

            foreach (var elem in grupare)
            {
                serie.Points.AddXY(elem.Litera, elem.Numar);
            }

           chart1.Series.Add(serie);
        }

        private void FormInformatii_Load(object sender, EventArgs e)
        {

        }
    }
}