namespace PedidosNet.Domain.Estados;

public enum PedidoStatus
{
    Indefinido = 0,
    EmAnalise,
    AguardandoValidacao,
    Pendente,
    Aprovado,
    Processando,
    Enviado,
    Entregue
}
