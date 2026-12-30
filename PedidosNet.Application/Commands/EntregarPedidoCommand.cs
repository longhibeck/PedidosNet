namespace PedidosNet.Application.Commands;

public sealed record EntregarPedidoCommand(Guid PedidoId) : ICommand;
