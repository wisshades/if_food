
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

namespace IF_FOOD
{
    public partial class w_cardapio : Form
    {
        // LISTA DO CARRINHO
        private List<ItemPedido> carrinho = new List<ItemPedido>();

        // COMPONENTES DO CARRINHO
        private Panel painelCarrinho;
        private FlowLayoutPanel listaCarrinho;
        private Label lblTotal;

        public w_cardapio()
        {
            InitializeComponent();

            this.Load -= w_cardapio_Load;
            this.Load += w_cardapio_Load;
        }

        // CLASSE DOS ITENS DO PEDIDO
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

        // CARREGAR JANELA
        private void w_cardapio_Load(object sender, EventArgs e)
        {
            CriarPainelCarrinho();
            CarregarCardapioDinamico();
        }

        // CARREGAR PRODUTOS DO ORACLE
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
                            // CARD DO PRODUTO
                            Panel card = new Panel();

                            card.Width = 340;
                            card.Height = 220;
                            card.BorderStyle = BorderStyle.FixedSingle;
                            card.Margin = new Padding(15);
                            card.BackColor = Color.WhiteSmoke;

                            // IMAGEM
                            PictureBox pb = new PictureBox();

                            pb.Width = 110;
                            pb.Height = 110;
                            pb.Top = 15;
                            pb.Left = 15;
                            pb.BorderStyle = BorderStyle.FixedSingle;
                            pb.SizeMode = PictureBoxSizeMode.Zoom;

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

                            // NOME
                            string nomeProduto = reader["NOME_PROD"].ToString();

                            Label lblNome = new Label();

                            lblNome.Text = nomeProduto;
                            lblNome.Font = new Font(
                                "Segoe UI", 9, FontStyle.Bold
                            );
                            lblNome.TextAlign = ContentAlignment.MiddleCenter;
                            lblNome.Top = 130;
                            lblNome.Left = 10;
                            lblNome.Width = 120;
                            lblNome.Height = 45;

                            card.Controls.Add(lblNome);

                            // DESCRIÇÃO
                            Label lblDesc = new Label();

                            lblDesc.Text = reader["DESC_PRODUTO"].ToString();
                            lblDesc.Font = new Font(
                                "Segoe UI", 9, FontStyle.Regular
                            );
                            lblDesc.Top = 15;
                            lblDesc.Left = 140;
                            lblDesc.Width = 185;
                            lblDesc.Height = 80;

                            card.Controls.Add(lblDesc);

                            // TEXTO PREÇO
                            Label lblTextoPreco = new Label();

                            lblTextoPreco.Text = "Preço:";
                            lblTextoPreco.Font = new Font(
                                "Segoe UI", 9, FontStyle.Bold
                            );
                            lblTextoPreco.Top = 105;
                            lblTextoPreco.Left = 140;
                            lblTextoPreco.Width = 50;
                            lblTextoPreco.Height = 25;

                            card.Controls.Add(lblTextoPreco);

                            // PREÇO
                            decimal precoProduto = Convert.ToDecimal(
                                reader["PRECO"]
                            );

                            Label lblPreco = new Label();

                            lblPreco.Text = precoProduto.ToString(
                                "C2",
                                new CultureInfo("pt-BR")
                            );

                            lblPreco.Font = new Font(
                                "Segoe UI", 10, FontStyle.Bold
                            );
                            lblPreco.Top = 103;
                            lblPreco.Left = 190;
                            lblPreco.Width = 135;
                            lblPreco.Height = 28;
                            lblPreco.TextAlign = ContentAlignment.MiddleLeft;

                            card.Controls.Add(lblPreco);

                            // ID DO PRODUTO
                            int idProduto = Convert.ToInt32(
                                reader["ID_PRODUTO"]
                            );

                            // BOTÃO ADICIONAR
                            Button btnAdicionar = new Button();

                            btnAdicionar.Text = "Adicionar ao carrinho";
                            btnAdicionar.Width = 300;
                            btnAdicionar.Height = 32;
                            btnAdicionar.Left = 20;
                            btnAdicionar.Top = 178;
                            btnAdicionar.BackColor = Color.FromArgb(75, 25, 85);
                            btnAdicionar.ForeColor = Color.White;
                            btnAdicionar.FlatStyle = FlatStyle.Flat;
                            btnAdicionar.Font = new Font(
                                "Segoe UI", 9, FontStyle.Bold
                            );
                            btnAdicionar.Cursor = Cursors.Hand;

