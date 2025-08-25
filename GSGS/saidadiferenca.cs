using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GSGS
{
    public partial class saidadiferenca : Form
    {

        private string _nfce;
        private string _serie;
        private string _operador;
        private string _datadev;
        private string _dataemissao;
        private string _codproduto;
        private string _descricaoproduto;
        private string _precosistema;
        private string _precoloja;
        private string _valordif;
        private string _motivo;




        public saidadiferenca(string nfe, string serie, string operador, string datadev, string dataemissao, string codproduto, string descricaoproduto, string precosistema, string precoloja, string diferenca, string motivo)
        {
            InitializeComponent();

            _nfce = nfe;
            _serie = serie;
            _operador = operador;
            _datadev = datadev;
            _dataemissao = dataemissao;
            _codproduto = codproduto;
            _descricaoproduto = descricaoproduto;
            _precosistema = precosistema;
            _precoloja = precoloja;
            _valordif = diferenca;
            _motivo = motivo;


        }

        private void saidadiferenca_Load(object sender, EventArgs e)
        {
            this.reportViewer1.RefreshReport();
            reportViewer1.LocalReport.ReportPath = @"Report2.rdlc";

           string VlrPrecoSistema = Convert.ToDecimal(_precosistema)
                      .ToString("N2", new CultureInfo("pt-BR"));

            string VlrPrecoDif = Convert.ToDecimal(_valordif)
                 .ToString("N2", new CultureInfo("pt-BR"));
            string VlrPrecoLoja = Convert.ToDecimal(_precoloja)
                 .ToString("N2", new CultureInfo("pt-BR"));



            ReportParameter[] parametros = new ReportParameter[]
            {

                new ReportParameter("pnfce", _nfce),
                new ReportParameter("pserienfce", _serie),
                new ReportParameter("poperador", _operador),
                new ReportParameter("pdatadev", _datadev),
                new ReportParameter("pdataemissao", _dataemissao),
                new ReportParameter("pcodproduto", _codproduto),
                new ReportParameter("pdescricaoproduto", _descricaoproduto),
                new ReportParameter("pprecosistema", VlrPrecoSistema),
                new ReportParameter("pprecoloja", VlrPrecoLoja),
                new ReportParameter("pvalordif", VlrPrecoDif),
                new ReportParameter("pmotivo", _motivo)



            };
             reportViewer1.LocalReport.SetParameters(parametros);
            reportViewer1.RefreshReport();
        }
    }
}
