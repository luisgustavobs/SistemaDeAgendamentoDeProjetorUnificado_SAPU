using System.ComponentModel.DataAnnotations;

namespace SAPU.Domain.Enum;

public enum TipoPerifericos
{
    [Display(Name = "Cabo HDMI")] CaboHDMI = 1,
    [Display(Name = "Cabo VGA")] CaboVGA = 2,
    [Display(Name = "Cabo USB")] CaboUSB = 3,
    [Display(Name = "Cabo de energia")] CaboEnergia = 4,
    [Display(Name = "Cabo de áudio")] CaboAudio = 5,
    [Display(Name = "Adaptador")] Adaptador = 6,
    [Display(Name = "Extensão")] Extensao = 7
}