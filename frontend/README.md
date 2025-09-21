# Apuestas Deportivas App - Frontend

Este es el frontend de la aplicación de apuestas deportivas en línea. La aplicación permite a los usuarios registrarse, iniciar sesión, realizar apuestas en eventos deportivos y gestionar su saldo de manera segura y transparente.

## Estructura del Proyecto

El proyecto está organizado de la siguiente manera:

- **src/**: Contiene el código fuente de la aplicación.
  - **components/**: Componentes reutilizables de la interfaz de usuario.
    - `EventList.jsx`: Muestra la lista de eventos deportivos.
    - `EventDetail.jsx`: Muestra los detalles de un evento específico.
    - `BetForm.jsx`: Permite a los usuarios realizar apuestas.
    - `UserPanel.jsx`: Permite a los usuarios gestionar sus apuestas y saldo.
    - `AdminPanel.jsx`: Permite a los administradores gestionar usuarios y eventos.
  - **pages/**: Páginas de la aplicación.
    - `Home.jsx`: Página principal.
    - `Login.jsx`: Página de inicio de sesión.
    - `Register.jsx`: Página de registro de usuarios.
    - `BetsHistory.jsx`: Muestra el historial de apuestas del usuario.
    - `Balance.jsx`: Muestra el saldo del usuario.
  - **services/**: Servicios para la comunicación con el backend.
    - `api.js`: Funciones para realizar llamadas a la API del backend.
    - `websocket.js`: Funciones para manejar conexiones WebSocket.
  - `App.jsx`: Componente principal de la aplicación.
  - `index.jsx`: Punto de entrada de la aplicación.

## Instalación

Para instalar las dependencias del proyecto, ejecuta el siguiente comando en la raíz del directorio del frontend:

```
npm install
```

## Ejecución

Para ejecutar la aplicación en modo de desarrollo, utiliza el siguiente comando:

```
npm start
```

Esto iniciará la aplicación y podrás acceder a ella en `http://localhost:3000`.

## Contribución

Si deseas contribuir al proyecto, por favor sigue estos pasos:

1. Haz un fork del repositorio.
2. Crea una nueva rama (`git checkout -b feature/nueva-caracteristica`).
3. Realiza tus cambios y haz commit (`git commit -m 'Añadir nueva característica'`).
4. Haz push a la rama (`git push origin feature/nueva-caracteristica`).
5. Abre un Pull Request.

## Licencia

Este proyecto está bajo la Licencia MIT. Consulta el archivo `LICENSE` para más detalles.