
var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.MapGet("/", () =>
{
    var html = """
    <!DOCTYPE html>
    <html lang="es">
    <head>
        <meta charset="UTF-8">
        <meta name="viewport" content="width=device-width, initial-scale=1.0">
        <title>Proyecto Final DevOps</title>

        <style>
            * {
                margin: 0;
                padding: 0;
                box-sizing: border-box;
            }

            body {
                font-family: Arial, sans-serif;
                background: linear-gradient(135deg, #101827, #1e3a5f);
                color: white;
                min-height: 100vh;
                display: flex;
                justify-content: center;
                align-items: center;
                padding: 20px;
            }

            .container {
                max-width: 750px;
                width: 100%;
                text-align: center;
                padding: 55px 35px;
                background: rgba(255,255,255,0.07);
                border: 1px solid rgba(255,255,255,0.15);
                border-radius: 20px;
                box-shadow: 0 20px 50px rgba(0,0,0,0.25);
            }

            .tag {
                display: inline-block;
                padding: 8px 16px;
                border-radius: 30px;
                background: rgba(34,197,94,0.15);
                color: #4ade80;
                font-size: 13px;
                margin-bottom: 25px;
            }

            h1 {
                font-size: clamp(32px, 6vw, 48px);
                margin-bottom: 18px;
            }

            h1 span {
                color: #60a5fa;
            }

            p {
                color: #cbd5e1;
                font-size: 17px;
                line-height: 1.7;
                margin-bottom: 30px;
            }

            .technologies {
                display: flex;
                justify-content: center;
                flex-wrap: wrap;
                gap: 10px;
                margin-bottom: 30px;
            }

            .technologies span {
                background: #263b56;
                padding: 10px 15px;
                border-radius: 8px;
                font-size: 13px;
            }

            a {
                display: inline-block;
                text-decoration: none;
                color: white;
                background: #2563eb;
                padding: 13px 25px;
                border-radius: 9px;
                font-weight: bold;
                transition: 0.2s;
            }

            a:hover {
                background: #1d4ed8;
                transform: translateY(-2px);
            }

            footer {
                margin-top: 40px;
                color: #94a3b8;
                font-size: 13px;
            }
        </style>
    </head>

    <body>
        <main class="container">
            <div class="tag">● Aplicación funcionando correctamente</div>

            <h1>¡Hola <span>Mundo!</span></h1>

            <p>
                Bienvenido a mi Proyecto Final DevOps.
                Esta aplicación demuestra la integración de herramientas
                de desarrollo, automatización y despliegue continuo.
            </p>

            <div class="technologies">
                <span>ASP.NET Core 10</span>
                <span>Docker</span>
                <span>GitHub Actions</span>
                <span>Docker Hub</span>
                <span>Render</span>
            </div>

            <a href="https://github.com/LuisDavidMV12/ProyectoFinalDevOps"
               target="_blank">
                Ver código en GitHub
            </a>

            <footer>
              Luis David Moreta Valenzuela - 2024-0573
                Proyecto Final DevOps · ITLA · 2026
            </footer>
        </main>
    </body>
    </html>
    """;

    return Results.Content(html, "text/html; charset=utf-8");
});

app.MapGet("/health", () =>
{
    return Results.Ok(new
    {
        estado = "Healthy"
    });
});

app.Run();

public partial class Program { }
