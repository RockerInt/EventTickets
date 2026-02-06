# EventTickets: Sistema de Gestión de Reservas y Tickets para Eventos

## Descripción General

**EventTickets** es una aplicación web integral diseñada para la gestión completa de reservas y tickets para diversos eventos. Permite la creación y administración de eventos, la gestión de reservas de usuarios y la emisión y validación de tickets. Construida con una arquitectura moderna que separa el frontend del backend, utiliza tecnologías de vanguardia para asegurar un rendimiento óptimo y una experiencia de usuario fluida.

El proyecto está configurado para un despliegue sencillo y escalable mediante contenedores Docker, facilitando su implementación en cualquier entorno.

## Arquitectura y Diseño

La solución sigue los principios de la **Arquitectura Limpia (Clean Architecture)**, dividiendo las responsabilidades en capas bien definidas para promover un código desacoplado, mantenible y fácil de probar.

- **`WebApp.Domain`**: Contiene las entidades del negocio (Evento, Reserva, Ticket, etc.), las interfaces de los repositorios y la lógica de dominio principal. Es el núcleo de la aplicación y no depende de ninguna otra capa.
- **`WebApp.Application`**: Implementa la lógica de la aplicación y los casos de uso. Utiliza el patrón **CQRS (Command Query Responsibility Segregation)** con la ayuda de **MediatR** para separar las operaciones de escritura (Comandos) de las de lectura (Consultas).
- **`WebApp.Infrastructure`**: Proporciona la implementación de las interfaces definidas en la capa de Dominio, como los repositorios (usando **Entity Framework Core**) y otros servicios de infraestructura. Se encarga de la persistencia de datos y la comunicación con sistemas externos.
- **`WebApp.API`**: Contiene la implementación principal de la API REST que expone la lógica de negocio a través de controladores. Es el componente que interactúa directamente con las capas de aplicación e infraestructura.
- **`WebApp.Server`**: Actúa como el punto de entrada principal para la aplicación web. Este proyecto hospeda la **API REST** definida en `WebApp.API` y sirve los archivos estáticos de la aplicación de frontend de **Angular**. Es el orquestador entre el cliente y la lógica de negocio.
- **`webapp.client`**: Es la aplicación de frontend, una **Single Page Application (SPA)** desarrollada con **Angular 20**. Se comunica con el backend a través de la API REST.

### Uso de DSR.Architecture

El proyecto integra las librerías de **DSR.Architecture**, un conjunto de paquetes NuGet diseñados para acelerar el desarrollo de aplicaciones .NET siguiendo patrones de diseño robustos.

- **`Dsr.Architecture.Application`**: Proporciona clases base y utilidades para la capa de aplicación, facilitando la implementación de casos de uso y la gestión de excepciones.
- **`Dsr.Architecture.Domain`**: Ofrece entidades y interfaces base que ayudan a definir el modelo de dominio de manera consistente.
- **`Dsr.Architecture.Infrastructure.Persistence`**: Contiene implementaciones genéricas para repositorios y el patrón **Unit of Work**, simplificando el acceso a datos.
- **`Dsr.Architecture.Infrastructure.Persistence.EntityFramework`**: Proporciona una implementación específica para Entity Framework Core, agilizando la configuración del DbContext y los repositorios.
- **`Dsr.Architecture.TryCatch`**: Una utilidad para el manejo de excepciones centralizado, que permite encapsular la lógica de `try-catch` de forma limpia y reutilizable en los controladores.

## Tecnologías Principales

### Backend

- **ASP.NET Core 9.0**: Framework para construir la API REST.
- **Entity Framework Core**: ORM para la interacción con la base de datos SQLite.
- **MediatR**: Para la implementación del patrón CQRS.
- **Swagger/OpenAPI**: Para la documentación y prueba de la API.
- **DSR.Architecture**: Librerías para acelerar el desarrollo y aplicar patrones de diseño.

### Frontend

- **Angular 20**: Framework para construir la SPA.
- **TypeScript**: Lenguaje principal para el desarrollo en Angular.
- **Bootstrap**: Para el diseño y los componentes de la interfaz de usuario.

### Despliegue

- **Docker**: Para la contenerización de la aplicación.
- **Docker Compose**: Para orquestar la ejecución de la aplicación en un entorno de desarrollo.

## Estructura del Proyecto

```
.
├── src/
│   ├── API/
│   │   ├── WebApp.API/           # Punto de entrada de la API REST para la gestión de eventos y reservas.
│   │   ├── WebApp.Application/   # Implementación de casos de uso y lógica de aplicación, utilizando CQRS.
│   │   ├── WebApp.Domain/        # Definición de entidades, interfaces y reglas de negocio del dominio (Eventos, Reservas, Tickets).
│   │   └── WebApp.Infrastructure/ # Implementaciones de persistencia de datos (Entity Framework Core) y servicios de infraestructura.
│   └── Client/
│       ├── webapp.client/        # Proyecto de frontend desarrollado con Angular.
│       └── WebApp.Server/        # Servidor ASP.NET Core que hospeda la API (WebApp.API) y sirve la aplicación cliente.
└── docker-compose.yml            # Archivo para la orquestación de servicios Docker.
```

## Cómo Empezar

### Prerrequisitos

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [Node.js y npm](https://nodejs.org/)
- [Docker](https://www.docker.com/products/docker-desktop)

### Ejecución en Desarrollo

1. **Clonar el repositorio:**

    ```bash
    git clone <URL_DEL_REPOSITORIO>
    cd EventTickets
    ```

2. **Restaurar dependencias del backend:**

    ```bash
    cd src
    dotnet restore
    ```

3. **Instalar dependencias del frontend:**

    ```bash
    cd Client/webapp.client
    npm install --prefix webapp.client
    ```

4. **Ejecutar la aplicación:**

    ```bash
    cd .. 
    dotnet run --project WebApp.Server/WebApp.Server.csproj
    ```

    La aplicación estará disponible en `https://localhost:53800`.

### Ejecución con Docker

1. **Construir y ejecutar las imagenes:**
    
    Ubicado en "src"

    ```bash
    docker compose up -d --build
    ```

    La aplicación estará disponible en `http://localhost:8080`.

## Contribuciones

Las contribuciones son bienvenidas. Por favor, abre un issue o un pull request para sugerencias, mejoras o reportar problemas.

## Licencia

Este proyecto está bajo la licencia MIT.
