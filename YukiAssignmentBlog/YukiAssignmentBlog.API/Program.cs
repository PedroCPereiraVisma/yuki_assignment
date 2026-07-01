using Microsoft.EntityFrameworkCore;
using YukiAssignmentBlog.Application.Commands;
using YukiAssignmentBlog.Application.DTOs;
using YukiAssignmentBlog.Application.Interfaces;
using YukiAssignmentBlog.Application.Queries;
using YukiAssignmentBlog.Domain.Ports;
using YukiAssignmentBlog.Infrastructure.Persistence;
using YukiAssignmentBlog.Infrastructure.Persistence.Seeding;
using YukiAssignmentBlog.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Database
builder.Services.AddDbContext<BlogDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Repositories
builder.Services.AddScoped<IPostRepository, PostRepository>();
builder.Services.AddScoped<IAuthorRepository, AuthorRepository>();

// Command & Query Handlers
builder.Services.AddScoped<ICommandHandler<CreatePostCommand, PostResponse>, CreatePostCommandHandler>();
builder.Services.AddScoped<IQueryHandler<GetPostByIdQuery, PostResponse?>, GetPostByIdQueryHandler>();
builder.Services.AddScoped<IQueryHandler<GetAllAuthorsQuery, IReadOnlyList<AuthorResponse>>, GetAllAuthorsQueryHandler>();

// Controllers with XML support
builder.Services.AddControllers()
    .AddXmlSerializerFormatters();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.ConfigureSwaggerGen(options =>
{
    var xmlFile = Path.Combine(AppContext.BaseDirectory, "YukiAssignmentBlog.API.xml");
    if (File.Exists(xmlFile))
        options.IncludeXmlComments(xmlFile);
});

var app = builder.Build();

// Apply pending migrations and seed data on startup
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<BlogDbContext>();
    db.Database.Migrate();
    DatabaseSeeder.Seed(db);
}

app.MapOpenApi();
app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "YukiAssignmentBlog API"));

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();