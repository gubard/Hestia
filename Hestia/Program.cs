using System.Collections.Frozen;
using Hestia.Contract.Helpers;
using Hestia.Contract.Models;
using Hestia.Contract.Services;
using Hestia.Db.Services;
using Nestor.Db.Helpers;
using Nestor.Db.LiteDb.Helpers;
using Nestor.Db.Models;
using Zeus.Helpers;

DefaultBsonDocument.AddDefaultBsonDocument(
    nameof(ToDoEntity),
    i => new ToDoEntity { Id = i }.ToBsonDocument()
);

var migration = new Dictionary<string, SqlQuery>();

foreach (var (key, value) in SqliteMigration.Migrations)
{
    migration.Add(key, value);
}

foreach (var (key, value) in HestiaMigration.Migrations)
{
    migration.Add(key, value);
}

foreach (var (key, value) in IdempotenceMigration.Migrations)
{
    migration.Add(key, value);
}

await WebApplication
    .CreateBuilder(args)
    .CreateAndRunZeusApp<
        IToDoService,
        ToDoLiteAdoDbService,
        HestiaGetRequest,
        HestiaPostRequest,
        HestiaGetResponse,
        HestiaPostResponse
    >(
        migration.ToFrozenDictionary(),
        "Hestia",
        builder =>
            builder
                .Services.AddSingleton(HestiaJsonContext.Default.Options)
                .AddTransient<ToDoParametersFillerService>()
                .AddTransient<IToDoValidator, ToDoValidator>()
    );
