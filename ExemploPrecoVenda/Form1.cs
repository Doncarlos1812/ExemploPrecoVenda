
// ============================================================================
//  EXEMPLO DE SISTEMA DE PRECIFICAÇÃO AUTOMÁTICA - ARMAZÉM REZENDE
// ============================================================================
//  
//  Desenvolvido por: José Carlos
//  Empresa: Armazém Rezende
//  Data: 2025
//  
// ============================================================================


using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace ExemploPrecoVenda
{
    
    public partial class Form1 : Form
    {
        private ToolTip toolTipInfo = new ToolTip();

        public Form1()
        {
            InitializeComponent();
            InicializarComponentes();
        }

        // ==================== INICIALIZAÇÃO ====================

        
        /// Inicializa todos os componentes do formulário.
        /// Define fonte de dados (DataSource) para ComboBox e configura tooltips.
        
        private void InicializarComponentes()
        {
            CarregarDadosProdutos();
            ConfigurarToolTips();
            CarregarGrupos();
        }

        /// Carrega a lista de produtos nos ComboBox de Cadastro e Venda.
        /// Fonte de dados: BancoSimulado.Produtos
        
        private void CarregarDadosProdutos()
        {
            var listaProdutos = BancoSimulado.Produtos.ToList();

            // ComboBox para Cadastro
            CAD_EscolhaProd.DataSource = listaProdutos;
            CAD_EscolhaProd.DisplayMember = "Nome";

            // ComboBox para Venda
            VD_EscolhaProd.DataSource = listaProdutos;
            VD_EscolhaProd.DisplayMember = "Nome";
        }

        // ==================== TOOLTIPS (AJUDA AO USUÁRIO) ====================

      
        private void ConfigurarToolTips()
        {
            // Configurações gerais do tooltip
            toolTipInfo.AutoPopDelay = 8000;      
            toolTipInfo.InitialDelay = 0;         
            toolTipInfo.ReshowDelay = 200;        
            toolTipInfo.ShowAlways = true;        

            // Tooltip: Percentual de Lucro (Markup)
            toolTipInfo.SetToolTip(
                lb_info1,
                "Percentual de lucro (Markup).\n" +
                "Este valor é definido manualmente pelo usuário\n" +
                "e aplicado sobre o custo médio do produto."
            );

            // Tooltip: Preço Calculado pelo Sistema
            toolTipInfo.SetToolTip(
                lb_info2,
                "Preço calculado automaticamente pelo sistema.\n" +
                "Representa o custo médio dos últimos 3 meses\n" +
                "acrescido do percentual de lucro (Markup)."
            );

            // Tooltip: Preço Final Psicológico
            toolTipInfo.SetToolTip(
                lb_info3,
                "Preço final para venda.\n" +
                "O sistema aplica automaticamente um arredondamento\n" +
                "no valor calculado, ajustando os centavos\n" +
                "para números comerciais (ex.: 0,29 • 0,39 • 0,49 • 0,99).\n" +
                "Este é o valor exibido na gôndola."
            );

            // Tooltip: Produtos Bloqueados
            toolTipInfo.SetToolTip(
                lb_InfoBroq,
                "Produtos Bloqueados.\n" +
                "Produtos com entradas de custo muito elevadas\n" +
                "(possível erro de entrada) são bloqueados\n" +
                "até liberação automática ou correção manual."
            );

            // Tooltip: Percentual do Grupo
            toolTipInfo.SetToolTip(
                lb_Info4,
                "Percentual aplicado a TODOS os produtos do grupo selecionado.\n" +
                "Este valor substitui automaticamente o percentual individual\n" +
                "de cada produto do grupo."
            );
        }

        // ==================== LÓGICA DE PREÇO PSICOLÓGICO ====================

        /// Ajusta o preço calculado para um valor psicológico comercial.
        /// 
        /// DESCRIÇÃO:
        /// O preço psicológico é uma estratégia comercial que termina em valores
        /// como .99, .89, .79, etc., aumentando a percepção de desconto pelo cliente.
        /// 
        /// EXEMPLO:
        /// Entrada: 50.67 → Saída: 50.69 (mais próximo psicologicamente)
        /// Entrada: 100.45 → Saída: 100.49
        /// 
        /// ALGORITMO:
        /// 1. Separa a parte inteira do valor (ex: 50)
        /// 2. Cria 10 opções com centavos diferentes (.09 até .99)
        /// 3. Retorna a opção mais próxima do valor original
        /// <param name="valor">Preço calculado (sem ajuste psicológico)</param>
        /// <returns>Preço ajustado para valor psicológico comercial</returns>
        private decimal AjustarPrecoPsicologico(decimal valor)
        {
            // Extrai apenas a parte inteira (ex: 50 de 50.67)
            decimal parteInteira = Math.Floor(valor);

            // Define as 10 opções de centavos psicologicamente atraentes
            decimal[] opcoesCentavos = new decimal[]
            {
                parteInteira + 0.09m,
                parteInteira + 0.19m,
                parteInteira + 0.29m,
                parteInteira + 0.39m,
                parteInteira + 0.49m,
                parteInteira + 0.59m,
                parteInteira + 0.69m,
                parteInteira + 0.79m,
                parteInteira + 0.89m,
                parteInteira + 0.99m
            };

            // Retorna a opção mais próxima do valor original
            return opcoesCentavos
                .OrderBy(v => Math.Abs(v - valor))
                .First();
        }

        // ==================== CÁLCULO DE PREÇO FINAL ====================

        /// Calcula o preço de venda final do produto.
        /// 
        /// FÓRMULA:
        /// 1. Preço Calculado = Preço Médio 3 Meses × (1 + Markup%)
        /// 2. Preço Final = Ajuste Psicológico(Preço Calculado)
        /// 
        /// EXEMPLO:
        /// - Custo Médio: R$ 50,00
        /// - Markup: 30%
        /// - Preço Calculado: 50 × 1,30 = R$ 65,00
        /// - Preço Final: R$ 64,99 (psicológico)
        /// 
        /// VALIDAÇÕES:
        /// - Verifica se entrada não está bloqueada (EntradaMuitoAlta)
        /// - Atualiza interface com valores calculados
        /// <param name="produto">Produto a calcular o preço</param>
        private void CalcularPrecoVenda(Produto produto)
        {
            // Fórmula: Custo Médio + (Custo Médio × Percentual de Lucro / 100)
            decimal precoCalculado =
                produto.PrecoMedio3Meses +
                (produto.PrecoMedio3Meses * produto.PercentualLucro / 100);

            // Armazena o preço calculado (sem ajuste)
            produto.PrecoVendaCalculado = precoCalculado;

            // Aplica o ajuste psicológico
            produto.PrecoFinal = AjustarPrecoPsicologico(precoCalculado);

            // Atualiza interface
            VD_PrecoVendaCalculo.Text = precoCalculado.ToString("N2");
            VD_PrecoFinal.Text = produto.PrecoFinal.ToString("N2");
        }

        // ==================== HISTÓRICO E GRID ====================

        /// Atualiza a tabela de histórico com os últimos 3 meses de custo.
        /// Exibe o nome do produto, mês e custo de cada período.
        /// <param name="produto">Produto cujo histórico será exibido</param>
        private void AtualizarHistoricoProduto(Produto produto)
        {
            dataGridView1.Rows.Clear();

            int mesAtual = 1;
            foreach (var custoPorMes in produto.PrecosCustoUltimos3Meses)
            {
                dataGridView1.Rows.Add(
                    produto.Nome,
                    $"Mês {mesAtual}",
                    custoPorMes.ToString("N2")
                );
                mesAtual++;
            }
        }

        // ==================== REGRA DE BLOQUEIO ====================

        /// Verifica se a entrada de custo está anormalmente alta.
        /// 
        /// OBJETIVO:
        /// Prevenir erros de entrada que inflam artificialmente
        /// o preço de venda. Se um produto tem custo médio de R$ 50 e entra com R$ 70,
        /// algo está errado, possivel erro de quantidade na entrada.
        /// 
        /// LÓGICA:
        /// Calcula a variação percentual entre a entrada atual e a média dos 3 últimos meses.
        /// Se a variação > 30%, o preço de venda NÃO é atualizado automaticamente.
        /// 
        /// EXEMPLO:
        /// - Preço Médio 3 Meses: R$ 50,00
        /// - Entrada Atual: R$ 67,00
        /// - Variação: (67 - 50) / 50 × 100 = 34%
        /// - Resultado: BLOQUEADO (34% > 30%)
        /// 
        /// AÇÃO DO SISTEMA:
        /// O usuario recebe um alerta e deve revisar manualmente a entrada antes
        /// que o preço seja atualizado.
        /// <param name="produto">Produto a verificar</param>
        /// <returns>true se entrada está anormalmente alta, false caso contrário</returns>
        private bool EntradaMuitoAlta(Produto produto)
        {
            // Proteção contra divisão por zero
            if (produto.PrecoMedio3Meses == 0)
                return false;

            // Calcula a variação percentual
            decimal variacao =
                ((produto.PrecoEntradaAtual - produto.PrecoMedio3Meses)
                / produto.PrecoMedio3Meses) * 100;

            // Retorna true se variação ultrapassar 30%
            return variacao > 30;
        }

        // ==================== ALERTAS AO USUÁRIO ====================

        /// Exibe alerta visual quando detecta entrada com custo muito elevado.
        /// 
        /// INFORMAÇÕES EXIBIDAS:
        /// - Nome e categoria do produto
        /// - Preço médio dos últimos 3 meses
        /// - Preço da última entrada
        /// - Motivo do bloqueio
        /// - Ação realizada pelo sistema
        /// 
        /// INTERFACE:
        /// Limpa a aba de alertas, exibe mensagem formatada e muda para a aba "Alertas"
        /// para chamar atenção do usuário.
        /// <param name="produto">Produto com problema de entrada</param>
        private void ExibirAlertaProduto(Produto produto)
        {
            VD_RichAlerta.Clear();

            VD_RichAlerta.AppendText(
                "⚠ ATENÇÃO – ATUALIZAÇÃO AUTOMÁTICA BLOQUEADA\n\n" +
                $"Produto: {produto.Nome}\n" +
                $"Categoria: {produto.Categoria}\n\n" +
                $"Preço médio (últimos 3 meses): R$ {produto.PrecoMedio3Meses:N2}\n" +
                $"Última entrada: R$ {produto.PrecoEntradaAtual:N2}\n\n" +
                "Motivo:\n" +
                "O custo de entrada está acima do limite permitido (>30%)\n" +
                "em relação à média histórica.\n\n" +
                "Ação do sistema:\n" +
                "O preço de venda NÃO foi atualizado automaticamente.\n" +
                "Revisão manual necessária antes da atualização na gôndola."
            );

            // Muda para aba de alertas para chamar atenção
            tabControl1.SelectedTab = tabPageAlerta;
        }

        // ==================== GESTÃO DE GRUPOS ====================

        /// Carrega todos os grupos (categorias) de produtos únicos e os ordena alfabeticamente.
        /// 
        /// UTILIDADE:
        /// Permite ao gerente aplicar um percentual de lucro a TODOS os produtos
        /// de uma categoria de uma vez (ex: todas as bebidas, todos os laticínios).
        /// 
        /// PROCESSO:
        /// 1. Limpa ComboBox
        /// 2. Obtém lista de categorias únicas de BancoSimulado
        /// 3. Ordena alfabeticamente
        /// 4. Carrega no ComboBox
        private void CarregarGrupos()
        {
            DV_Grupo.DataSource = null;
            DV_Grupo.Items.Clear();

            DV_Grupo.DataSource = BancoSimulado.Produtos
                .Select(p => p.Categoria)
                .Distinct()
                .OrderBy(c => c)
                .ToList();

            DV_Grupo.SelectedIndex = -1;
        }

        // ==================== EVENTOS DA INTERFACE ====================

        /// EVENTO: Quando usuário seleciona um produto na aba "Venda".
        /// 
        /// AÇÕES:
        /// 1. Carrega dados do produto (nome, preço entrada, markup)
        /// 2. Exibe histórico de 3 meses
        /// 3. Verifica se entrada está bloqueada
        /// 4. Se bloqueada: exibe alerta e não calcula preço
        /// 5. Se ok: calcula e exibe preço final
        private void VD_EscolhaProd_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (VD_EscolhaProd.SelectedItem is Produto produto)
            {
                // Carrega dados do produto
                VD_Descricao.Text = produto.Nome;
                VD_PercoEntrada.Text = produto.PrecoEntradaAtual.ToString("N2");
                VD_Porcentagem.Text = produto.PercentualLucro.ToString("N2");
                DV_PrecoMedio.Text = produto.PrecoMedio3Meses.ToString("N2");

                // Exibe histórico de 3 meses
                AtualizarHistoricoProduto(produto);

                // Verifica se entrada está anormalmente alta
                if (EntradaMuitoAlta(produto))
                {
                    // Bloqueia cálculo e exibe alerta
                    ExibirAlertaProduto(produto);
                    VD_PrecoVendaCalculo.Text = "—";
                    VD_PrecoFinal.Text = "—";
                }
                else
                {
                    // Calcula e exibe preço final
                    VD_RichAlerta.Clear();
                    CalcularPrecoVenda(produto);
                }
            }
        }

        /// EVENTO: Quando usuário seleciona um produto na aba "Cadastro".
        /// 
        /// AÇÕES:
        /// 1. Carrega dados básicos do produto
        /// 2. Exibe histórico de 3 meses para análise
        private void CAD_EscolhaProd_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (CAD_EscolhaProd.SelectedItem is Produto produto)
            {
                CAD_Descricao.Text = produto.Nome;
                CAD_Categorias.Text = produto.Categoria;
                CAD_Porcentagem.Text = produto.PercentualLucro.ToString("N2");

                AtualizarHistoricoProduto(produto);
            }
        }

        /// EVENTO: Quando usuário altera o percentual de lucro de UM PRODUTO específico.
        /// 
        /// AÇÕES:
        /// 1. Valida se um produto está selecionado
        /// 2. Valida se o valor digitado é um decimal válido
        /// 3. Atualiza o percentual no objeto Produto
        /// 4. Recalcula preço (se entrada não estiver bloqueada)
        /// 5. Atualiza interface
        private void VD_Porcentagem_TextChanged(object sender, EventArgs e)
        {
            if (VD_EscolhaProd.SelectedItem is Produto produto &&
                decimal.TryParse(VD_Porcentagem.Text, out decimal percentual))
            {
                // Atualiza percentual do produto
                produto.PercentualLucro = percentual;

                // Recalcula apenas se entrada não está bloqueada
                if (!EntradaMuitoAlta(produto))
                    CalcularPrecoVenda(produto);
            }
        }

        
        /// EVENTO: Quando usuário altera o percentual de lucro de um GRUPO INTEIRO.
        /// 
        /// AÇÕES:
        /// 1. Valida se um grupo está selecionado
        /// 2. Valida se o valor é decimal válido
        /// 3. Encontra todos os produtos do grupo selecionado
        /// 4. Aplica o novo percentual a TODOS eles
        /// 5. Se o produto selecionado fizer parte do grupo, recalcula seu preço
        /// 
        /// EXEMPLO:
        /// Usuário seleciona grupo "Bebidas" e define 25% de margem
        /// → Todos os produtos de bebidas receberão 25% automaticamente
        
        private void VD_PorcentualGrupo_TextChanged(object sender, EventArgs e)
        {
            // Valida se grupo foi selecionado
            if (DV_Grupo.SelectedItem == null)
                return;

            // Valida se valor é decimal válido
            if (!decimal.TryParse(VD_PorcentualGrupo.Text, out decimal percentual))
                return;

            // Obtém nome do grupo selecionado
            string grupoSelecionado = DV_Grupo.SelectedItem.ToString();

            // Aplica percentual a TODOS os produtos do grupo
            foreach (var produto in BancoSimulado.Produtos
                .Where(p => p.Categoria == grupoSelecionado))
            {
                produto.PercentualLucro = percentual;
            }

            // Se o produto atualmente exibido faz parte do grupo, recalcula seu preço
            if (VD_EscolhaProd.SelectedItem is Produto produtoAtual &&
                produtoAtual.Categoria == grupoSelecionado)
            {
                VD_Porcentagem.Text = percentual.ToString("N2");

                if (!EntradaMuitoAlta(produtoAtual))
                    CalcularPrecoVenda(produtoAtual);
            }
        }
    }
}