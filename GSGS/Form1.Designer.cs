using System;

namespace GSGS
{
    partial class Form1
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.txtCNPJcpf = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtCodigo = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtFirma = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtNome = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtUnidade = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtFitacaixa = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtNumeroCaixa = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtValor = new System.Windows.Forms.TextBox();
            this.cboxCidade = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.dateDataVenda = new System.Windows.Forms.DateTimePicker();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.BtImprimir = new System.Windows.Forms.Button();
            this.label10 = new System.Windows.Forms.Label();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.txtmotivo = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.txtvalordiferenca = new System.Windows.Forms.TextBox();
            this.txtprecosistema = new System.Windows.Forms.TextBox();
            this.txtprecoloja = new System.Windows.Forms.TextBox();
            this.btemitir = new System.Windows.Forms.Button();
            this.label24 = new System.Windows.Forms.Label();
            this.label23 = new System.Windows.Forms.Label();
            this.label22 = new System.Windows.Forms.Label();
            this.label21 = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label18 = new System.Windows.Forms.Label();
            this.txtdescricaoproduto = new System.Windows.Forms.TextBox();
            this.label17 = new System.Windows.Forms.Label();
            this.txtcodigobarras = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.pickerDataDev = new System.Windows.Forms.DateTimePicker();
            this.label16 = new System.Windows.Forms.Label();
            this.pickerEmissaoCupom = new System.Windows.Forms.DateTimePicker();
            this.label15 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.txtoperador = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.txtserie = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.txtNfce = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.button2 = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
             
