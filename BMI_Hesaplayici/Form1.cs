using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BMI_Hesaplayici
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnHesapla_Click(object sender, EventArgs e)
        {
            try
            {
                double boy = double.Parse(txtBoy.Text.Replace(',', '.'));
                double kilo = double.Parse(txtKilo.Text.Replace(',', '.'));
                boy = boy / 100;
                double bmi = kilo / (boy * boy);
                string durum;

                if (bmi < 18.5)
                    durum = "Zayıf";
                else if (bmi < 25)
                    durum = "Normal kiloda";
                else if (bmi < 30)
                    durum = "Fazla kilolu";
                else
                    durum = "Obez";

                lblSonuc.Text = $"Sonuç: {bmi:F2} – {durum}";
            }
            catch
            {
                MessageBox.Show("Lütfen boy ve kilo değerlerini doğru formatta girin.");
            }
        }
    }
}
