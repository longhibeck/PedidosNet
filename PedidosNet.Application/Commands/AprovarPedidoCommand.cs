namespace PedidosNet.Application.Commands;

public sealed record AprovarPedidoCommand(Guid PedidoId) : ICommand;
