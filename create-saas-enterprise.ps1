# Crée les solutions et projets
dotnet new sln -n SaasSolution
dotnet new classlib -n Saas.Domain
dotnet new classlib -n Saas.Application
dotnet new classlib -n Saas.Infrastructure
dotnet new webapi -n Saas.Api

# Ajoute les projets à la solution
dotnet sln add Saas.Domain/Saas.Domain.csproj
dotnet sln add Saas.Application/Saas.Application.csproj
dotnet sln add Saas.Infrastructure/Saas.Infrastructure.csproj
dotnet sln add Saas.Api/Saas.Api.csproj

# Référence les projets
dotnet add Saas.Application/Saas.Application.csproj reference Saas.Domain/Saas.Domain.csproj
dotnet add Saas.Infrastructure/Saas.Infrastructure.csproj reference Saas.Domain/Saas.Domain.csproj
dotnet add Saas.Infrastructure/Saas.Infrastructure.csproj reference Saas.Application/Saas.Application.csproj
dotnet add Saas.Api/Saas.Api.csproj reference Saas.Application/Saas.Application.csproj
dotnet add Saas.Api/Saas.Api.csproj reference Saas.Infrastructure/Saas.Infrastructure.csproj

# Crée la structure de dossiers pour chaque projet
$folders = @(
    "Saas.Domain/Entities",
    "Saas.Application/Services",
    "Saas.Application/Interfaces",
    "Saas.Application/DTOs",
    "Saas.Infrastructure/Data",
    "Saas.Infrastructure/Repositories",
    "Saas.Infrastructure/MultiTenancy",
    "Saas.Api/Controllers",
    "Saas.Api/Middlewares",
    "Saas.Api/wwwroot"
)

foreach ($f in $folders) {
    New-Item -ItemType Directory -Force -Path $f
}

# Crée des fichiers vides pour démarrer
$files = @{
    "Saas.Domain/Entities/Tenant.cs" = ""
    "Saas.Domain/Entities/User.cs" = ""
    "Saas.Domain/Entities/Customer.cs" = ""
    "Saas.Domain/Entities/Invoice.cs" = ""
    "Saas.Infrastructure/Data/AppDbContext.cs" = ""
    "Saas.Infrastructure/Data/DbSeeder.cs" = ""
    "Saas.Infrastructure/MultiTenancy/TenantProvider.cs" = ""
    "Saas.Api/Middlewares/TenantMiddleware.cs" = ""
    "Saas.Api/Middlewares/ExceptionMiddleware.cs" = ""
    "Saas.Api/Controllers/CustomerController.cs" = ""
    "Saas.Api/Controllers/InvoiceController.cs" = ""
    "Saas.Api/Program.cs" = ""
}

foreach ($file in $files.Keys) {
    New-Item -ItemType File -Force -Path $file
}

# Ajoute les packages nécessaires
dotnet add Saas.Api/Saas.Api.csproj package Microsoft.EntityFrameworkCore.SqlServer
dotnet add Saas.Api/Saas.Api.csproj package Microsoft.EntityFrameworkCore.Tools
dotnet add Saas.Api/Saas.Api.csproj package Microsoft.AspNetCore.Authentication.JwtBearer
dotnet add Saas.Api/Saas.Api.csproj package Swashbuckle.AspNetCore
dotnet add Saas.Api/Saas.Api.csproj package Serilog.AspNetCore