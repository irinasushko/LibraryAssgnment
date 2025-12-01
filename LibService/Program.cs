using LibService.Data;
using LibService.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.Sqlite;

var builder = WebApplication.CreateBuilder(args);

// Additional configuration is required to successfully run gRPC on macOS.
// For instructions on how to configure Kestrel and gRPC clients on macOS, visit https://go.microsoft.com/fwlink/?linkid=2099682

// Add services to the container.
builder.Services.AddGrpc();

builder.Services.AddDbContext<LibraryDbContext>(
    
    //opt =>
    //opt.UseSQLServer(builder.Configuration.GetConnectionString("LibraryDb"))
    
    );

var app = builder.Build();

// Configure the HTTP request pipeline.
app.MapGrpcService<LibService.Services.LibraryService>();
app.MapGet("/", () => "Library gRPC Service");

app.Run();
