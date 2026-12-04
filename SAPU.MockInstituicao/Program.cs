// API falsa que simula o sistema de cadastro de professores da instituição.
// Os dados ficam em memória e voltam ao original quando a API reinicia.

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

var professores = new List<ProfessorInstituicao>
{
    new() { Matricula = "PROF001", Nome = "Ana Souza",      Email = "ana.souza@instituicao.edu",      Ativo = true },
    new() { Matricula = "PROF002", Nome = "Bruno Lima",     Email = "bruno.lima@instituicao.edu",     Ativo = true },
    new() { Matricula = "PROF003", Nome = "Carla Mendes",   Email = "carla.mendes@instituicao.edu",   Ativo = true },
    new() { Matricula = "PROF004", Nome = "Diego Ferreira", Email = "diego.ferreira@instituicao.edu", Ativo = true },
    new() { Matricula = "PROF005", Nome = "Elisa Rocha",    Email = "elisa.rocha@instituicao.edu",    Ativo = false },
    new() { Matricula = "PROF006", Nome = "Fábio Martins",  Email = "fabio.martins@instituicao.edu",  Ativo = true },
    new() { Matricula = "PROF007", Nome = "Gabriela Nunes", Email = "gabriela.nunes@instituicao.edu", Ativo = true },
    new() { Matricula = "PROF008", Nome = "Henrique Alves", Email = "henrique.alves@instituicao.edu", Ativo = false },
};

var grupo = app.MapGroup("/api/professores");

// Lista todos. Use ?ativos=true ou ?ativos=false para filtrar.
grupo.MapGet("/", (bool? ativos) =>
    ativos is null
        ? professores
        : professores.Where(p => p.Ativo == ativos).ToList());

// Busca um professor pela matrícula.
grupo.MapGet("/{matricula}", (string matricula) =>
{
    var professor = professores.FirstOrDefault(p => p.Matricula == matricula);
    return professor is null ? Results.NotFound() : Results.Ok(professor);
});

// Simula uma contratação.
grupo.MapPost("/", (ProfessorInstituicao novo) =>
{
    if (professores.Any(p => p.Matricula == novo.Matricula))
        return Results.Conflict("Matrícula já cadastrada.");

    professores.Add(novo);
    return Results.Created($"/api/professores/{novo.Matricula}", novo);
});

// Simula uma alteração de dados.
grupo.MapPut("/{matricula}", (string matricula, ProfessorInstituicao dados) =>
{
    var professor = professores.FirstOrDefault(p => p.Matricula == matricula);
    if (professor is null)
        return Results.NotFound();

    professor.Nome = dados.Nome;
    professor.Email = dados.Email;
    professor.Ativo = dados.Ativo;
    return Results.Ok(professor);
});

// Simula um desligamento (não apaga, só marca como inativo).
grupo.MapDelete("/{matricula}", (string matricula) =>
{
    var professor = professores.FirstOrDefault(p => p.Matricula == matricula);
    if (professor is null)
        return Results.NotFound();

    professor.Ativo = false;
    return Results.NoContent();
});

app.Run();

public class ProfessorInstituicao
{
    public string Matricula { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool Ativo { get; set; }
}
