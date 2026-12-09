using System.ComponentModel.DataAnnotations;

namespace SAPU.Domain.Enum;

public enum StatusAgendamento
{
    [Display(Name = "Confirmado")] Confirmado = 1,
    [Display(Name = "Lista de espera")] EmEspera = 2,
    [Display(Name = "Cancelado")] Cancelado = 3
}