using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GSGS
{
    public partial class Form2 : Form
    {
    
        private void txtkg_TextChanged(object sender, EventArgs e) => calculardif();
        private void txtloja_TextChanged(object sender, EventArgs e) => calculardif();
        private void txtsis_TextChanged(object sender, EventArgs e) => calculardif();


        public Form2()
        {
            InitializeComponent();
        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        public decimal PrecoLoja { get; set; }
        public decimal PrecoSistema { get; set; }
        public decimal ValorDiferenca { get; set; }
        private void btconfirmar_Click(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtloja.Text, out decimal loja) &&
                decimal.TryParse(txtsis.Text, out decimal sis) &&
                decimal.TryParse(txtdif.Text, out decimal dif))
            {
                PrecoLoja = loja;
                PrecoSistema = sis;
                ValorDiferenca = dif;

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void calculardif()
        {
            try
            {
                if (decimal.TryParse(txtkg.Text.Replace(",", "."), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out decimal kg) &&
                decimal.TryParse(txtloja.Text.Replace(",", "."), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out decimal precoLoja) &&
                decimal.TryParse(txtsis.Text.Replace(",", "."), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out decimal precoSis))
                {
                    decimal totalLoja = kg * precoLoja;
                    decimal totalSis = kg * precoSis;
                    decimal diferenca = totalLoja - totalSis;

                    txtdif.Text = diferenca.ToString("F2");

             
                    PrecoLoja = totalLoja;
                    PrecoSistema = totalSis;
                    ValorDiferenca = diferenca;
                }

                else
                {
                    txtdif.Clear();
                }
            }
            catch
            {
                txtdif.Clear();
            }
        }

    
    }
}
