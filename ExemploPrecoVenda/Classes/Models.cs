using System.Collections.Generic;
using System.Linq;

public class Produto
{
    public int Id { get; set; }
    public string Nome { get; set; }
    public string Categoria { get; set; }

    public decimal PercentualLucro { get; set; }

    // Histórico de custos (últimos 3 meses)
    public List<decimal> PrecosCustoUltimos3Meses { get; set; }

    // ================== PROPRIEDADES CALCULADAS ==================

    
    public decimal PrecoEntradaAtual
    {
        get
        {
            if (PrecosCustoUltimos3Meses == null || PrecosCustoUltimos3Meses.Count == 0)
                return 0;

            return PrecosCustoUltimos3Meses.Last();
        }
    }

    // Preço médio automático
    public decimal PrecoMedio3Meses
    {
        get
        {
            if (PrecosCustoUltimos3Meses == null || PrecosCustoUltimos3Meses.Count == 0)
                return 0;

            return PrecosCustoUltimos3Meses.Average();
        }
    }

    // Valores calculados
    public decimal PrecoVendaCalculado { get; set; }
    public decimal PrecoFinal { get; set; }
}
