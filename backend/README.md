# Apuestas Deportivas App - Backend

Este documento proporciona una visión general del backend de la aplicación de apuestas deportivas en línea. El backend está construido utilizando .NET Core y proporciona una API RESTful para gestionar usuarios, eventos deportivos, apuestas y saldos.

## Estructura del Proyecto

El backend se organiza en varias carpetas que contienen controladores, modelos, servicios y repositorios:

- **Controllers**: Contiene los controladores que manejan las solicitudes HTTP.
  - `AuthController.cs`: Maneja el registro e inicio de sesión de usuarios.
  - `EventsController.cs`: Gestiona las operaciones relacionadas con eventos deportivos.
  - `BetsController.cs`: Maneja las apuestas de los usuarios.
  - `BalanceController.cs`: Gestiona las operaciones de saldo de los usuarios.
  - `ReportsController.cs`: Genera reportes de apuestas y movimientos.

- **Models**: Define las clases que representan las entidades del sistema.
  - `User.cs`: Representa a un usuario en el sistema.
  - `Event.cs`: Representa un evento deportivo.
  - `Bet.cs`: Representa una apuesta realizada por un usuario.
  - `Balance.cs`: Representa el saldo de un usuario.

- **Services**: Contiene la lógica de negocio de la aplicación.
  - `AuthService.cs`: Maneja la lógica de autenticación.
  - `EventService.cs`: Gestiona la lógica relacionada con eventos deportivos.
  - `BetService.cs`: Maneja la lógica de las apuestas.
  - `BalanceService.cs`: Gestiona la lógica del saldo de los usuarios.
  - `ReportService.cs`: Genera reportes.

- **Repositories**: Maneja la persistencia de datos.
  - `UserRepository.cs`: Maneja los datos de usuarios.
  - `EventRepository.cs`: Maneja los datos de eventos.
  - `BetRepository.cs`: Maneja los datos de apuestas.
  - `BalanceRepository.cs`: Maneja los datos de saldo.

- **Websockets**: Contiene las clases que gestionan las conexiones WebSocket para actualizaciones en tiempo real.
  - `OddsHub.cs`: Gestiona las conexiones para actualizaciones de cuotas.
  - `ResultsHub.cs`: Gestiona las conexiones para actualizaciones de resultados.

- **Program.cs**: Punto de entrada de la aplicación.
- **Startup.cs**: Configura los servicios y middleware de la aplicación.

## Configuración

La configuración de la aplicación se encuentra en el archivo `appsettings.json`, donde se definen las cadenas de conexión a la base de datos y configuraciones de JWT.

## Ejecución

Para ejecutar el backend, asegúrate de tener instalado .NET Core. Luego, puedes compilar y ejecutar la aplicación utilizando los siguientes comandos:

```bash
dotnet build
dotnet run
```

## Pruebas

Se recomienda implementar pruebas unitarias y de integración para asegurar la calidad del código. 

## Contribuciones

Las contribuciones son bienvenidas. Por favor, abre un issue o un pull request para discutir cambios o mejoras.

## Licencia

Este proyecto está bajo la Licencia MIT.