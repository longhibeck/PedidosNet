using PedidosNet.Domain.Entities;

namespace PedidosNet.Domain.Descontos;

public class SeletorDeDescontos
{
    private readonly IReadOnlyList<IDescontoStrategy> _strategiesEmOrdem;

    public SeletorDeDescontos(IEnumerable<IDescontoStrategy> strategies)
    {
        _strategiesEmOrdem = strategies.ToList();
    }

    public IEnumerable<IDescontoStrategy> Selecionar(Pedido pedido)
    {
        var aplicaveis = _strategiesEmOrdem.Where(s => s.AplicarPara(pedido));
        var exclusiva = aplicaveis.FirstOrDefault(s => s.Exclusiva);
        return exclusiva is not null
            ? new[] { exclusiva } : aplicaveis;
    }
}
