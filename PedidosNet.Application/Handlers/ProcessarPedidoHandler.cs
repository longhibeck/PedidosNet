using PedidosNet.Application.Commands;
using PedidosNet.Domain;
using PedidosNet.Domain.Repositories;


namespace PedidosNet.Application.Handlers;

public sealed class ProcessarPedidoHandler(IPedidoRepository repository) : ICommandHandler<ProcessarPedidoCommand>
{
    public async Task<Result> HandleAsync(ProcessarPedidoCommand command)
    {
        var pedido = await repository.ObterPorIdAsync(command.PedidoId);
        if (pedido is null)
            return Result.Failure("pedido_nao_encontrado", "Pedido nao encontrado.");
        var resultado = pedido.Processar();
        if (!resultado.IsSuccess)
            return resultado;
        await repository.AtualizarAsync(pedido);
        return Result.Success();
    }
}
