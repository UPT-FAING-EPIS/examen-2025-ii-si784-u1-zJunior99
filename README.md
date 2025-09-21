# Apuestas Deportivas App

## Descripción
La aplicación de Apuestas Deportivas permite a los usuarios realizar apuestas en eventos deportivos en tiempo real. Los usuarios pueden gestionar su saldo, visualizar resultados y estadísticas, y recibir notificaciones sobre cambios en cuotas y resultados.

## Objetivos
- Proporcionar una plataforma segura y transparente para apuestas deportivas.
- Permitir a los usuarios realizar apuestas en tiempo real y pre-partido.
- Facilitar la gestión de saldo y el historial de apuestas.

## Estructura del Proyecto
El proyecto está dividido en tres partes principales:

1. **Backend**: Implementado en .NET Core, incluye la lógica de negocio, controladores, modelos y servicios.
2. **Frontend**: Desarrollado con React, proporciona la interfaz de usuario para interactuar con la aplicación.
3. **Infraestructura**: Configuración de la infraestructura en la nube utilizando Terraform.

## Funcionalidades Principales
- Registro e inicio de sesión de usuarios.
- Catálogo de eventos deportivos.
- Visualización de cuotas y tipos de apuestas.
- Realización de apuestas en tiempo real.
- Gestión de saldo: depósitos y retiros.
- Historial de apuestas y resultados.
- Panel de usuario y panel de administración.

## Tecnologías Utilizadas
- **Backend**: .NET Core, SQL Server/PostgreSQL, JWT para autenticación.
- **Frontend**: React, WebSockets para actualizaciones en tiempo real.
- **Infraestructura**: Terraform para IaC, GitHub Actions para CI/CD.

## Instalación
Para ejecutar el proyecto localmente, siga estos pasos:

1. Clonar el repositorio:
   ```
   git clone <url-del-repositorio>
   cd apuestas-deportivas-app
   ```

2. Configurar el backend:
   - Navegar a la carpeta `backend` y restaurar las dependencias:
     ```
     cd backend
     dotnet restore
     ```

3. Configurar el frontend:
   - Navegar a la carpeta `frontend` y instalar las dependencias:
     ```
     cd frontend
     npm install
     ```

4. Ejecutar el backend:
   ```
   dotnet run
   ```

5. Ejecutar el frontend:
   ```
   npm start
   ```

## Contribuciones
Las contribuciones son bienvenidas. Por favor, abra un issue o un pull request para discutir cambios.

## Licencia
Este proyecto está bajo la Licencia MIT. Consulte el archivo LICENSE para más detalles.