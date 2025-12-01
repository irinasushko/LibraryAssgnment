using Grpc.Net.Client;
using LibService;
using LibService.Data;
using LibService.Services;
using Microsoft.EntityFrameworkCore;
using static LibService.LibraryStats;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddGrpc();

builder.Services.AddDbContext<LibraryDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("LibraryDb")));

builder.Services.AddHostedService<SeedLibraryDataService>();

// Configure gRPC client
builder.Services.AddSingleton(sp =>
{
    var config = sp.GetRequiredService<IConfiguration>();
    var address = config["Grpc:LibraryStatsUrl"] ?? "https://localhost:7284";
    var channel = GrpcChannel.ForAddress(address);
    return new LibraryStatsClient(channel);
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/", () => "Library REST API");

app.MapGet("/api/inventory/most-borrowed", async (
    int? top,
    LibraryStats.LibraryStatsClient client) =>
{
    var resp = await client.GetMostBorrowedBooksAsync(new MostBorrowedRequest
    {
        Top = top ?? 10
    });

    return Results.Ok(resp.Books);
});

app.MapGet("/api/users/top-borrowers", async (
    DateTime from,
    DateTime to,
    int? top,
    LibraryStats.LibraryStatsClient client) =>
{
    var resp = await client.GetTopBorrowersAsync(new TopBorrowersRequest
    {
        From = from.ToString("O"),
        To = to.ToString("O"),
        Top = top ?? 10
    });

    return Results.Ok(resp.Borrowers);
});

app.MapGet("/api/users/{userId:int}/reading-pace", async (
    int userId,
    LibraryStats.LibraryStatsClient client) =>
{
    var resp = await client.GetReadingPaceAsync(new ReadingPaceRequest
    {
        UserId = userId
    });

    return Results.Ok(new
    {
        resp.UserId,
        resp.PagesPerDay
    });
});

app.MapGet("/api/books/{bookId:int}/related", async (
    int bookId,
    LibraryStats.LibraryStatsClient client) =>
{
    var resp = await client.GetRelatedBooksAsync(new RelatedBooksRequest
    {
        BookId = bookId
    });

    return Results.Ok(resp.Books);
});


app.Run();