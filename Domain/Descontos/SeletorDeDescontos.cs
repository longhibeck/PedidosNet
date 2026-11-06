using PedidosNet.Models;

namespace PedidosNet.Domain.Descontos;

public class SeletorDeDescontos
{
    private readonly IReadOnlyList<IDescontoStrategy> _strategiesEmOrdem;

    public SeletorDeDescontos(IEnumerable<IDescontoStrategy> strategies)
    {
        _strategiesEmOrdem = strategies.ToList();
    }

    public IEnumerable<IDescontoStrategy> Selecionar(Pedido pedido)
        => _strategiesEmOrdem.Where(s => s.AplicarPara(pedido));
}
