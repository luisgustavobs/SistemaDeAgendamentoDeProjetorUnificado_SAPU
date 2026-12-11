using SAPU.Domain.Enum;

namespace SAPU.Domain;

public class Projetor
{
    public int IdProjetor { get; set; }
    public List<Registro> Registros { get; set; } = new();
    public TipoProjetor Tipo { get; set; }
    public Estado Estado { get; set; }
    public int Numero { get; set; }
    public DateTime DataCadastro { get; set; }
    public bool Ativo { get; set; }

    private Projetor()
    {
    }

    public Projetor(int numero, TipoProjetor tipo)
    {
        Numero = numero;
        Tipo = tipo;
        Estado = Estado.Disponivel;
        Ativo = true;
        DataCadastro = DateTime.Now;
    }

    public void EnviarParaManutencao()
    {
        if (Estado == Estado.Indisponivel)
            throw new InvalidOperationException("O projetor está emprestado. Registre a devolução antes.");
        if (Estado == Estado.EmManutencao)
            throw new InvalidOperationException("O projetor já está em manutenção.");

        Estado = Estado.EmManutencao;
    }

    public void LiberarDaManutencao()
    {
        if (Estado != Estado.EmManutencao)
            throw new InvalidOperationException("O projetor não está em manutenção.");

        Estado = Estado.Disponivel;
    }

    public void Desativar()
    {
        if (Estado == Estado.Indisponivel)
            throw new InvalidOperationException("Não é possível desativar um projetor emprestado.");

        Ativo = false;
    }

    public void Reativar()
    {
        Ativo = true;
    }
    public void Emprestar()
    {
        if (!Ativo)
            throw new InvalidOperationException($"O projetor {Numero} está desativado.");
        if (Estado != Estado.Disponivel)
            throw new InvalidOperationException($"O projetor {Numero} não está disponível.");

        Estado = Estado.Indisponivel;
    }

    public void ReceberDevolucao()
    {
        if (Estado != Estado.Indisponivel)
            throw new InvalidOperationException($"O projetor {Numero} não está emprestado.");

        Estado = Estado.Disponivel;
    }
}
