using System.ComponentModel.DataAnnotations;

namespace SAPU.Domain.Enum;

public enum TipoProjetor
{
    [Display(Name = "Datashow USB/VGA")] DataShowUSBVGA = 1,
    [Display(Name = "Datashow HDMI")] DataShowHDMI = 2
}