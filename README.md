# Nombre de tu proyecto de .NET

Breve descripción de tu proyecto. ¿Qué hace y cuál es su propósito?

## Características

* Lista de las principales características o funcionalidades de la API.
* Ejemplo: Autenticación de usuarios con JWT.
* Ejemplo: Gestión de productos (CRUD).
* Ejemplo: Integración con base de datos SQL Server.

## Tecnologías Utilizadas

* **.NET Core / .NET 8**: Framework principal para el desarrollo de la API.
* **Entity Framework Core**: ORM para la gestión de la base de datos.
* **SQL Server**: Base de datos utilizada.
* **Swagger / OpenAPI**: Para la documentación interactiva de la API.

## Requisitos Previos

* [**SDK de .NET 8**](https://dotnet.microsoft.com/download/dotnet/8.0) o superior.
* Un editor de código como **Visual Studio Code** o **Visual Studio 2022**.
* **SQL Server** o **SQL Server Express** instalado y configurado.

## Instrucciones de Instalación

1.  **Clona el repositorio**:
    ```bash
    git clone [https://github.com/tu-usuario/tu-repositorio.git](https://github.com/tu-usuario/tu-repositorio.git)
    ```
2.  **Navega al directorio del proyecto**:
    ```bash
    cd NombreDeTuProyecto
    ```
3.  **Configura la base de datos**:
    * Abre el archivo `appsettings.json` y actualiza la cadena de conexión (`DefaultConnection`) con tus credenciales.
    * Abre la terminal y aplica las migraciones para crear la base de datos:
    ```bash
    dotnet ef database update
    ```

## Uso

Para ejecutar la aplicación, usa el siguiente comando en la terminal:

```bash
dotnet run