                            btnAdicionar.Click += (sender, e) =>
                            {
                                AdicionarAoCarrinho(
                                    idProduto,
                                    nomeProduto,
                                    precoProduto
                                );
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

        // CRIAR PAINEL LATERAL
        private void CriarPainelCarrinho()
        {
            painelCarrinho = new Panel();

            painelCarrinho.Width = 300;
            painelCarrinho.BackColor = Color.White;
            painelCarrinho.BorderStyle = BorderStyle.FixedSingle;
            painelCarrinho.Visible = false;

            painelCarrinho.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Bottom |
                AnchorStyles.Right;

            painelCarrinho.Height = this.ClientSize.Height;
            painelCarrinho.Left = this.ClientSize.Width - 300;
            painelCarrinho.Top = 0;

            this.Controls.Add(painelCarrinho);
            painelCarrinho.BringToFront();

            // TÍTULO
            Label lblTitulo = new Label();

            lblTitulo.Text = "Meu pedido";
            lblTitulo.Font = new Font(
                "Segoe UI", 17, FontStyle.Bold
            );
            lblTitulo.ForeColor = Color.FromArgb(65, 25, 75);
            lblTitulo.Left = 15;
            lblTitulo.Top = 20;
            lblTitulo.Width = 230;
            lblTitulo.Height = 40;

            painelCarrinho.Controls.Add(lblTitulo);

            // FECHAR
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

            // LISTA DE PRODUTOS
            listaCarrinho = new FlowLayoutPanel();

            listaCarrinho.Left = 10;
            listaCarrinho.Top = 75;
            listaCarrinho.Width = 275;
            listaCarrinho.Height = painelCarrinho.Height - 190;
            listaCarrinho.AutoScroll = true;
            listaCarrinho.FlowDirection = FlowDirection.TopDown;
            listaCarrinho.WrapContents = false;

            listaCarrinho.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Bottom |
                AnchorStyles.Left |
                AnchorStyles.Right;

            painelCarrinho.Controls.Add(listaCarrinho);

            // TOTAL
            lblTotal = new Label();

            lblTotal.Text = "Total: R$ 0,00";
            lblTotal.Font = new Font(
                "Segoe UI", 13, FontStyle.Bold
            );
            lblTotal.ForeColor = Color.FromArgb(65, 25, 75);
            lblTotal.Left = 15;
            lblTotal.Top = painelCarrinho.Height - 105;
            lblTotal.Width = 270;
            lblTotal.Height = 30;

            lblTotal.Anchor =
                AnchorStyles.Bottom | AnchorStyles.Left;

            painelCarrinho.Controls.Add(lblTotal);

            // FINALIZAR PEDIDO
            Button btnFinalizar = new Button();

            btnFinalizar.Text = "Finalizar pedido";
            btnFinalizar.Width = 260;
            btnFinalizar.Height = 40;
            btnFinalizar.Left = 15;
            btnFinalizar.Top = painelCarrinho.Height - 65;
            btnFinalizar.BackColor = Color.FromArgb(75, 25, 85);
            btnFinalizar.ForeColor = Color.White;
            btnFinalizar.FlatStyle = FlatStyle.Flat;
            btnFinalizar.Anchor =
                AnchorStyles.Bottom | AnchorStyles.Left;

            btnFinalizar.Click += (sender, e) =>
            {
                FinalizarPedido();
            };

            painelCarrinho.Controls.Add(btnFinalizar);
        }

        // ADICIONAR PRODUTO AO CARRINHO
        private void AdicionarAoCarrinho(
            int idProduto,
            string nome,
            decimal preco)
        {
            ItemPedido item = carrinho.Find(
                p => p.Id_Produto == idProduto
            );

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

            MessageBox.Show(
                nome + " adicionado ao carrinho!",
                "Carrinho",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        // ATUALIZAR CARRINHO
        private void AtualizarCarrinho()
        {
            listaCarrinho.Controls.Clear();

            foreach (ItemPedido item in carrinho)
            {
                Panel produto = new Panel();

                produto.Width = 250;
                produto.Height = 110;
                produto.BackColor = Color.FromArgb(248, 244, 250);
                produto.Margin = new Padding(5);

                // NOME
                Label lblNome = new Label();

                lblNome.Text = item.Nome;
                lblNome.Font = new Font(
                    "Segoe UI", 10, FontStyle.Bold
                );
                lblNome.Left = 5;
                lblNome.Top = 5;
                lblNome.Width = 235;
                lblNome.Height = 25;

                produto.Controls.Add(lblNome);

                // SUBTOTAL
                Label lblPreco = new Label();

                lblPreco.Text = item.Subtotal.ToString(
                    "C2",
                    new CultureInfo("pt-BR")
                );

                lblPreco.Left = 5;
                lblPreco.Top = 32;
                lblPreco.Width = 110;

                produto.Controls.Add(lblPreco);

                // DIMINUIR QUANTIDADE
                Button btnMenos = new Button();

                btnMenos.Text = "-";
                btnMenos.Left = 115;
                btnMenos.Top = 60;
                btnMenos.Width = 30;
                btnMenos.Height = 28;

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

                // QUANTIDADE
                Label lblQuantidade = new Label();

                lblQuantidade.Text = item.Quantidade.ToString();
                lblQuantidade.Left = 150;
                lblQuantidade.Top = 65;
                lblQuantidade.Width = 30;
                lblQuantidade.Height = 20;
                lblQuantidade.TextAlign =
                    ContentAlignment.MiddleCenter;

                produto.Controls.Add(lblQuantidade);

                // AUMENTAR QUANTIDADE
                Button btnMais = new Button();

                btnMais.Text = "+";
                btnMais.Left = 185;
                btnMais.Top = 60;
                btnMais.Width = 30;
                btnMais.Height = 28;

                btnMais.Click += (sender, e) =>
                {
                    item.Quantidade++;
                    AtualizarCarrinho();
                };

                produto.Controls.Add(btnMais);

                // REMOVER
                Button btnRemover = new Button();

                btnRemover.Text = "Remover";
                btnRemover.Left = 5;
                btnRemover.Top = 80;
                btnRemover.Width = 75;
                btnRemover.Height = 25;

                btnRemover.Click += (sender, e) =>
                {
                    carrinho.Remove(item);
                    AtualizarCarrinho();
                };

                produto.Controls.Add(btnRemover);

                listaCarrinho.Controls.Add(produto);
            }

            // CALCULAR TOTAL
            decimal total = 0;

            foreach (ItemPedido item in carrinho)
            {
                total += item.Subtotal;
            }

            lblTotal.Text = "Total: " +
                total.ToString(
                    "C2",
                    new CultureInfo("pt-BR")
                );
        }

        // ABRIR E FECHAR CARRINHO
        private void btn_meuPedido_Click(object sender, EventArgs e)
        {
            painelCarrinho.Visible = !painelCarrinho.Visible;

            if (painelCarrinho.Visible)
            {
                AtualizarCarrinho();
                painelCarrinho.BringToFront();
            }
        }

        // FINALIZAR E SALVAR PEDIDO NO ORACLE
        private void FinalizarPedido()
        {
            if (carrinho.Count == 0)
            {
                MessageBox.Show("Seu carrinho está vazio!");
                return;
            }

            decimal total = 0;

            foreach (ItemPedido item in carrinho)
            {
                total += item.Subtotal;
            }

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
                                (:total, 'PENDENTE')
                                RETURNING ID_PEDIDO INTO :idPedido";

                            int idPedido;

                            using (OracleCommand cmd = new OracleCommand(
                                sqlPedido, conn))
                            {
                                cmd.Transaction = transacao;
                                cmd.BindByName = true;

                                cmd.Parameters.Add(
                                    "total",
                                    OracleDbType.Decimal
                                ).Value = total;

                                OracleParameter parametroId =
                                    cmd.Parameters.Add(
                                        "idPedido",
                                        OracleDbType.Int32
                                    );

                                parametroId.Direction =
                                    ParameterDirection.Output;

                                cmd.ExecuteNonQuery();

                                idPedido = Convert.ToInt32(
                                    parametroId.Value.ToString()
                                );
                            }

                            // SALVAR ITENS DO PEDIDO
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

                                using (OracleCommand cmdItem =
                                    new OracleCommand(sqlItem, conn))
                                {
                                    cmdItem.Transaction = transacao;
                                    cmdItem.BindByName = true;

                                    cmdItem.Parameters.Add(
                                        "idPedido",
                                        OracleDbType.Int32
                                    ).Value = idPedido;

                                    cmdItem.Parameters.Add(
                                        "idProduto",
                                        OracleDbType.Int32
                                    ).Value = item.Id_Produto;

                                    cmdItem.Parameters.Add(
                                        "quantidade",
                                        OracleDbType.Int32
                                    ).Value = item.Quantidade;

                                    cmdItem.Parameters.Add(
                                        "preco",
                                        OracleDbType.Decimal
                                    ).Value = item.Preco;

                                    cmdItem.Parameters.Add(
                                        "subtotal",
                                        OracleDbType.Decimal
                                    ).Value = item.Subtotal;

                                    cmdItem.ExecuteNonQuery();
                                }
                            }

                            transacao.Commit();

                            MessageBox.Show(
                                "Pedido realizado com sucesso!\n" +
                                "Número: " + idPedido +
                                "\nTotal: " +
                                total.ToString(
                                    "C2",
                                    new CultureInfo("pt-BR")
                                ),
                                "Sucesso",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information
                            );

                            carrinho.Clear();
                            AtualizarCarrinho();
                            painelCarrinho.Visible = false;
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
                    "Erro ao salvar pedido: " + ex.Message,
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // BOTÃO SAIR
        private void btn_Sair_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // EVENTOS DO DESIGNER
        private void lbl_Cardapio_Click(object sender, EventArgs e)
        {

        }

        private void w_cardapio_Load_1(object sender, EventArgs e)
        {

        }

        private void ajudaToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void ajudaToolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
