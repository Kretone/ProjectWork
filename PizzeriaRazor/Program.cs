using PizzeriaRazor.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
// Dapper abbina la colonna id_tavoli alla proprietà IdTavoli
Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;

// Scoped: un oggetto per richiesta HTTP, così tutti i servizi usano la stessa connessione
builder.Services.AddScoped<DbService>();
builder.Services.AddScoped<TavoliService>();
builder.Services.AddScoped<OrdiniService>();
builder.Services.AddScoped<ListinoService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
