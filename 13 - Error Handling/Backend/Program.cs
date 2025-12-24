using Backend.Automappers;
using Backend.DTOs;
using Backend.Models;
using Backend.Repository;
using Backend.Services;
using Backend.Validators;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
//builder.Services.AddSingleton<IPeopleService, PeopleService>(); // .NET is injecting the implementation of the interface, so that it can be used in the controllers
// The advantage of using dependency injection, service layer is that when you have a radical change, 
// you just have to go to a specific place, change it and all the controllers will receive the new changes, 
// it is not necessary to go from controller to controller modifying code.
//builder.Services.AddSingleton<IPeopleService, People2Service>(); // Dependency injection is versatile, you can change the way it is implemented from here

// It is typical of .NET8 to be able to access different types of implementations using a key
builder.Services.AddKeyedSingleton<IPeopleService, PeopleService>("peopleService");
builder.Services.AddKeyedSingleton<IPeopleService, People2Service>("people2Service");

// Different types of dependency injection
builder.Services.AddKeyedSingleton<IRandomService, RandomService>("randomSingleton");
builder.Services.AddKeyedScoped<IRandomService, RandomService>("randomScoped");
builder.Services.AddKeyedTransient<IRandomService, RandomService>("randomTransient");

// Services created
builder.Services.AddScoped<IPostsService, PostsService>();
builder.Services.AddKeyedScoped<ICommonService<BeerDto, BeerInsertDto, BeerUpdateDto>, BeerService>("beerService");

// HttpClient object configuration has to go below dependency injection
builder.Services.AddHttpClient<IPostsService, PostsService>(c => {
    c.BaseAddress = new Uri(builder.Configuration["BaseUrlPosts"]); // Check the "appsettings.json"
});

// Repository
builder.Services.AddScoped<IRepository<Beer>, BeerRepository>();

// EntityFramework will take the "options" variable and will receive it in the context (StoreContext.cs)
// Injected context
builder.Services.AddDbContext<StoreContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("StoreConnection"));
});

// Validator (Using Fluent Validation)
builder.Services.AddScoped<IValidator<BeerInsertDto>, BeerInsertValidator>();
builder.Services.AddScoped<IValidator<BeerUpdateDto>, BeerUpdateValidator>();

// Mappers (Using AutoMapper package by Jimmy Bogard)
builder.Services.AddAutoMapper(typeof(MappingProfile));

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
