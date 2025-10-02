using MongoDB.Driver;
using SoftTechChallenge_Back.Enums;
using SoftTechChallenge_Back.Models;

namespace SoftTechChallenge_Back.Data;

public class DbContext
{
    private readonly IMongoDatabase _db;

    public DbContext(IConfiguration settings)
    {
        var client = new MongoClient(settings["MongoDB:ConnectionString"]);
        _db = client.GetDatabase(settings["MongoDB:Database"]);
        CriarPerguntas();
    }
    public IMongoDatabase Database => _db;

    public IMongoCollection<Usuario> Usuarios => _db.GetCollection<Usuario>("usuarios");
    public IMongoCollection<DiarioEmocional> Diarios => _db.GetCollection<DiarioEmocional>("diarios_emocionais");
    public IMongoCollection<Perguntas> Perguntas => _db.GetCollection<Perguntas>("perguntas");
    public IMongoCollection<Avaliacao> Avaliacoes => _db.GetCollection<Avaliacao>("avaliacoes");
    public IMongoCollection<Log> Logs => _db.GetCollection<Log>("logs");


    private void CriarPerguntas()
    {
        var existe = Perguntas.Find(_ => true).Any();
        if (existe) return;

        var perguntas = new List<Perguntas>
        {
            // Mensal
            new() { Text = "Como você avalia a sua carga de trabalho?", Tipo = TipoAvaliacao.Mensal},
            new()  { Text = "Sua carga de trabalho afeta a sua qualidade de vida?", Tipo = TipoAvaliacao.Mensal },
            new()  { Text = "Você trabalha além do seu horário regular?", Tipo = TipoAvaliacao.Mensal },
            new() { Text = "Você tem apresentado sintomas como insônia, irritabilidade e cansaço extremo?", Tipo = TipoAvaliacao.Mensal},
            new() { Text = "Você sente que sua saúde mental prejudica sua função no trabalho?", Tipo = TipoAvaliacao.Mensal},
            new() { Text = "Como está o seu relacionamento com seu chefe numa escala de 1 a 5 (sendo 1 ruim e 5 ótimo)?", Tipo = TipoAvaliacao.Mensal},
            new() { Text = "Como está o relacionamento com seus colegas de trabalho numa escala de 1 a 5? (sendo 1 ruim e 5 ótimo)", Tipo = TipoAvaliacao.Mensal},
            new() { Text = "Sinto que sou tratado com respeito pelos meus colegas de trabalho (sendo 1 Discordo Completamente e 5 Concordo Plenamente):", Tipo = TipoAvaliacao.Mensal},
            new() { Text = "Consigo me relacionar de forma saudável e colaborativa com minha equipe (sendo 1 Discordo Completamente e 5 Concordo Plenamente): ", Tipo = TipoAvaliacao.Mensal},
            new() { Text = "Tenho liberdade de expressar minhas opiniões sem medo de retaliações (sendo 1 Discordo Completamente e 5 Concordo Plenamente): ", Tipo = TipoAvaliacao.Mensal},
            new() { Text = "Me sinto acolhido e parte do time onde trabalho (sendo 1 Discordo Completamente e 5 Concordo Plenamente):", Tipo = TipoAvaliacao.Mensal},
            new() { Text = "Sinto que existe espírito de cooperação entre os colaboradores (sendo 1 Discordo Completamente e 5 Concordo Plenamente):",  Tipo = TipoAvaliacao.Mensal},
            new() { Text = "Recebo Orientações Claras e Objetivas sobre minhas atividades e responsabilidades (sendo 1 Discordo Completamente e 5 Concordo Plenamente):", Tipo = TipoAvaliacao.Mensal},
            new() { Text = "Sinto que posso me comunicar abertamente com a minha liderança (sendo 1 Discordo Completamente e 5 Concordo Plenamente): ", Tipo = TipoAvaliacao.Mensal},
            new() { Text = "As informações importantes circulam de forma eficiente dentro das empresas (sendo 1 Discordo Completamente e 5 Concordo Plenamente):", Tipo = TipoAvaliacao.Mensal},
            new() { Text = "Tenho calreza sobre as metas e os resultados esperados de mim (sendo 1 Discordo Completamente e 5 Concordo Plenamente): ", Tipo = TipoAvaliacao.Mensal},
            new() { Text = "Minha liderança demonstra interesse pelo meu bem-estar e trabalho (sendo 1 Discordo Completamente e 5 Concordo Plenamente): ", Tipo = TipoAvaliacao.Mensal},
            new() { Text = "Minha liderança está disponível para me ouvir quando necessário (sendo 1 Discordo Completamente e 5 Concordo Plenamente): ", Tipo = TipoAvaliacao.Mensal},
            new() { Text = "Me sinto confortável para reportar problemas ou dificuldades ao meu líder (sendo 1 Discordo Completamente e 5 Concordo Plenamente): ", Tipo = TipoAvaliacao.Mensal},
            new() { Text = "Minha liderança reconhece minhas entregas e esforço (sendo 1 Discordo Completamente e 5 Concordo Plenamente): ", Tipo = TipoAvaliacao.Mensal},
            new() { Text = "Existe confiança e transparência na relação com a minha liderança (sendo 1 Discordo Completamente e 5 Concordo Plenamente): ", Tipo = TipoAvaliacao.Mensal},

            //Diaria
            new() { Text = "Como está o seu humor hoje?", Tipo = TipoAvaliacao.Diaria},
            new() { Text = "Como está se sentindo em relação ao trabalho hoje?", Tipo = TipoAvaliacao.Diaria}
        };
        Perguntas.InsertMany(perguntas);
    }
}
