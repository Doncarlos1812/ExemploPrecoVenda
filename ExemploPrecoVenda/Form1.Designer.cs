namespace ExemploPrecoVenda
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
            this.components = new System.ComponentModel.Container();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.CAD_Descricao = new System.Windows.Forms.TextBox();
            this.CAD_EscolhaProd = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.tabPageAlerta = new System.Windows.Forms.TabPage();
            this.label4 = new System.Windows.Forms.Label();
            this.CAD_Categorias = new System.Windows.Forms.ComboBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.protuto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ENTRADA = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.custo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.VD_Descricao = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.VD_EscolhaProd = new System.Windows.Forms.ComboBox();
            this.DV_PrecoMedio = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.VD_PercoEntrada = new System.Windows.Forms.TextBox();
            this.CAD_Porcentagem = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.VD_PrecoVendaCalculo = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.VD_PrecoFinal = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.VD_Porcentagem = new System.Windows.Forms.TextBox();
            this.VD_RichAlerta = new System.Windows.Forms.RichTextBox();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.lb_info1 = new System.Windows.Forms.Label();
            this.lb_info2 = new System.Windows.Forms.Label();
            this.lb_info3 = new System.Windows.Forms.Label();
            this.lb_InfoBroq = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.DV_Grupo = new System.Windows.Forms.ComboBox();
            this.label12 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.VD_PorcentualGrupo = new System.Windows.Forms.TextBox();
            this.lb_Info4 = new System.Windows.Forms.Label();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.tabPageAlerta.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPageAlerta);
            this.tabControl1.Location = new System.Drawing.Point(12, 12);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(607, 243);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.label8);
            this.tabPage1.Controls.Add(this.CAD_Porcentagem);
            this.tabPage1.Controls.Add(this.CAD_Categorias);
            this.tabPage1.Controls.Add(this.label4);
            this.tabPage1.Controls.Add(this.label2);
            this.tabPage1.Controls.Add(this.label1);
            this.tabPage1.Controls.Add(this.CAD_EscolhaProd);
            this.tabPage1.Controls.Add(this.CAD_Descricao);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(599, 207);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Cad. Produto";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.groupBox1);
            this.tabPage2.Controls.Add(this.lb_info3);
            this.tabPage2.Controls.Add(this.lb_info2);
            this.tabPage2.Controls.Add(this.lb_info1);
            this.tabPage2.Controls.Add(this.label11);
            this.tabPage2.Controls.Add(this.VD_Porcentagem);
            this.tabPage2.Controls.Add(this.label10);
            this.tabPage2.Controls.Add(this.VD_PrecoFinal);
            this.tabPage2.Controls.Add(this.label9);
            this.tabPage2.Controls.Add(this.VD_PrecoVendaCalculo);
            this.tabPage2.Controls.Add(this.label7);
            this.tabPage2.Controls.Add(this.VD_PercoEntrada);
            this.tabPage2.Controls.Add(this.label6);
            this.tabPage2.Controls.Add(this.DV_PrecoMedio);
            this.tabPage2.Controls.Add(this.label5);
            this.tabPage2.Controls.Add(this.VD_EscolhaProd);
            this.tabPage2.Controls.Add(this.label3);
            this.tabPage2.Controls.Add(this.VD_Descricao);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(599, 217);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Atualiza Preço";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // CAD_Descricao
            // 
            this.CAD_Descricao.Location = new System.Drawing.Point(14, 104);
            this.CAD_Descricao.Name = "CAD_Descricao";
            this.CAD_Descricao.Size = new System.Drawing.Size(391, 20);
            this.CAD_Descricao.TabIndex = 0;
            // 
            // CAD_EscolhaProd
            // 
            this.CAD_EscolhaProd.FormattingEnabled = true;
            this.CAD_EscolhaProd.Location = new System.Drawing.Point(14, 36);
            this.CAD_EscolhaProd.Name = "CAD_EscolhaProd";
            this.CAD_EscolhaProd.Size = new System.Drawing.Size(135, 21);
            this.CAD_EscolhaProd.TabIndex = 1;
            this.CAD_EscolhaProd.SelectedIndexChanged += new System.EventHandler(this.CAD_EscolhaProd_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(14, 17);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(105, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Selecionar Produtos:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(14, 88);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(58, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Descrição:";
            // 
            // tabPageAlerta
            // 
            this.tabPageAlerta.Controls.Add(this.lb_InfoBroq);
            this.tabPageAlerta.Controls.Add(this.VD_RichAlerta);
            this.tabPageAlerta.Location = new System.Drawing.Point(4, 22);
            this.tabPageAlerta.Name = "tabPageAlerta";
            this.tabPageAlerta.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageAlerta.Size = new System.Drawing.Size(599, 207);
            this.tabPageAlerta.TabIndex = 2;
            this.tabPageAlerta.Text = "Alertas de Variação de Custo";
            this.tabPageAlerta.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(258, 61);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(55, 13);
            this.label4.TabIndex = 5;
            this.label4.Text = "Categoria:";
            // 
            // CAD_Categorias
            // 
            this.CAD_Categorias.FormattingEnabled = true;
            this.CAD_Categorias.Location = new System.Drawing.Point(261, 77);
            this.CAD_Categorias.Name = "CAD_Categorias";
            this.CAD_Categorias.Size = new System.Drawing.Size(135, 21);
            this.CAD_Categorias.TabIndex = 6;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.protuto,
            this.ENTRADA,
            this.custo});
            this.dataGridView1.Location = new System.Drawing.Point(108, 261);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.Size = new System.Drawing.Size(413, 124);
            this.dataGridView1.TabIndex = 7;
            // 
            // protuto
            // 
            this.protuto.HeaderText = "PRODUTO";
            this.protuto.Name = "protuto";
            this.protuto.ReadOnly = true;
            this.protuto.Width = 210;
            // 
            // ENTRADA
            // 
            this.ENTRADA.HeaderText = "ENTRADA";
            this.ENTRADA.Name = "ENTRADA";
            this.ENTRADA.ReadOnly = true;
            // 
            // custo
            // 
            this.custo.HeaderText = "CUSTO";
            this.custo.Name = "custo";
            this.custo.ReadOnly = true;
            // 
            // VD_Descricao
            // 
            this.VD_Descricao.Location = new System.Drawing.Point(10, 78);
            this.VD_Descricao.Name = "VD_Descricao";
            this.VD_Descricao.Size = new System.Drawing.Size(318, 20);
            this.VD_Descricao.TabIndex = 0;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(11, 59);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(72, 13);
            this.label3.TabIndex = 1;
            this.label3.Text = "DESCRIÇÃO:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(10, 5);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(105, 13);
            this.label5.TabIndex = 4;
            this.label5.Text = "Selecionar Produtos:";
            // 
            // VD_EscolhaProd
            // 
            this.VD_EscolhaProd.FormattingEnabled = true;
            this.VD_EscolhaProd.Location = new System.Drawing.Point(10, 24);
            this.VD_EscolhaProd.Name = "VD_EscolhaProd";
            this.VD_EscolhaProd.Size = new System.Drawing.Size(135, 21);
            this.VD_EscolhaProd.TabIndex = 3;
            this.VD_EscolhaProd.SelectedIndexChanged += new System.EventHandler(this.VD_EscolhaProd_SelectedIndexChanged);
            // 
            // DV_PrecoMedio
            // 
            this.DV_PrecoMedio.Location = new System.Drawing.Point(353, 78);
            this.DV_PrecoMedio.Name = "DV_PrecoMedio";
            this.DV_PrecoMedio.Size = new System.Drawing.Size(100, 20);
            this.DV_PrecoMedio.TabIndex = 5;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(350, 62);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(85, 13);
            this.label6.TabIndex = 6;
            this.label6.Text = "PREÇO MEDIO:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(456, 62);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(140, 13);
            this.label7.TabIndex = 8;
            this.label7.Text = "PREÇO ENTRADA ATUAL:";
            // 
            // VD_PercoEntrada
            // 
            this.VD_PercoEntrada.Location = new System.Drawing.Point(459, 78);
            this.VD_PercoEntrada.Name = "VD_PercoEntrada";
            this.VD_PercoEntrada.Size = new System.Drawing.Size(117, 20);
            this.VD_PercoEntrada.TabIndex = 7;
            // 
            // CAD_Porcentagem
            // 
            this.CAD_Porcentagem.Location = new System.Drawing.Point(128, 77);
            this.CAD_Porcentagem.Name = "CAD_Porcentagem";
            this.CAD_Porcentagem.Size = new System.Drawing.Size(112, 20);
            this.CAD_Porcentagem.TabIndex = 8;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(125, 61);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(120, 13);
            this.label8.TabIndex = 9;
            this.label8.Text = "Percentual de Lucro (%)";
            // 
            // VD_PrecoVendaCalculo
            // 
            this.VD_PrecoVendaCalculo.Location = new System.Drawing.Point(237, 130);
            this.VD_PrecoVendaCalculo.Name = "VD_PrecoVendaCalculo";
            this.VD_PrecoVendaCalculo.Size = new System.Drawing.Size(117, 20);
            this.VD_PrecoVendaCalculo.TabIndex = 9;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(168, 114);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(241, 13);
            this.label9.TabIndex = 10;
            this.label9.Text = "Preço de Venda Calculado(com markup aplicado)";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.Brown;
            this.label10.Location = new System.Drawing.Point(242, 167);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(129, 13);
            this.label10.TabIndex = 12;
            this.label10.Text = "Preço de Venda Final";
            // 
            // VD_PrecoFinal
            // 
            this.VD_PrecoFinal.Location = new System.Drawing.Point(245, 183);
            this.VD_PrecoFinal.Name = "VD_PrecoFinal";
            this.VD_PrecoFinal.Size = new System.Drawing.Size(117, 20);
            this.VD_PrecoFinal.TabIndex = 11;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label11.Location = new System.Drawing.Point(11, 114);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(143, 13);
            this.label11.TabIndex = 14;
            this.label11.Text = "Percentual de Lucro (%)";
            // 
            // VD_Porcentagem
            // 
            this.VD_Porcentagem.Location = new System.Drawing.Point(33, 130);
            this.VD_Porcentagem.Name = "VD_Porcentagem";
            this.VD_Porcentagem.Size = new System.Drawing.Size(112, 20);
            this.VD_Porcentagem.TabIndex = 13;
            this.VD_Porcentagem.TextChanged += new System.EventHandler(this.VD_Porcentagem_TextChanged);
            // 
            // VD_RichAlerta
            // 
            this.VD_RichAlerta.Location = new System.Drawing.Point(16, 36);
            this.VD_RichAlerta.Name = "VD_RichAlerta";
            this.VD_RichAlerta.Size = new System.Drawing.Size(561, 132);
            this.VD_RichAlerta.TabIndex = 0;
            this.VD_RichAlerta.Text = "";
            // 
            // lb_info1
            // 
            this.lb_info1.AutoSize = true;
            this.lb_info1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_info1.Location = new System.Drawing.Point(151, 131);
            this.lb_info1.Name = "lb_info1";
            this.lb_info1.Size = new System.Drawing.Size(15, 16);
            this.lb_info1.TabIndex = 15;
            this.lb_info1.Text = "?";
            // 
            // lb_info2
            // 
            this.lb_info2.AutoSize = true;
            this.lb_info2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_info2.Location = new System.Drawing.Point(360, 131);
            this.lb_info2.Name = "lb_info2";
            this.lb_info2.Size = new System.Drawing.Size(15, 16);
            this.lb_info2.TabIndex = 16;
            this.lb_info2.Text = "?";
            // 
            // lb_info3
            // 
            this.lb_info3.AutoSize = true;
            this.lb_info3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_info3.Location = new System.Drawing.Point(368, 183);
            this.lb_info3.Name = "lb_info3";
            this.lb_info3.Size = new System.Drawing.Size(15, 16);
            this.lb_info3.TabIndex = 17;
            this.lb_info3.Text = "?";
            // 
            // lb_InfoBroq
            // 
            this.lb_InfoBroq.AutoSize = true;
            this.lb_InfoBroq.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_InfoBroq.Location = new System.Drawing.Point(24, 9);
            this.lb_InfoBroq.Name = "lb_InfoBroq";
            this.lb_InfoBroq.Size = new System.Drawing.Size(21, 24);
            this.lb_InfoBroq.TabIndex = 17;
            this.lb_InfoBroq.Text = "?";
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.Transparent;
            this.groupBox1.Controls.Add(this.lb_Info4);
            this.groupBox1.Controls.Add(this.label13);
            this.groupBox1.Controls.Add(this.DV_Grupo);
            this.groupBox1.Controls.Add(this.VD_PorcentualGrupo);
            this.groupBox1.Controls.Add(this.label12);
            this.groupBox1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.groupBox1.Location = new System.Drawing.Point(415, 104);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(178, 107);
            this.groupBox1.TabIndex = 8;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Atual. Por Grupo";
            // 
            // DV_Grupo
            // 
            this.DV_Grupo.FormattingEnabled = true;
            this.DV_Grupo.Location = new System.Drawing.Point(6, 36);
            this.DV_Grupo.Name = "DV_Grupo";
            this.DV_Grupo.Size = new System.Drawing.Size(135, 21);
            this.DV_Grupo.TabIndex = 8;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(3, 20);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(55, 13);
            this.label12.TabIndex = 7;
            this.label12.Text = "Categoria:";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(3, 61);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(120, 13);
            this.label13.TabIndex = 19;
            this.label13.Text = "Percentual de Lucro (%)";
            // 
            // VD_PorcentualGrupo
            // 
            this.VD_PorcentualGrupo.Location = new System.Drawing.Point(6, 77);
            this.VD_PorcentualGrupo.Name = "VD_PorcentualGrupo";
            this.VD_PorcentualGrupo.Size = new System.Drawing.Size(112, 20);
            this.VD_PorcentualGrupo.TabIndex = 18;
            this.VD_PorcentualGrupo.TextChanged += new System.EventHandler(this.VD_PorcentualGrupo_TextChanged);
            // 
            // lb_Info4
            // 
            this.lb_Info4.AutoSize = true;
            this.lb_Info4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_Info4.Location = new System.Drawing.Point(146, 10);
            this.lb_Info4.Name = "lb_Info4";
            this.lb_Info4.Size = new System.Drawing.Size(15, 16);
            this.lb_Info4.TabIndex = 20;
            this.lb_Info4.Text = "?";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(631, 393);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.dataGridView1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.tabPageAlerta.ResumeLayout(false);
            this.tabPageAlerta.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox CAD_EscolhaProd;
        private System.Windows.Forms.TextBox CAD_Descricao;
        private System.Windows.Forms.ComboBox CAD_Categorias;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TabPage tabPageAlerta;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn protuto;
        private System.Windows.Forms.DataGridViewTextBoxColumn ENTRADA;
        private System.Windows.Forms.DataGridViewTextBoxColumn custo;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox VD_EscolhaProd;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox VD_Descricao;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox CAD_Porcentagem;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox VD_PrecoFinal;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox VD_PrecoVendaCalculo;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox VD_PercoEntrada;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox DV_PrecoMedio;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox VD_Porcentagem;
        protected System.Windows.Forms.RichTextBox VD_RichAlerta;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.Label lb_info3;
        private System.Windows.Forms.Label lb_info2;
        private System.Windows.Forms.Label lb_info1;
        private System.Windows.Forms.Label lb_InfoBroq;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.ComboBox DV_Grupo;
        private System.Windows.Forms.TextBox VD_PorcentualGrupo;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label lb_Info4;
    }
}

