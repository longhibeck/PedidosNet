namespace PedidosNet.Domain.Entities;

// ⚠️ Entidade anêmica: é o ponto de partida "ingênuo" do curso.
// Setters públicos, nenhuma regra de negócio,
// nenhuma invariante protegida.
// Isso muda a partir do Módulo 1 (Factory Method).
public class Cliente
{
  

    public Guid Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public Endereco Endereco {  get; set; } = null!;
    public SegmentoCliente Segmento {  get; private set; }
    public decimal LimiteCredito { get; private set; }
    public bool Bloqueado { get; set; }
    public DateTime DataCadastro { get; set; }

    private Cliente() { } // Usado pelo EF Core

    public Cliente(Guid id, string nome, string email, Endereco endereco, SegmentoCliente segmento, decimal limiteCredito, DateTime dataCadastro, bool bloqueado=false)
    {
        Id = id;
        Nome = nome;
        Email = email;
        Endereco = endereco;
        Segmento = segmento;
        LimiteCredito = limiteCredito;
        DataCadastro = dataCadastro;
        Bloqueado = bloqueado;
    }
}