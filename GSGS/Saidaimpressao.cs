using System;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using System.Globalization;

namespace GSGS
{
    public partial class Saidaimpressao : Form
    {

       

        private string _cnpj;
        private string _codcli;
        private string _firma;
        private string _nomecli;
        private string _uni;
        private string _FitaCaixa;
           private string _numcaixa;
             private string _valorCompra;
            private string _Cidade;
        private string _datacompra;
        private string _valorExtenso;
    
     
        ///11
        public Saidaimpressao(string cnpj, string Codcliente, string firma, string nomecli, string unidade, string FitaCaixa, string NumCaixa, string valorcompra, string Cidade, string datacompra, string valorExtenso )
        {


            InitializeComponent();
     

            _cnpj = cnpj;
            _codcli = Codcliente;
            _firma = firma;
            _nomecli = nomecli;
            _uni = unidade;
            _FitaCaixa = FitaCaixa;
            _valorCompra = valorcompra;
            _Cidade = Cidade;
            _datacompra = datacompra; 
            _valorExtenso = valorExtenso; 
            _numcaixa = NumCaixa;

            // Gera automaticamente o valor por extenso
            if (decimal.TryParse(valorcompra, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal valor))
               // _valorExtenso = NumeroPorExtenso(valor);
                _valorExtenso = Utils.NumeroPorExtenso(valorcompra);
            else
                _valorExtenso = "Valor inválido";

        }

        private void Saidaimpressao_Load(object sender, EventArgs e)
        {
            reportViewer1.LocalReport.ReportPath = @"Report1.rdlc";

            string valorFormatado = Convert.ToDecimal(_valorCompra)
                       .ToString("N2", new CultureInfo("pt-BR"));


            ReportParameter[] parametros = new ReportParameter[]
            {

                new ReportParameter("pValorExtenso", _valorExtenso),
                new ReportParameter("pcidade", _Cidade),
                new ReportParameter("pdatacompra", _datacompra),

                new ReportParameter("pCNPJcpf", _cnpj),
                new ReportParameter("pCodCli", _codcli),
                new ReportParameter("pfirma", _firma),
                new ReportParameter("pnomecli", _nomecli),
                new ReportParameter("pUnidade", _uni),
                new ReportParameter("pFitacaixa", _FitaCaixa),
                new ReportParameter("pCaixaNum", _numcaixa),
                new ReportParameter("pvalorcompra", valorFormatado)
      
            };

            reportViewer1.LocalReport.SetParameters(parametros);
            reportViewer1.RefreshReport();
        }

        private void reportViewer1_Load(object sender, EventArgs e)
        {
        }

        // Função para converter número em valor monetário por extenso
        public static class Utils
        {
            public static string NumeroPorExtenso(string valorStr)
            {
                if (!decimal.TryParse(valorStr, NumberStyles.Number, new CultureInfo("pt-BR"), out decimal valor))
                    return "Valor inválido";

                if (valor == 0) return "zero real";

                long reais = (long)Math.Floor(valor);
                int centavos = (int)Math.Round((valor - reais) * 100);

                string extensoReais = new Humanizer.Localisation.NumberToWordsNumberConverter(new CultureInfo("pt-BR"))
                    .Convert(reais) + (reais == 1 ? " real" : " reais");

                string extensoCentavos = "";
                if (centavos > 0)
                {
                    extensoCentavos = " e " + new Humanizer.Localisation.NumberToWordsNumberConverter(new CultureInfo("pt-BR"))
                        .Convert(centavos) + (centavos == 1 ? " centavo" : " centavos");
                }

                return extensoReais + extensoCentavos;
            }
        }



    }
}
