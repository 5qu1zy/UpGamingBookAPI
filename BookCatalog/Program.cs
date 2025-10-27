using BookCatalog.Data;
using BookCatalog.Repository;
using BookCatalog.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Dependency Injection
builder.Services.AddSingleton<IAuthorRepository>(new AuthorRepository(DataStore.Authors));
builder.Services.AddSingleton<IBookRepository>(new BookRepository(DataStore.Books));
builder.Services.AddSingleton<IBookService, BookService>();

var app = builder.Build();

// Enable Swagger only in development (optional best practice)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.RoutePrefix = "swagger"; // Swagger will now be accessible at /swagger
    });
}

// Map controllers
app.MapControllers();

// Run the app
app.Run();