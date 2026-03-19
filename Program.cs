using DiLifetimesDemo.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddTransient<IOperationTransient, OperationTransient>();
builder.Services.AddScoped<IOperationScoped, OperationScoped>();
builder.Services.AddSingleton<IOperationSingleton, OperationSingleton>();

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet("/lifetimes", (
    IOperationTransient transient1,
    IOperationTransient transient2,
    IOperationScoped scoped1,
    IOperationScoped scoped2,
    IOperationSingleton singleton1,
    IOperationSingleton singleton2
) =>
{
    return Results.Ok(new
    {
        Transient_1 = transient1.OperationId,
        Transient_2 = transient2.OperationId,
        Scoped_1 = scoped1.OperationId,
        Scoped_2 = scoped2.OperationId,
        Singleton_1 = singleton1.OperationId,
        Singleton_2 = singleton2.OperationId
    });
});

app.UseAuthorization();

app.MapControllers();

app.Run();
