namespace SAPU.Domain;

public record Quinzena(DateTime Inicio, DateTime Fim)
{
    public static Quinzena Atual() => De(DateTime.Today);

    public static Quinzena De(DateTime data)
    {
        var dia = data.Date;

        if (dia.Day <= 15)
            return new Quinzena(new DateTime(dia.Year, dia.Month, 1), new DateTime(dia.Year, dia.Month, 15));

        var ultimoDia = DateTime.DaysInMonth(dia.Year, dia.Month);
        return new Quinzena(new DateTime(dia.Year, dia.Month, 16), new DateTime(dia.Year, dia.Month, ultimoDia));
    }

    public string Descricao => $"{Inicio:dd/MM} a {Fim:dd/MM/yyyy}";
}