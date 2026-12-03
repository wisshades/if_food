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

namespace IF_FOOD
{
    public partial class w_pagamento : Form
    {
        public decimal ValorTotalRecebido { get; set; }
        public w_pagamento()
        {
            InitializeComponent();
        }

        private void w_pagamento_Load(object sender, EventArgs e)
        {
            ConfigurarTelaSimples();
        }
        private void ConfigurarTelaSimples()
        {
            
            flowLayoutPanel1.Controls.Clear();
            flowLayoutPanel1.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanel1.WrapContents = false;
            flowLayoutPanel1.Padding = new Padding(20);

            Label lblTitulo = new Label();
            lblTitulo.Text = "Pagamento do Pedido";
            lblTitulo.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(55, 18, 65);
            lblTitulo.Width = 400;
            lblTitulo.Height = 40;
            flowLayoutPanel1.Controls.Add(lblTitulo);

            
            Label lblValor = new Label();
            lblValor.Text = "Total a pagar: " + ValorTotalRecebido.ToString("C2", new CultureInfo("pt-BR"));
            lblValor.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblValor.ForeColor = Color.DarkGreen;
            lblValor.Width = 400;
            lblValor.Height = 35;
            flowLayoutPanel1.Controls.Add(lblValor);

            
            Label lblInstrucao = new Label();
            lblInstrucao.Text = "Selecione a forma de pagamento:";
            lblInstrucao.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lblInstrucao.Width = 400;
            lblInstrucao.Height = 25;
            flowLayoutPanel1.Controls.Add(lblInstrucao);

            ComboBox cmbFormaPagamento = new ComboBox();
            cmbFormaPagamento.Name = "cmbFormaPagamento";
            cmbFormaPagamento.Font = new Font("Segoe UI", 10.5F);
            cmbFormaPagamento.Width = 350;
            cmbFormaPagamento.Height = 30;
            cmbFormaPagamento.DropDownStyle = ComboBoxStyle.DropDownList;

            
            cmbFormaPagamento.Items.Add("Cartão de Crédito");
            cmbFormaPagamento.Items.Add("Cartão de Débito");
            cmbFormaPagamento.Items.Add("PIX");
            cmbFormaPagamento.Items.Add("Dinheiro");
            cmbFormaPagamento.SelectedIndex = 0;
            flowLayoutPanel1.Controls.Add(cmbFormaPagamento);

            
            Label lblEspaco = new Label();
            lblEspaco.Width = 400;
            lblEspaco.Height = 20;
            flowLayoutPanel1.Controls.Add(lblEspaco);

            
            Button btnConfirmar = new Button();
            btnConfirmar.Text = "Confirmar Pagamento";
            btnConfirmar.Width = 350;
            btnConfirmar.Height = 45;
            btnConfirmar.BackColor = Color.FromArgb(65, 35, 78);
            btnConfirmar.ForeColor = Color.White;
            btnConfirmar.FlatStyle = FlatStyle.Flat;
            btnConfirmar.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnConfirmar.Cursor = Cursors.Hand;

            btnConfirmar.Click += (s, ev) =>
            {
                
                MessageBox.Show("Pagamento realizado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            };

            flowLayoutPanel1.Controls.Add(btnConfirmar);

            
            Button btnCancelar = new Button();
            btnCancelar.Text = "Cancelar";
            btnCancelar.Width = 350;
            btnCancelar.Height = 40;
            btnCancelar.BackColor = Color.FromArgb(220, 220, 220);
            btnCancelar.ForeColor = Color.Black;
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.Font = new Font("Segoe UI", 9.5F);
            btnCancelar.Cursor = Cursors.Hand;

            btnCancelar.Click += (s, ev) =>
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            };

            flowLayoutPanel1.Controls.Add(btnCancelar);
        }
    }
}
