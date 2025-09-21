# Infraestructura de la Aplicación de Apuestas Deportivas

Este directorio contiene la configuración de la infraestructura necesaria para desplegar la aplicación de apuestas deportivas en la nube. A continuación se describen los archivos y su propósito:

## Archivos de Terraform

- **main.tf**: Este archivo contiene la configuración principal de Terraform, donde se definen los recursos de infraestructura que se desplegarán en la nube, como servidores, bases de datos y redes.

- **variables.tf**: En este archivo se definen las variables que se utilizarán en la configuración de Terraform. Esto permite personalizar la infraestructura sin modificar el código principal.

- **outputs.tf**: Este archivo define las salidas de la configuración de Terraform, que pueden incluir información útil como direcciones IP, nombres de recursos y otros datos relevantes que se generen al desplegar la infraestructura.

## Consideraciones

Asegúrate de tener configuradas las credenciales necesarias para acceder a tu proveedor de nube y de seguir las mejores prácticas de seguridad al manejar la infraestructura.