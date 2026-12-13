# Proyecto Final DevOps 

Aplicación web desarrollada con **ASP.NET Core 10**, Docker y un pipeline de **Integración Continua y Despliegue Continuo (CI/CD)** utilizando GitHub Actions, Docker Hub y Render.

El proyecto demuestra un flujo automatizado para probar, construir, publicar y desplegar una aplicación web en un entorno de producción.

## 🌐 Aplicación en producción

**URL:** https://proyectofinaldevops-v2nf.onrender.com/

La aplicación cuenta con dos endpoints:

| Endpoint | Descripción |
|---|---|
| `/` | Muestra un mensaje de bienvenida e información del proyecto. |
| `/health` | Comprueba el estado de funcionamiento de la aplicación. |

##  Tecnologías utilizadas

| Tecnología | Uso |
|---|---|
| C# | Lenguaje de programación |
| ASP.NET Core 10 | Desarrollo de la API web |
| .NET 10 | Plataforma de desarrollo |
| xUnit | Pruebas unitarias |
| Docker | Contenedorización de la aplicación |
| Docker Buildx | Construcción de imágenes Docker |
| Docker Hub | Almacenamiento de imágenes |
| Git y GitHub | Control de versiones y repositorio |
| GitHub Actions | Automatización del pipeline CI/CD |
| Render | Despliegue en producción |

##  Arquitectura del proyecto

El proyecto está organizado de la siguiente manera:

```text
ProyectoFinalDevOps/
│
├── .github/
│   └── workflows/
│       └── ci-cd.yml
│
├── ProyectoFinalDevOps.Api/
│   ├── Properties/
│   ├── Program.cs
│   ├── appsettings.json
│   └── ProyectoFinalDevOps.Api.csproj
│
├── ProyectoFinalDevOps.Tests/
│   ├── UnitTest1.cs
│   └── ProyectoFinalDevOps.Tests.csproj
│
├── .dockerignore
├── .gitignore
├── Dockerfile
├── ProyectoFinalDevOps.slnx
└── README.md
```

##  Pruebas unitarias

Se implementaron pruebas automatizadas utilizando **xUnit** y `Microsoft.AspNetCore.Mvc.Testing`.

Actualmente se verifican los siguientes escenarios:

- `HomeEndpoint_ReturnsHelloWorld`: comprueba que la ruta principal responda correctamente y devuelva la información esperada.
- `HealthEndpoint_ReturnsHealthy`: comprueba que el endpoint de salud devuelva el estado `Healthy`.

Para ejecutar las pruebas localmente:

```bash
dotnet test ProyectoFinalDevOps.Tests/ProyectoFinalDevOps.Tests.csproj
```

##  Docker

La aplicación utiliza un Dockerfile multi-stage para separar la etapa de construcción de la etapa de ejecución.

Esto permite generar una imagen final que contiene únicamente los archivos necesarios para ejecutar la aplicación.

### Construir la imagen

```bash
docker buildx build --platform linux/amd64 --load -t proyectofinaldevops .
```

### Ejecutar el contenedor

```bash
docker run -d -p 8081:8080 --name proyectofinaldevops-container proyectofinaldevops
```

### Acceder a la aplicación

- http://localhost:8081/
- http://localhost:8081/health

##  Pipeline CI/CD

El proyecto utiliza GitHub Actions para automatizar el proceso de integración y despliegue.

Cada vez que se realiza un `push` a la rama `main`, se ejecuta el siguiente flujo:

1. **Checkout:** descarga el código fuente del repositorio.
2. **Configuración de .NET:** prepara el entorno con .NET 10.
3. **Pruebas unitarias:** ejecuta las pruebas automatizadas.
4. **Docker Buildx:** configura el entorno de construcción de imágenes.
5. **Autenticación:** inicia sesión en Docker Hub utilizando secretos de GitHub.
6. **Construcción y publicación:** construye la imagen Docker y la publica en Docker Hub.
7. **Despliegue:** activa el Deploy Hook de Render para iniciar el despliegue de la aplicación.

El pipeline está configurado para publicar imágenes únicamente cuando se realiza un `push` a `main`. Las pruebas también se ejecutan en los eventos `pull_request` dirigidos a esa rama.

### Flujo de automatización

```text
       Desarrollador
             |
             v
       GitHub (main)
             |
             v
       GitHub Actions
             |
             v
      Pruebas unitarias
             |
             v
       Docker Buildx
             |
             v
         Docker Hub
             |
             v
           Render
             |
             v
    Aplicación en producción
```

##  Configuración de secretos

Para proteger las credenciales, se utilizan GitHub Actions Secrets.

Los siguientes secretos son necesarios para el funcionamiento del pipeline:

| Secreto | Descripción |
|---|---|
| `DOCKERHUB_USERNAME` | Usuario de Docker Hub |
| `DOCKERHUB_TOKEN` | Token de acceso de Docker Hub |
| `RENDER_DEPLOY_HOOK_URL` | URL privada del Deploy Hook de Render |

Las credenciales no se almacenan directamente en el código fuente.

##  Ejecución local

### Requisitos previos

- .NET SDK 10.
- Docker Desktop.
- Git.

### Clonar el repositorio

```bash
git clone https://github.com/LuisDavidMV12/ProyectoFinalDevOps.git
```

### Entrar en el proyecto

```bash
cd ProyectoFinalDevOps
```

### Restaurar dependencias

```bash
dotnet restore
```

### Ejecutar las pruebas

```bash
dotnet test ProyectoFinalDevOps.Tests/ProyectoFinalDevOps.Tests.csproj
```

### Ejecutar la aplicación

```bash
dotnet run --project ProyectoFinalDevOps.Api
```

La aplicación estará disponible en la dirección local indicada por ASP.NET Core en la terminal.

##  Objetivos alcanzados

- Desarrollo de una aplicación web utilizando ASP.NET Core.
- Implementación de pruebas unitarias automatizadas.
- Creación de una imagen Docker mediante un Dockerfile multi-stage.
- Publicación del código fuente en un repositorio público de GitHub.
- Automatización de procesos mediante GitHub Actions.
- Publicación de imágenes Docker en Docker Hub.
- Despliegue de la aplicación en Render.
- Implementación de un flujo CI/CD que integra las diferentes herramientas.

##  Autor

**Luis David Moreta Valenzuela**

Estudiante de Desarrollo de Software – ITLA.

**Repositorio:** https://github.com/LuisDavidMV12/ProyectoFinalDevOps

**Aplicación:** https://proyectofinaldevops-v2nf.onrender.com/

---

*Proyecto académico desarrollado como parte de la práctica final de DevOps.*
