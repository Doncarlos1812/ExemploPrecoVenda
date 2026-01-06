using System.Collections.Generic;
using System.Linq;

public static class BancoSimulado
{
    public static List<Produto> Produtos { get; private set; }

    static BancoSimulado()
    {
        Produtos = new List<Produto>
    {
        // ================= HIGIENE =================
        new Produto
        {
            Id = 1,
            Nome = "Sabonete",
            Categoria = "Higiene",
            PercentualLucro = 30,
            PrecosCustoUltimos3Meses = new List<decimal>
            {
                2.40m,
                2.50m,
                10.60m // Entrada muito alta (erro simulado)
            }
        },
        new Produto
        {
            Id = 2,
            Nome = "Shampoo",
            Categoria = "Higiene",
            PercentualLucro = 35,
            PrecosCustoUltimos3Meses = new List<decimal>
            {
                12.00m,
                12.50m,
                12.80m
            }
        },
        new Produto
        {
            Id = 3,
            Nome = "Papel Higiênico",
            Categoria = "Higiene",
            PercentualLucro = 40,
            PrecosCustoUltimos3Meses = new List<decimal>
            {
                11.50m,
                12.00m,
                14.50m 
            }
        },

        // ================= ALIMENTOS =================
        new Produto
        {
            Id = 4,
            Nome = "Arroz 5kg",
            Categoria = "Alimentos",
            PercentualLucro = 25,
            PrecosCustoUltimos3Meses = new List<decimal>
            {
                17.50m,
                18.00m,
                18.20m
            }
        },
        new Produto
        {
            Id = 5,
            Nome = "Feijão 1kg",
            Categoria = "Alimentos",
            PercentualLucro = 28,
            PrecosCustoUltimos3Meses = new List<decimal>
            {
                7.80m,
                8.00m,
                8.10m
            }
        },
        new Produto
        {
            Id = 6,
            Nome = "Açúcar 5kg",
            Categoria = "Alimentos",
            PercentualLucro = 22,
            PrecosCustoUltimos3Meses = new List<decimal>
            {
                15.00m,
                15.20m,
                20.00m 
            }
        },

        // ================= BEBIDAS =================
        new Produto
        {
            Id = 7,
            Nome = "Refrigerante 2L",
            Categoria = "Bebidas",
            PercentualLucro = 45,
            PrecosCustoUltimos3Meses = new List<decimal>
            {
                6.50m,
                6.70m,
                6.80m
            }
        },
        new Produto
        {
            Id = 8,
            Nome = "Suco Caixa 1L",
            Categoria = "Bebidas",
            PercentualLucro = 38,
            PrecosCustoUltimos3Meses = new List<decimal>
            {
                4.20m,
                4.30m,
                4.40m
            }
        },

        // ================= LIMPEZA =================
        new Produto
        {
            Id = 9,
            Nome = "Detergente",
            Categoria = "Limpeza",
            PercentualLucro = 50,
            PrecosCustoUltimos3Meses = new List<decimal>
            {
                1.90m,
                2.00m,
                2.10m
            }
        },
        new Produto
        {
            Id = 10,
            Nome = "Desinfetante",
            Categoria = "Limpeza",
            PercentualLucro = 48,
            PrecosCustoUltimos3Meses = new List<decimal>
            {
                4.50m,
                4.60m,
                7.90m 
            }
        }
    };
    }


    public static Produto ObterProdutoPorId(int id)
    {
        return Produtos.FirstOrDefault(p => p.Id == id);
    }
}
