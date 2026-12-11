using SAPU.Domain.Enum;

namespace SAPU.Domain;

public class Periferico
{
    public int IdPeriferico { get; set; }
    public TipoPerifericos Tipo { get; set; }
    public Estado Estado { get; set; }
    public int Numero { get; set; }
    public List<RegistroPeriferico> RegistroPerifericos { get; set; } = new();
    public DateTime DataCadastro { get; set; }
    public bool Ativo { get; set; }

    private Periferico()
    {
    }

    public Periferico(TipoPerifericos tipo, int numero)
    {
        Tipo = tipo;
        Numero = numero;
        Estado = Estado.Disponivel;
        Ativo = true;
        DataCadastro = DateTime.Now;
    }

    public void EnviarParaManutencao()
    {
        if (Estado == Estado.Indisponivel)
            throw new InvalidOperationException("O periférico está emprestado. Registre a devolução antes.");
        if (Estado == Estado.EmManutencao)
            throw new InvalidOperationException("O periférico já está em manutenção.");

        Estado = Estado.EmManutencao;
    }

    public void LiberarDaManutencao()
    {
        if (Estado != Estado.EmManutencao)
            throw new InvalidOperationException("O periférico não está em manutenção.");

        Estado = Estado.Disponivel;
    }

    public void Desativar()
    {
        if (Estado == Estado.Indisponivel)
            throw new InvalidOperationException("Não é possível desativar um periférico emprestado.");

        Ativo = false;
    }

    public void Reativar()
    {
        Ativo = true;
    }
    public void Emprestar()
    {
        if (!Ativo)
            throw new InvalidOperationException($"O periférico {Numero} está desativado.");
        if (Estado != Estado.Disponivel)
            throw new InvalidOperationException($"O periférico {Numero} não está disponível.");

        Estado = Estado.Indisponivel;
    }

    public void ReceberDevolucao()
    {
        if (Estado != Estado.Indisponivel)
            throw new InvalidOperationException($"O periférico {Numero} não está emprestado.");

        Estado = Estado.Disponivel;
    }
}