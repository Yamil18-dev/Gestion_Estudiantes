using GestionEstudiantes.Extensions;

var builder =
WebApplication
.CreateBuilder(args);

builder.Services
.AddRazorPages();

builder.Services
.AddEstudiantesModule();

var app =
builder.Build();

if (
!app.Environment
.IsDevelopment()
)
{
    app.UseExceptionHandler(
    "/Error"
    );

    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

var dataPath =
Path.Combine(
app.Environment.ContentRootPath,
"Data"
);

if (
!Directory.Exists(
dataPath
)
)
{
    Directory.CreateDirectory(
    dataPath
    );
}

app.Run();