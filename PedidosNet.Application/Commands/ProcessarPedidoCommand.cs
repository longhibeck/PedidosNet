namespace PedidosNet.Application.Commands;

public sealed record ProcessarPedidoCommand(Guid PedidoId): ICommand;
