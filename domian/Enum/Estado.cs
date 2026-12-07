using System.ComponentModel.DataAnnotations;

namespace SAPU.Domain.Enum;

public enum Estado
{
    [Display(Name = "Disponível")] Disponivel = 1,
    [Display(Name = "Emprestado")] Indisponivel = 2,
    [Display(Name = "Em manutenção")] EmManutencao = 3
}