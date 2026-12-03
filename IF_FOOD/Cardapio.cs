using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;
using Oracle.ManagedDataAccess.Client;

namespace IF_FOOD
{
    public partial class w_cardapio : Form
    {
        private List<ItemPedido> carrinho = new List<ItemPedido>();

        private Panel painelCarrinho;
        private FlowLayoutPanel listaCarrinho;
        private Label lblTotal;

        public w_cardapio()
        {
            InitializeComponent();

            
            this.Load += new EventHandler(w_cardapio_Load);
        }

        public class ItemPedido
        {
            public int Id_Produto { get; set; }
            public string Nome { get; set; }
            public decimal Preco { get; set; }
            public int Quantidade { get; set; }

            public decimal Subtotal
            {
                get { return Preco * Quantidade; }
            }
        }

        private void w_cardapio_Load(object sender, EventArgs e)
        {
            CriarPainelCarrinho();
            CarregarCardapioDinamico();
        }

        private void CarregarCardapioDinamico()
        {
            try
            {
                flowLayoutPanel1.Controls.Clear();
                flowLayoutPanel1.AutoScroll = true;

                using (OracleConnection conn = ConexaoOracle.ObterConexao())
                {
                    if (conn.State != ConnectionState.Open)
                    {
                        conn.Open();
                    }

                    string sql = @"
                        SELECT
                            ID_PRODUTO,
                            NOME_PROD,
                            DESC_PRODUTO,
                            PRECO,
                            IMAGEM
                        FROM G6_PRODUTO
                        ORDER BY ID_PRODUTO ASC";

                    using (OracleCommand cmd = new OracleCommand(sql, conn))
                    using (OracleDataReader reader = cmd.ExecuteReader())
                    {
                        if (!reader.HasRows)
                        {
                            MessageBox.Show(
                                "Ainda não há produtos cadastrados no banco.",
                                "Cardápio vazio",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information
                            );

                            return;
                        }

                        while (reader.Read())
                        {
                            Panel card = new Panel();
                            card.Width = 220;
                            card.Height = 280;
                            card.BorderStyle = BorderStyle.FixedSingle;
                            card.Margin = new Padding(12);
                            card.BackColor = Color.White;

                            PictureBox pb = new PictureBox();
                            pb.Width = 190;
                            pb.Height = 110;
                            pb.Top = 12;
                            pb.Left = 14;
                            pb.SizeMode = PictureBoxSizeMode.StretchImage;

                            string nomeImagem = reader["IMAGEM"] == DBNull.Value
                                ? ""
                                : reader["IMAGEM"].ToString();

                            if (!string.IsNullOrWhiteSpace(nomeImagem))
                            {
                                string caminhoImg;

                                if (Path.IsPathRooted(nomeImagem))
                                {
                                    caminhoImg = nomeImagem;
                                }
                                else
                                {
                                    caminhoImg = Path.Combine(
                                        Application.StartupPath,
                                        "Imagens",
                                        Path.GetFileName(nomeImagem)
                                    );
                                }

                                if (File.Exists(caminhoImg))
                                {
                                    try
                                    {
                                        pb.ImageLocation = caminhoImg;
                                        pb.Load();
                                    }
                                    catch
                                    {
                                        pb.Image = null;
                                    }
                                }
                            }

                            card.Controls.Add(pb);

                            string nomeProduto = reader["NOME_PROD"].ToString();

                            Label lblNome = new Label();
                            lblNome.Text = nomeProduto;
                            lblNome.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                            lblNome.ForeColor = Color.FromArgb(55, 18, 65);
                            lblNome.Top = 130;
                            lblNome.Left = 14;
                            lblNome.Width = 190;
                            lblNome.Height = 22;
                            card.Controls.Add(lblNome);

                            Label lblDesc = new Label();
                            lblDesc.Text = reader["DESC_PRODUTO"].ToString();
                            lblDesc.Font = new Font("Segoe UI", 8F, FontStyle.Regular);
                            lblDesc.ForeColor = Color.DimGray;
                            lblDesc.Top = 155;
                            lblDesc.Left = 14;
                            lblDesc.Width = 190;
                            lblDesc.Height = 45;
                            card.Controls.Add(lblDesc);

                            decimal precoProduto = Convert.ToDecimal(reader["PRECO"]);

                            Label lblPreco = new Label();
                            lblPreco.Text = "Preço " + precoProduto.ToString("C2", new CultureInfo("pt-BR"));
                            lblPreco.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                            lblPreco.ForeColor = Color.Black;
                            lblPreco.Top = 205;
                            lblPreco.Left = 14;
                            lblPreco.Width = 190;
                            card.Controls.Add(lblPreco);

                            int idProduto = Convert.ToInt32(reader["ID_PRODUTO"]);

                            Button btnAdicionar = new Button();
                            btnAdicionar.Text = "Adicionar ao carrinho";
                            btnAdicionar.Width = 190;
                            btnAdicionar.Height = 35;
                            btnAdicionar.Left = 14;
                            btnAdicionar.Top = 232;
                            btnAdicionar.BackColor = Color.FromArgb(65, 35, 78);
                            btnAdicionar.ForeColor = Color.White;
                            btnAdicionar.FlatStyle = FlatStyle.Flat;
                            btnAdicionar.FlatAppearance.BorderSize = 0;
                            btnAdicionar.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
                            btnAdicionar.Cursor = Cursors.Hand;

                            btnAdicionar.Click += (sender, e) =>
                            {
                                AdicionarAoCarrinho(idProduto, nomeProduto, precoProduto);
                            };

                            card.Controls.Add(btnAdicionar);
                            flowLayoutPanel1.Controls.Add(card);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erro ao carregar o cardápio:\n" + ex.Message,
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void AtualizarCarrinho()
        {
            listaCarrinho.Controls.Clear();

            foreach (ItemPedido item in carrinho)
            {
                Panel produto = new Panel();
                produto.Width = 255;
                produto.Height = 100;
                produto.BackColor = Color.FromArgb(248, 244, 250);
                produto.BorderStyle = BorderStyle.FixedSingle;
                produto.Margin = new Padding(3, 3, 3, 8);

                Label lblNome = new Label();
                lblNome.Text = item.Nome;
                lblNome.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                lblNome.ForeColor = Color.FromArgb(65, 25, 75);
                lblNome.Left = 8;
                lblNome.Top = 8;
                lblNome.Width = 235;
                lblNome.Height = 22;
                produto.Controls.Add(lblNome);

                Label lblPreco = new Label();
                lblPreco.Text = item.Subtotal.ToString("C2", new CultureInfo("pt-BR"));
                lblPreco.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                lblPreco.ForeColor = Color.DarkGreen;
                lblPreco.Left = 8;
                lblPreco.Top = 32;
                lblPreco.Width = 110;
                lblPreco.Height = 20;
                produto.Controls.Add(lblPreco);

                Button btnMenos = new Button();
                btnMenos.Text = "-";
                btnMenos.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                btnMenos.Left = 8;
                btnMenos.Top = 60;
                btnMenos.Width = 32;
                btnMenos.Height = 30;
                btnMenos.Cursor = Cursors.Hand;

                btnMenos.Click += (sender, e) =>
                {
                    item.Quantidade--;
                    if (item.Quantidade <= 0)
                    {
                        carrinho.Remove(item);
                    }
                    AtualizarCarrinho();
                };
                produto.Controls.Add(btnMenos);

                Label lblQuantidade = new Label();
                lblQuantidade.Text = item.Quantidade.ToString();
                lblQuantidade.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                lblQuantidade.Left = 43;
                lblQuantidade.Top = 64;
                lblQuantidade.Width = 35;
                lblQuantidade.Height = 22;
                lblQuantidade.TextAlign = ContentAlignment.MiddleCenter;
                produto.Controls.Add(lblQuantidade);

                Button btnMais = new Button();
                btnMais.Text = "+";
                btnMais.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                btnMais.Left = 81;
                btnMais.Top = 60;
                btnMais.Width = 32;
                btnMais.Height = 30;
                btnMais.Cursor = Cursors.Hand;

                btnMais.Click += (sender, e) =>
                {
                    item.Quantidade++;
                    AtualizarCarrinho();
                };
                produto.Controls.Add(btnMais);

                Button btnRemover = new Button();
                btnRemover.Text = "Remover";
                btnRemover.Font = new Font("Segoe UI", 8F, FontStyle.Regular);
                btnRemover.BackColor = Color.FromArgb(215, 95, 95);
                btnRemover.ForeColor = Color.White;
                btnRemover.FlatStyle = FlatStyle.Flat;
                btnRemover.FlatAppearance.BorderSize = 0;
                btnRemover.Left = 145;
                btnRemover.Top = 60;
                btnRemover.Width = 98;
                btnRemover.Height = 30;
                btnRemover.Cursor = Cursors.Hand;

                btnRemover.Click += (sender, e) =>
                {
                    carrinho.Remove(item);
                    AtualizarCarrinho();
                };
                produto.Controls.Add(btnRemover);

                listaCarrinho.Controls.Add(produto);
            }

            decimal total = 0;
            foreach (ItemPedido item in carrinho)
            {
                total += item.Subtotal;
            }

            lblTotal.Text = "Total: " + total.ToString("C2", new CultureInfo("pt-BR"));
        }

        private void CriarPainelCarrinho()
        {
            painelCarrinho = new Panel();
            painelCarrinho.Width = 300;
            painelCarrinho.BackColor = Color.White;
            painelCarrinho.BorderStyle = BorderStyle.FixedSingle;
            painelCarrinho.Visible = false;

            painelCarrinho.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            painelCarrinho.Height = this.ClientSize.Height;
            painelCarrinho.Left = this.ClientSize.Width - 300;
            painelCarrinho.Top = 0;

            this.Controls.Add(painelCarrinho);
            painelCarrinho.BringToFront();

            Label lblTitulo = new Label();
            lblTitulo.Text = "Meu pedido";
            lblTitulo.Font = new Font("Segoe UI", 17, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(65, 25, 75);
            lblTitulo.Left = 15;
            lblTitulo.Top = 20;
            lblTitulo.Width = 230;
            lblTitulo.Height = 40;
            painelCarrinho.Controls.Add(lblTitulo);

            Button btnFechar = new Button();
            btnFechar.Text = "X";
            btnFechar.Width = 30;
            btnFechar.Height = 30;
            btnFechar.Left = 255;
            btnFechar.Top = 20;
            btnFechar.Click += (sender, e) =>
            {
                painelCarrinho.Visible = false;
            };
            painelCarrinho.Controls.Add(btnFechar);

            listaCarrinho = new FlowLayoutPanel();
            listaCarrinho.Left = 10;
            listaCarrinho.Top = 75;
            listaCarrinho.Width = 275;
            listaCarrinho.Height = painelCarrinho.Height - 190;
            listaCarrinho.AutoScroll = true;
            listaCarrinho.FlowDirection = FlowDirection.TopDown;
            listaCarrinho.WrapContents = false;
            listaCarrinho.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            painelCarrinho.Controls.Add(listaCarrinho);

            lblTotal = new Label();
            lblTotal.Text = "Total: R$ 0,00";
            lblTotal.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            lblTotal.ForeColor = Color.FromArgb(65, 25, 75);
            lblTotal.Left = 15;
            lblTotal.Top = painelCarrinho.Height - 105;
            lblTotal.Width = 270;
            lblTotal.Height = 30;
            lblTotal.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            painelCarrinho.Controls.Add(lblTotal);

            Button btnFinalizar = new Button();
            btnFinalizar.Text = "Finalizar pedido";
            btnFinalizar.Width = 260;
            btnFinalizar.Height = 40;
            btnFinalizar.Left = 15;
            btnFinalizar.Top = painelCarrinho.Height - 65;
            btnFinalizar.BackColor = Color.FromArgb(75, 25, 85);
            btnFinalizar.ForeColor = Color.White;
            btnFinalizar.FlatStyle = FlatStyle.Flat;
            btnFinalizar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

            btnFinalizar.Click += (sender, e) =>
            {
                FinalizarPedido();
            };

            painelCarrinho.Controls.Add(btnFinalizar);
        }

        private void AdicionarAoCarrinho(int idProduto, string nome, decimal preco)
        {
            ItemPedido item = carrinho.Find(p => p.Id_Produto == idProduto);

            if (item != null)
            {
                item.Quantidade++;
            }
            else
            {
                ItemPedido novoItem = new ItemPedido();
                novoItem.Id_Produto = idProduto;
                novoItem.Nome = nome;
                novoItem.Preco = preco;
                novoItem.Quantidade = 1;

                carrinho.Add(novoItem);
            }

            AtualizarCarrinho();

            if (painelCarrinho != null && !painelCarrinho.Visible)
            {
                painelCarrinho.Visible = true;
                painelCarrinho.BringToFront();
            }
        }

        private void FinalizarPedido()
        {
            if (carrinho.Count == 0)
            {
                MessageBox.Show("Seu carrinho está vazio!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal total = 0;
            foreach (ItemPedido item in carrinho)
            {
                total += item.Subtotal;
            }

            try
            {
                w_pagamento telaPagamento = new w_pagamento();

                // Envia o total calculado para a tela de pagamento corretamente
                telaPagamento.ValorTotalRecebido = total;

                DialogResult resultado = telaPagamento.ShowDialog();

                if (resultado == DialogResult.OK)
                {
                    SalvarPedidoNoBanco(total);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erro ao abrir a tela de pagamento: " + ex.Message,
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void SalvarPedidoNoBanco(decimal total)
        {
            try
            {
                using (OracleConnection conn = ConexaoOracle.ObterConexao())
                {
                    if (conn.State != ConnectionState.Open)
                    {
                        conn.Open();
                    }

                    using (OracleTransaction transacao = conn.BeginTransaction())
                    {
                        try
                        {
                            string sqlPedido = @"
                             INSERT INTO G6_PEDIDO
                             (VALOR_TOTAL, STATUS)
                             VALUES
                             (:total, 'APROVADO')
                             RETURNING ID_PEDIDO INTO :idPedido";

                            int idPedido;

                            using (OracleCommand cmd = new OracleCommand(sqlPedido, conn))
                            {
                                cmd.Transaction = transacao;
                                cmd.BindByName = true;

                                cmd.Parameters.Add("total", OracleDbType.Decimal).Value = total;

                                OracleParameter parametroId = cmd.Parameters.Add("idPedido", OracleDbType.Int32);
                                parametroId.Direction = ParameterDirection.Output;

                                cmd.ExecuteNonQuery();

                                idPedido = Convert.ToInt32(parametroId.Value.ToString());
                            }

                            foreach (ItemPedido item in carrinho)
                            {
                                string sqlItem = @"
                                 INSERT INTO G6_ITEM_PEDIDO
                                 (
                                     ID_PEDIDO,
                                     ID_PRODUTO,
                                     QUANTIDADE,
                                     PRECO_UNITARIO,
                                     SUBTOTAL
                                 )
                                 VALUES
                                 (
                                     :idPedido,
                                     :idProduto,
                                     :quantidade,
                                     :preco,
                                     :subtotal
                                 )";

                                using (OracleCommand cmdItem = new OracleCommand(sqlItem, conn))
                                {
                                    cmdItem.Transaction = transacao;
                                    cmdItem.BindByName = true;

                                    cmdItem.Parameters.Add("idPedido", OracleDbType.Int32).Value = idPedido;
                                    cmdItem.Parameters.Add("idProduto", OracleDbType.Int32).Value = item.Id_Produto;
                                    cmdItem.Parameters.Add("quantidade", OracleDbType.Int32).Value = item.Quantidade;
                                    cmdItem.Parameters.Add("preco", OracleDbType.Decimal).Value = item.Preco;
                                    cmdItem.Parameters.Add("subtotal", OracleDbType.Decimal).Value = item.Subtotal;

                                    cmdItem.ExecuteNonQuery();
                                }
                            }

                            transacao.Commit();

                            MessageBox.Show(
                                "Pagamento aprovado e pedido realizado com sucesso!\n" +
                                "Número do Pedido: " + idPedido +
                                "\nTotal: " + total.ToString("C2", new CultureInfo("pt-BR")),
                                "Sucesso",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information
                            );

                            carrinho.Clear();
                            AtualizarCarrinho();
                            PanelCarrinho.Visible = false;
                        }
                        catch
                        {
                            transacao.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erro ao salvar pedido no banco: " + ex.Message,
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btn_Sair_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_MeuPedido_Click_1(object sender, EventArgs e)
        {
            painelCarrinho.Visible = !painelCarrinho.Visible;

            if (painelCarrinho.Visible)
            {
                AtualizarCarrinho();
                painelCarrinho.BringToFront();
            }
        }
    }
}