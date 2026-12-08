using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace SAPU.Appliacation.Extensions;

public static class EnumExtensions
{
    public static string NomeExibicao(this System.Enum valor)
    {
        var membro = valor.GetType().GetMember(valor.ToString()).FirstOrDefault();
        var display = membro?.GetCustomAttribute<DisplayAttribute>();
        return display?.Name ?? valor.ToString();
    }
}