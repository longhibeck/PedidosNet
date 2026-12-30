using PedidosNet.Domain.Entities;
using PedidosNet.Domain.Repositories;
using PedidosNet.Infra.Data;

namespace PedidosNet.Infra.Repositories;

public sealed class PedidoRepository(AppDbContext context): IPedidoRepository
{
    public async Task<Pedido?> ObterPorIdAsync(Guid id)
    {
        return await context.Pedidos.FindAsync(id);
    }

    public async Task AtualizarAsync(Pedido pedido)
    {
        context.Pedidos.Update(pedido);
        await context.SaveChangesAsync();
    }

}