            this.txtCNPJcpf.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCNPJcpf.Location = new System.Drawing.Point(36, 63);
            this.txtCNPJcpf.Name = "txtCNPJcpf";
            this.txtCNPJcpf.Size = new System.Drawing.Size(181, 20);
            this.txtCNPJcpf.TabIndex = 0;
            this.txtCNPJcpf.Leave += new System.EventHandler(this.txtCNPJcpf_Leave);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(33, 47);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(59, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "CNPJ/CPF";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(244, 47);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(29, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Cód.";
            // 
            // txtCodigo
            // 
            this.txtCodigo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCodigo.Location = new System.Drawing.Point(247, 63);
            this.txtCodigo.Name = "txtCodigo";
            this.txtCodigo.Size = new System.Drawing.Size(121, 20);
            this.txtCodigo.TabIndex = 2;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(33, 96);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(32, 13);
            this.label3.TabIndex = 5;
            this.label3.Text = "Firma";
            // 
            // txtFirma
            // 
            this.txtFirma.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtFirma.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtFirma.Location = new System.Drawing.Point(36, 112);
            this.txtFirma.Name = "txtFirma";
            this.txtFirma.Size = new System.Drawing.Size(517, 20);
            this.txtFirma.TabIndex = 4;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(33, 144);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(35, 13);
            this.label4.TabIndex = 7;
            this.label4.Text = "Nome";
            // 
            // txtNome
            // 
            this.txtNome.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNome.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtNome.Location = new System.Drawing.Point(36, 160);
            this.txtNome.Name = "txtNome";
            this.txtNome.Size = new System.Drawing.Size(517, 20);
            this.txtNome.TabIndex = 6;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(33, 189);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(47, 13);
            this.label5.TabIndex = 9;
            this.label5.Text = "Unidade";
            // 
            // txtUnidade
            // 
            this.txtUnidade.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtUnidade.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtUnidade.Location = new System.Drawing.Point(36, 205);
            this.txtUnidade.Name = "txtUnidade";
            this.txtUnidade.Size = new System.Drawing.Size(89, 20);
            this.txtUnidade.TabIndex = 8;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(143, 189);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(67, 13);
            this.label6.TabIndex = 11;
            this.label6.Text = "Fita de caixa";
            // 
            // txtFitacaixa
            // 
            this.txtFitacaixa.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtFitacaixa.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtFitacaixa.Location = new System.Drawing.Point(146, 205);
            this.txtFitacaixa.Name = "txtFitacaixa";
            this.txtFitacaixa.Size = new System.Drawing.Size(89, 20);
            this.txtFitacaixa.TabIndex = 10;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(244, 189);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(46, 13);
            this.label7.TabIndex = 13;
            this.label7.Text = "Caixa nº";
            // 
            // txtNumeroCaixa
            // 
            this.txtNumeroCaixa.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNumeroCaixa.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtNumeroCaixa.Location = new System.Drawing.Point(247, 205);
            this.txtNumeroCaixa.Name = "txtNumeroCaixa";
            this.txtNumeroCaixa.Size = new System.Drawing.Size(89, 20);
            this.txtNumeroCaixa.TabIndex = 12;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(339, 189);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(31, 13);
            this.label8.TabIndex = 15;
            this.label8.Text = "Valor";
            // 
            // txtValor
            // 
            this.txtValor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtValor.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtValor.Location = new System.Drawing.Point(342, 205);
            this.txtValor.Name = "txtValor";
            this.txtValor.Size = new System.Drawing.Size(111, 20);
            this.txtValor.TabIndex = 14;
            // 
            // cboxCidade
            // 
            this.cboxCidade.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboxCidade.FormattingEnabled = true;
            this.cboxCidade.Items.AddRange(new object[] {
            "Goiânia\t",
            "Aparecida de Goiânia\t",
            "Trindade",
            "Rio verde"});
            this.cboxCidade.Location = new System.Drawing.Point(36, 254);
            this.cboxCidade.Name = "cboxCidade";
            this.cboxCidade.Size = new System.Drawing.Size(121, 21);
            this.cboxCidade.TabIndex = 16;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(33, 238);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(40, 13);
            this.label9.TabIndex = 17;
            this.label9.Text = "Cidade";
            // 
            // dateDataVenda
            // 
            this.dateDataVenda.Location = new System.Drawing.Point(170, 254);
            this.dateDataVenda.Name = "dateDataVenda";
            this.dateDataVenda.Size = new System.Drawing.Size(283, 20);
            this.dateDataVenda.TabIndex = 18;
            this.dateDataVenda.ValueChanged += new System.EventHandler(this.dateDataVenda_ValueChanged);
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Location = new System.Drawing.Point(12, 12);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(619, 358);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.BtImprimir);
            this.tabPage1.Controls.Add(this.label10);
            this.tabPage1.Controls.Add(this.txtCNPJcpf);
            this.tabPage1.Controls.Add(this.dateDataVenda);
            this.tabPage1.Controls.Add(this.label1);
            this.tabPage1.Controls.Add(this.label9);
            this.tabPage1.Controls.Add(this.txtCodigo);
            this.tabPage1.Controls.Add(this.cboxCidade);
            this.tabPage1.Controls.Add(this.label2);
            this.tabPage1.Controls.Add(this.label8);
            this.tabPage1.Controls.Add(this.txtFirma);
            this.tabPage1.Controls.Add(this.txtValor);
            this.tabPage1.Controls.Add(this.label3);
            this.tabPage1.Controls.Add(this.label7);
            this.tabPage1.Controls.Add(this.txtNome);
            this.tabPage1.Controls.Add(this.txtNumeroCaixa);
            this.tabPage1.Controls.Add(this.label4);
            this.tabPage1.Controls.Add(this.label6);
            this.tabPage1.Controls.Add(this.txtUnidade);
            this.tabPage1.Controls.Add(this.txtFitacaixa);
            this.tabPage1.Controls.Add(this.label5);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(611, 332);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Convenio";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // BtImprimir
            // 
            this.BtImprimir.BackgroundImage = global::GSGS.Properties.Resources.iconprint1;
            this.BtImprimir.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.BtImprimir.Location = new System.Drawing.Point(492, 284);
            this.BtImprimir.Name = "BtImprimir";
            this.BtImprimir.Size = new System.Drawing.Size(113, 32);
            this.BtImprimir.TabIndex = 20;
            this.BtImprimir.Text = "Imprimir";
            this.BtImprimir.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.BtImprimir.UseVisualStyleBackColor = true;
            this.BtImprimir.Click += new System.EventHandler(this.BtImprimir_Click);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Liberation Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(167, 15);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(268, 15);
            this.label10.TabIndex = 19;
            this.label10.Text = "Comprovante venda de convênio Manual";
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.txtmotivo);
            this.tabPage2.Controls.Add(this.button1);
            this.tabPage2.Controls.Add(this.txtvalordiferenca);
            this.tabPage2.Controls.Add(this.txtprecosistema);
            this.tabPage2.Controls.Add(this.txtprecoloja);
            this.tabPage2.Controls.Add(this.btemitir);
            this.tabPage2.Controls.Add(this.label24);
            this.tabPage2.Controls.Add(this.label23);
            this.tabPage2.Controls.Add(this.label22);
            this.tabPage2.Controls.Add(this.label21);
            this.tabPage2.Controls.Add(this.label20);
            this.tabPage2.Controls.Add(this.label19);
            this.tabPage2.Controls.Add(this.groupBox2);
            this.tabPage2.Controls.Add(this.groupBox1);
            this.tabPage2.Controls.Add(this.label11);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(611, 332);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Diferença de preço";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // txtmotivo
            // 
            this.txtmotivo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtmotivo.Location = new System.Drawing.Point(40, 262);
            this.txtmotivo.Name = "txtmotivo";
            this.txtmotivo.Size = new System.Drawing.Size(514, 20);
            this.txtmotivo.TabIndex = 4;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(504, 220);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(50, 23);
            this.button1.TabIndex = 3;
            this.button1.Text = "Kg";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // txtvalordiferenca
            // 
            this.txtvalordiferenca.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtvalordiferenca.Location = new System.Drawing.Point(361, 223);
            this.txtvalordiferenca.Name = "txtvalordiferenca";
            this.txtvalordiferenca.Size = new System.Drawing.Size(137, 20);
            this.txtvalordiferenca.TabIndex = 2;
            // 
            // txtprecosistema
            // 
            this.txtprecosistema.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtprecosistema.Location = new System.Drawing.Point(196, 223);
            this.txtprecosistema.Name = "txtprecosistema";
            this.txtprecosistema.Size = new System.Drawing.Size(137, 20);
            this.txtprecosistema.TabIndex = 1;
            // 
            // txtprecoloja
            // 
            this.txtprecoloja.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtprecoloja.Location = new System.Drawing.Point(40, 223);
            this.txtprecoloja.Name = "txtprecoloja";
            this.txtprecoloja.Size = new System.Drawing.Size(137, 20);
            this.txtprecoloja.TabIndex = 8;
            this.txtprecoloja.TextChanged += new System.EventHandler(this.txtprecoloja_TextChanged);
            // 
            // btemitir
            // 
            this.btemitir.BackgroundImage = global::GSGS.Properties.Resources.iconprint1;
            this.btemitir.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btemitir.Location = new System.Drawing.Point(492, 288);
            this.btemitir.Name = "btemitir";
            this.btemitir.Size = new System.Drawing.Size(113, 32);
            this.btemitir.TabIndex = 5;
            this.btemitir.Text = "Imprimir";
            this.btemitir.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btemitir.UseVisualStyleBackColor = true;
            this.btemitir.Click += new System.EventHandler(this.button1_Click);
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Location = new System.Drawing.Point(37, 246);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(101, 13);
            this.label24.TabIndex = 30;
            this.label24.Text = "Motivo da diferença";
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Location = new System.Drawing.Point(339, 225);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(13, 13);
            this.label23.TabIndex = 28;
            this.label23.Text = "=";
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Location = new System.Drawing.Point(180, 225);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(10, 13);
            this.label22.TabIndex = 0;
            this.label22.Text = "-";
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Location = new System.Drawing.Point(358, 207);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(93, 13);
            this.label21.TabIndex = 26;
            this.label21.Text = "Valor da diferença";
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Location = new System.Drawing.Point(193, 207);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(90, 13);
            this.label20.TabIndex = 24;
            this.label20.Text = "Preço na Sistema";
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Location = new System.Drawing.Point(37, 207);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(69, 13);
            this.label19.TabIndex = 15;
            this.label19.Text = "Preço na loja";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.label18);
            this.groupBox2.Controls.Add(this.txtdescricaoproduto);
            this.groupBox2.Controls.Add(this.label17);
            this.groupBox2.Controls.Add(this.txtcodigobarras);
            this.groupBox2.Location = new System.Drawing.Point(20, 117);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(559, 87);
            this.groupBox2.TabIndex = 5;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Dados do produto";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Location = new System.Drawing.Point(163, 29);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(109, 13);
            this.label18.TabIndex = 13;
            this.label18.Text = "Descrição do produto";
            // 
            // txtdescricaoproduto
            // 
            this.txtdescricaoproduto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtdescricaoproduto.Location = new System.Drawing.Point(166, 45);
            this.txtdescricaoproduto.Name = "txtdescricaoproduto";
            this.txtdescricaoproduto.Size = new System.Drawing.Size(368, 20);
            this.txtdescricaoproduto.TabIndex = 2;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(17, 29);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(94, 13);
            this.label17.TabIndex = 11;
            this.label17.Text = "Código do produto";
            // 
            // txtcodigobarras
            // 
            this.txtcodigobarras.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtcodigobarras.Location = new System.Drawing.Point(20, 45);
            this.txtcodigobarras.Name = "txtcodigobarras";
            this.txtcodigobarras.Size = new System.Drawing.Size(137, 20);
            this.txtcodigobarras.TabIndex = 1;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.pickerDataDev);
            this.groupBox1.Controls.Add(this.label16);
            this.groupBox1.Controls.Add(this.pickerEmissaoCupom);
            this.groupBox1.Controls.Add(this.label15);
            this.groupBox1.Controls.Add(this.label14);
            this.groupBox1.Controls.Add(this.txtoperador);
            this.groupBox1.Controls.Add(this.label13);
            this.groupBox1.Controls.Add(this.txtserie);
            this.groupBox1.Controls.Add(this.label12);
            this.groupBox1.Controls.Add(this.txtNfce);
            this.groupBox1.Location = new System.Drawing.Point(20, 34);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(559, 76);
            this.groupBox1.TabIndex = 21;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Dados do cupom";
            // 
            // pickerDataDev
            // 
            this.pickerDataDev.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.pickerDataDev.Location = new System.Drawing.Point(312, 36);
            this.pickerDataDev.Name = "pickerDataDev";
            this.pickerDataDev.Size = new System.Drawing.Size(99, 20);
            this.pickerDataDev.TabIndex = 4;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(309, 20);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(85, 13);
            this.label16.TabIndex = 8;
            this.label16.Text = "Data Devolução";
            // 
            // pickerEmissaoCupom
            // 
            this.pickerEmissaoCupom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.pickerEmissaoCupom.Location = new System.Drawing.Point(207, 36);
            this.pickerEmissaoCupom.Name = "pickerEmissaoCupom";
            this.pickerEmissaoCupom.Size = new System.Drawing.Size(99, 20);
            this.pickerEmissaoCupom.TabIndex = 3;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(417, 20);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(51, 13);
            this.label15.TabIndex = 6;
            this.label15.Text = "Operador";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(204, 20);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(106, 13);
            this.label14.TabIndex = 5;
            this.label14.Text = "Data emissão cupom";
            // 
            // txtoperador
            // 
            this.txtoperador.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtoperador.Location = new System.Drawing.Point(420, 36);
            this.txtoperador.Name = "txtoperador";
            this.txtoperador.Size = new System.Drawing.Size(75, 20);
            this.txtoperador.TabIndex = 5;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(126, 20);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(31, 13);
            this.label13.TabIndex = 3;
            this.label13.Text = "Série";
            // 
            // txtserie
            // 
            this.txtserie.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtserie.Location = new System.Drawing.Point(129, 36);
            this.txtserie.Name = "txtserie";
            this.txtserie.Size = new System.Drawing.Size(63, 20);
            this.txtserie.TabIndex = 2;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(17, 20);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(59, 13);
            this.label12.TabIndex = 1;
            this.label12.Text = "Núm.NFCe";
            // 
            // txtNfce
            // 
            this.txtNfce.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNfce.Location = new System.Drawing.Point(20, 36);
            this.txtNfce.Name = "txtNfce";
            this.txtNfce.Size = new System.Drawing.Size(100, 20);
            this.txtNfce.TabIndex = 1;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Liberation Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(247, 16);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(128, 15);
            this.label11.TabIndex = 20;
            this.label11.Text = "Diferença de preço";
            this.label11.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(16, 376);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 23);
            this.button2.TabIndex = 1;
            this.button2.Text = "Fechar";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(684, 411);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.tabControl1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Emitir diferença de preço/Convenio";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }
            
    

        private void dateDataVenda_ValueChanged(object sender, EventArgs e)
        {
            //throw new NotImplementedException();
        }

        #endregion

        private System.Windows.Forms.TextBox txtCNPJcpf;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtCodigo;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtFirma;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtNome;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtUnidade;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtFitacaixa;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtNumeroCaixa;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtValor;
        private System.Windows.Forms.ComboBox cboxCidade;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.DateTimePicker dateDataVenda;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Button BtImprimir;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox txtoperador;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox txtserie;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtNfce;
        private System.Windows.Forms.DateTimePicker pickerDataDev;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.DateTimePicker pickerEmissaoCupom;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.TextBox txtmotivo;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.TextBox txtvalordiferenca;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.TextBox txtprecosistema;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.TextBox txtprecoloja;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.TextBox txtdescricaoproduto;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.TextBox txtcodigobarras;
        private System.Windows.Forms.Button btemitir;
        private System.Windows.Forms.Button button1;
    }
}

