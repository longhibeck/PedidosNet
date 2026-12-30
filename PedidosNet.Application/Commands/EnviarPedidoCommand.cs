namespace PedidosNet.Application.Commands;

public sealed record EnviarPedidoCommand(Guid PedidoId): ICommand;
