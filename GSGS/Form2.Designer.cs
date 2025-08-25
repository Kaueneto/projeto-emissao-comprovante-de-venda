namespace GSGS
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form2));
            this.label11 = new System.Windows.Forms.Label();
            this.label23 = new System.Windows.Forms.Label();
            this.label21 = new System.Windows.Forms.Label();
            this.txtloja = new System.Windows.Forms.TextBox();
            this.label20 = new System.Windows.Forms.Label();
            this.txtkg = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtsis = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtdif = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.btconfirmar = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Liberation Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(114, 9);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(222, 15);
            this.label11.TabIndex = 21;
            this.label11.Text = "Diferença de preço - Cálculo peso";
            this.label11.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.label11.Click += new System.EventHandler(this.label11_Click);
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Location = new System.Drawing.Point(82, 89);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(0, 13);
            this.label23.TabIndex = 33;
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Location = new System.Drawing.Point(118, 16);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(71, 13);
            this.label21.TabIndex = 32;
            this.label21.Text = "Preço loja R$";
            // 
            // txtloja
            // 
            this.txtloja.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtloja.Location = new System.Drawing.Point(121, 32);
            this.txtloja.Name = "txtloja";
            this.txtloja.Size = new System.Drawing.Size(99, 20);
            this.txtloja.TabIndex = 31;
            this.txtloja.TextChanged += new System.EventHandler(this.txtloja_TextChanged);
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Location = new System.Drawing.Point(6, 16);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(31, 13);
            this.label20.TabIndex = 30;
            this.label20.Text = "Peso";
            // 
            // txtkg
            // 
            this.txtkg.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtkg.Location = new System.Drawing.Point(9, 32);
            this.txtkg.Name = "txtkg";
            this.txtkg.Size = new System.Drawing.Size(93, 20);
            this.txtkg.TabIndex = 29;
            this.txtkg.TextChanged += new System.EventHandler(this.txtkg_TextChanged);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.txtdif);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.txtsis);
            this.groupBox1.Controls.Add(this.label21);
            this.groupBox1.Controls.Add(this.label23);
            this.groupBox1.Controls.Add(this.txtkg);
            this.groupBox1.Controls.Add(this.label20);
            this.groupBox1.Controls.Add(this.txtloja);
            this.groupBox1.Location = new System.Drawing.Point(12, 27);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(450, 74);
            this.groupBox1.TabIndex = 34;
            this.groupBox1.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(232, 16);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(92, 13);
            this.label1.TabIndex = 35;
            this.label1.Text = "Preço Sistema R$";
            // 
            // txtsis
            // 
            this.txtsis.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtsis.Location = new System.Drawing.Point(235, 32);
            this.txtsis.Name = "txtsis";
            this.txtsis.Size = new System.Drawing.Size(93, 20);
            this.txtsis.TabIndex = 34;
            this.txtsis.TextChanged += new System.EventHandler(this.txtsis_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(344, 16);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(53, 13);
            this.label2.TabIndex = 37;
            this.label2.Text = "Diferença";
            // 
            // txtdif
            // 
            this.txtdif.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtdif.Location = new System.Drawing.Point(347, 32);
            this.txtdif.Name = "txtdif";
            this.txtdif.Size = new System.Drawing.Size(93, 20);
            this.txtdif.TabIndex = 36;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(103, 34);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(12, 13);
            this.label3.TabIndex = 38;
            this.label3.Text = "x";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(220, 34);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(10, 13);
            this.label4.TabIndex = 39;
            this.label4.Text = "-";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(329, 34);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(13, 13);
            this.label5.TabIndex = 40;
            this.label5.Text = "=";
            // 
            // btconfirmar
            // 
            this.btconfirmar.Location = new System.Drawing.Point(187, 107);
            this.btconfirmar.Name = "btconfirmar";
            this.btconfirmar.Size = new System.Drawing.Size(88, 24);
            this.btconfirmar.TabIndex = 35;
            this.btconfirmar.Text = "Confirmar";
            this.btconfirmar.UseVisualStyleBackColor = true;
            this.btconfirmar.Click += new System.EventHandler(this.btconfirmar_Click);
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(476, 151);
            this.Controls.Add(this.btconfirmar);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label11);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form2";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.TextBox txtloja;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.TextBox txtkg;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtdif;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtsis;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btconfirmar;
    }
}