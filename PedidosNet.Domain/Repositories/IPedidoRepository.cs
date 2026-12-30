using PedidosNet.Domain.Entities;

namespace PedidosNet.Domain.Repositories;

public interface IPedidoRepository
{
    Task<Pedido?> ObterPorIdAsync(Guid pedidoId);
    Task AtualizarAsync(Pedido pedido);
}
