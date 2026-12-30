using PedidosNet.Application.Commands;
using PedidosNet.Domain;
using PedidosNet.Domain.Repositories;

namespace PedidosNet.Application.Handlers;

public sealed class AprovarPedidoHandler(IPedidoRepository repository) : ICommandHandler<AprovarPedidoCommand>
{
    public async Task<Result> HandleAsync(AprovarPedidoCommand command)
    {
        var pedido = await repository.ObterPorIdAsync(command.PedidoId);
        if (pedido is null)
            return Result.Failure("pedido nao encontrado", "Pedido nao encontrado.");
        var resultado = pedido.Aprovar();
        if (!resultado.IsSuccess)
            return resultado;
        await repository.AtualizarAsync(pedido);
        return Result.Success();
    }
}
