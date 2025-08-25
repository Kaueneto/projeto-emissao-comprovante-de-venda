using System;
using System.Drawing;
using System.Windows.Forms;
using System.Globalization;
using static GSGS.Saidaimpressao;
using Microsoft.Reporting.WinForms;

namespace GSGS
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            txtprecoloja.Leave += Txt_Leave;
            txtprecosistema.Leave += Txt_Leave;

            cboxCidade.SelectedIndex = 0; 
            txtNfce.TabIndex = 0;
            txtserie.TabIndex = 1;
            txtoperador.TabIndex = 2;
            pickerDataDev.TabIndex = 3;
            pickerEmissaoCupom.TabIndex = 4;
            txtcodigobarras.TabIndex = 5;
            txtdescricaoproduto.TabIndex = 6;
            txtprecosistema.TabIndex = 7;
            txtprecoloja.TabIndex = 8;
            txtvalordiferenca.TabIndex = 9;
            txtmotivo.TabIndex = 10;
            btemitir.TabIndex = 11;

        }


        private void Txt_Leave(object sender, EventArgs e)
        {
            TextBox txt = sender as TextBox;

            if (decimal.TryParse(txt.Text, out decimal valor))
            {
                // formata como moeda (pt-BR → 1.000,00)
                txt.Text = valor.ToString("N2", new CultureInfo("pt-BR"));
            }
            else
            {
                txt.Text = "0,00"; // se usuário digitar errado
            }

            CalcularDiferenca();
        }

        private void CalcularDiferenca()
        {
            if (decimal.TryParse(txtprecoloja.Text, NumberStyles.Any, new CultureInfo("pt-BR"), out decimal precoLoja) &&
                decimal.TryParse(txtprecosistema.Text, NumberStyles.Any, new CultureInfo("pt-BR"), out decimal precoSistema))
            {
                decimal diferenca = precoLoja - precoSistema;

                // formata resultado como moeda também
                txtvalordiferenca.Text = diferenca.ToString("N2", new CultureInfo("pt-BR"));
            }
        }


        private void BtImprimir_Click(object sender, EventArgs e)
        {


            string CNPJcpfDigitado = txtCNPJcpf.Text.Trim();
            string codcli = txtCodigo.Text.Trim();
            string firma = txtFirma.Text.Trim();
            string nomecliente = txtNome.Text.Trim();
            string unidade = txtUnidade.Text.Trim();
            string FitaCaixa = txtFitacaixa.Text.Trim();
            string NumCaixa = txtNumeroCaixa.Text.Trim();
            string valorcompra = txtValor.Text.Trim();
            string Cidade = cboxCidade.Text.Trim();
            string datacompra = dateDataVenda.Text.Trim();
            string valorExtenso = Utils.NumeroPorExtenso(valorcompra);

            if (string.IsNullOrWhiteSpace(CNPJcpfDigitado) || string.IsNullOrWhiteSpace(codcli))
            {
                MessageBox.Show("CNPJ/CPF do Cliente e Codigo  é obrigatório para emissão do comprovante.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            if (string.IsNullOrWhiteSpace(firma) || string.IsNullOrWhiteSpace(nomecliente))
            {
                MessageBox.Show("Firma e Nome do Cliente são obrigatórios.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (string.IsNullOrWhiteSpace(unidade) || string.IsNullOrWhiteSpace(FitaCaixa) || string.IsNullOrWhiteSpace(NumCaixa))
            {
                MessageBox.Show("Informe: Unidade, fita de caixa e Numero do caixa.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }




            if (decimal.TryParse(valorcompra, out decimal valorDecimal))
            {
                valorExtenso = NumeroPorExtenso(valorDecimal);
            }
            else
            {
                valorExtenso = "Valor inválido";
            }

            MessageBox.Show("Imprimindo Convenio manual, clique em ok", "Informação", MessageBoxButtons.OK, MessageBoxIcon.Information);
    
            Saidaimpressao form = new Saidaimpressao(
                CNPJcpfDigitado,
                codcli,
                firma,
                nomecliente,
                unidade,
                FitaCaixa,
                NumCaixa,
                valorcompra,
                Cidade,        
                datacompra,    
                valorExtenso   

            );
     
            form.ShowDialog();
        }


        private string NumeroPorExtenso(decimal valor)
        {
            // Usa cultura pt-BR para formatar o valor por extenso
            return string.Format(new CultureInfo("pt-BR"), "{0:C}", valor);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void button2_Click(object sender, EventArgs e)

        {
            if (MessageBox.Show("Deseja Fechar aplicação?", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;
            Application.Exit(); 

        }

        private void button1_Click(object sender, EventArgs e)
        {

            string nfe = txtNfce.Text.Trim();
            string serie = txtserie.Text.Trim();
            string operador = txtoperador.Text.Trim();
            string datadev = pickerDataDev.Text.Trim();
            string dataemissao = pickerEmissaoCupom.Text.Trim();
            string codproduto = txtcodigobarras.Text.Trim();
            string descricaoproduto = txtdescricaoproduto.Text.Trim();
            string precosistema = txtprecosistema.Text.Trim();
            string precoloja = txtprecoloja.Text.Trim();
            string diferenca = txtvalordiferenca.Text.Trim();
            string motivo = txtmotivo.Text.Trim();
            

            if (string.IsNullOrWhiteSpace(nfe) || string.IsNullOrWhiteSpace(serie) || string.IsNullOrWhiteSpace(operador))
            {
                MessageBox.Show("NFC-e, Série e Operador são obrigatórios.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (string.IsNullOrWhiteSpace(datadev) || string.IsNullOrWhiteSpace(dataemissao) || string.IsNullOrWhiteSpace(codproduto))
            {
                MessageBox.Show("Data de Devolução, Data de Emissão e Código do Produto são obrigatórios.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (string.IsNullOrWhiteSpace(descricaoproduto) || string.IsNullOrWhiteSpace(precosistema) || string.IsNullOrWhiteSpace(precoloja) || string.IsNullOrWhiteSpace(diferenca))
            {
                MessageBox.Show("Descrição do Produto, Preço Sistema, Preço Loja e Valor de Diferença são obrigatórios.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Imprimindo diferença de preço, clique em ok", "Informação", MessageBoxButtons.OK, MessageBoxIcon.Information);

            saidadiferenca form = new saidadiferenca(
                nfe,
                serie,
                operador,
                datadev,
                dataemissao,
                codproduto,
                descricaoproduto,
                precosistema,
                precoloja,
                diferenca,
                motivo
            );
            form.ShowDialog();




        }

        private void txtprecoloja_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {





            using (Form2 f2 = new Form2())
            {
                if (f2.ShowDialog() == DialogResult.OK)
                {
                    txtprecoloja.Text = f2.PrecoLoja.ToString("F2");
                    txtprecosistema.Text = f2.PrecoSistema.ToString("F2");
                    txtvalordiferenca.Text = f2.ValorDiferenca.ToString("F2");
                }
            }




        }

        private void txtCNPJcpf_Leave(object sender, EventArgs e)
        {


            string valor = txtCNPJcpf.Text.Replace(".", "")
                                   .Replace("-", "")
                                   .Replace("/", "");

            if (valor.Length == 11) // CPF
            {
                txtCNPJcpf.Text = Convert.ToUInt64(valor).ToString(@"000\.000\.000\-00");
            }
            else if (valor.Length == 14) // CNPJ
            {
                txtCNPJcpf.Text = Convert.ToUInt64(valor).ToString(@"00\.000\.000\/0000\-00");
            }
            else
            {
                MessageBox.Show("Formato de CPF/CNPJ inválido!");
            }
        }
    }
}

