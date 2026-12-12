using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using RepositoryInterfaces.Patterns.Command;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace API.Migrations;

public static class EndpointsCuston
{
    public record UserLogin(string Login, string Password);
    public record Account(string idcompany, string email, string phone, string password, string confirmpassword);

    public static void MapEndpoints(this WebApplication app)
    {
        app.MapPost("/yapi/login", async (
            UserLogin user,
            JwtSettings jwtSettings,
            [FromServices] Command.Receivers.UseCase.LoginHandler receiver) =>
        {
            var command = new Command.UseCase.LoginInputCommand
            {
                email = user.Login,
                password = user.Password
            };
            var result = await receiver.ExecuteAsync(command);

            if (result.StatusCode is < 200 or >= 300 || result.Data is null)
                return Results.Unauthorized();

            var authenticatedUser = result.Data;
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, authenticatedUser.UserId.ToString()),
                new(ClaimTypes.Email, authenticatedUser.email),
                new(ClaimTypes.Role, "Admin"),
                new("tenantId", authenticatedUser.tenantId.ToString()),
                new("userModules", string.Join(",", authenticatedUser.modulos))
            };
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(jwtSettings.ExpirationMinutes),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.SecretKey)),
                    SecurityAlgorithms.HmacSha256Signature)
            };
            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return Results.Ok(new { token = tokenHandler.WriteToken(token) });
        });

        app.MapPost("/CreateAccount", (Account company) => Results.NoContent());
        app.MapPost("/ForgotPassword", (string email) => Results.Unauthorized());

        app.MapPost("/yapi/FileUpload/InfraSendFileUseCase2", async (
            HttpContext context,
            [FromServices] Command.Receivers.UseCase.SendFileHandler receiver) =>
        {
            if (!context.Request.HasFormContentType)
                return Results.BadRequest("Esperado multipart/form-data");

            var form = await context.Request.ReadFormAsync();
            int? chosenTemplate=null;
            if (form.TryGetValue("templateResumoId",out var chosen) && !string.IsNullOrWhiteSpace(chosen))
            {
                if (!int.TryParse(chosen,out var chosenId) || chosenId<=0) return Results.BadRequest("Template de resumo inválido.");
                chosenTemplate=chosenId;
            }
            var command = new Command.UseCase.SendFileInputCommand
            {
                token = form["token"],
                ChunkIndex = int.Parse(form["chunkIndex"]),
                IsFinalChunk = bool.Parse(form["isFinalChunk"]),
                FileName = form["fileName"],
                ContentType = form["contentType"],
                FileStream = form.Files["fileStream"],
                TemplateResumoId = chosenTemplate
            };
            var result = await receiver.ExecuteAsync(command);
            return result.StatusCode == 200 ? Results.Ok(result.Data) : Results.BadRequest(result);
        }).RequireAuthorization();

        app.MapPost("/upload", async (HttpContext context,
            Command.Interfaces.Patterns.FileStore.IFileStorage storage,
            Aplication.Interfaces.Services.IExecutionContext actor) =>
        {
            if (!context.Request.HasFormContentType)
                return Results.BadRequest("Requisicao invalida. Esperado form-data.");

            var form = await context.Request.ReadFormAsync();
            var file = form.Files["audio"];
            if (file is null || file.Length == 0)
                return Results.BadRequest("Nenhum arquivo foi enviado.");

            if (actor.TenantID <= 0 || actor.UserId <= 0) return Results.Unauthorized();
            var location = Command.Interfaces.Patterns.FileStore.StorageLocation.Volatile.For("clinica", "uploads");
            var path = Command.Interfaces.Patterns.FileStore.StoragePathBuilder.Build(location,
                actor.TenantID.ToString(), actor.UserId.ToString(), Guid.NewGuid().ToString("N"));
            await storage.SaveAsync(file, path, context.RequestAborted);
            return Results.Ok(new { message = "Arquivo recebido com sucesso!", filePath = path.Value.Replace('\\', '/') });
        }).RequireAuthorization();
    }
}
