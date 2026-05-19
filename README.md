# Nuevo Reto Bootcamp 2 - NTT DATA Salesforce

Solución técnica para el proceso de selección del Bootcamp Salesforce de NTT DATA. El proyecto implementa una arquitectura Cliente/Servicio distribuyendo la responsabilidad en un backend RESTful y un frontend SPA (Single Page Application).

## 🚀 Tecnologías Utilizadas

- **Back-end:** C# .NET 8 (Web API)
- **Front-end:** Angular 21 (Standalone Components)
- **API de Datos:** [Random User Generator](https://randomuser.me/documentation)

## 🏗️ Arquitectura y Decisiones de Ingeniería

Para asegurar que la solución no solo cumpla con la especificación funcional, sino que también demuestre principios de buena ingeniería, se tomaron las siguientes decisiones en el Back-end:

1. **Patrón Repositorio e Inyección de Dependencias:** Se desacopló la lógica de consumo de la API externa utilizando una interfaz (`IPersonaRepository`). Esto permite que, si en el futuro se requiere cambiar la fuente de datos a una base de datos física (ej. SQL Server o MySQL), el controlador no sufra modificaciones, respetando el principio de Abierto/Cerrado (Open/Closed Principle).
2. **Uso de DTOs (Data Transfer Objects):** La API externa retorna un JSON profundamente anidado. El backend procesa esta información y expone un objeto de respuesta limpio y aplanado (`PersonaResponse`), entregando al frontend estrictamente los campos solicitados, optimizando el payload.
3. **Manejo de Datos Seguros:** Se implementó lógica de mapeo para asegurar que la API retorne cadenas de texto vacías en lugar de valores `null` cuando un dato no está presente, garantizando un consumo predecible en el cliente.
4. **Desacoplamiento de CORS:** El consumo hacia la API externa se realiza en el servidor, evitando exponer llamadas complejas en el cliente y sorteando restricciones de políticas de origen en navegadores.

## 👨‍💻 Experiencia con las Tecnologías

A lo largo de mi trayectoria como desarrollador Full Stack, he mantenido un enfoque constante en la construcción de soluciones integrales. Tengo experiencia consolidada utilizando **C# .NET** para el diseño de APIs robustas, aplicando patrones de diseño, inyección de dependencias y manipulación de datos. 

Complemento este desarrollo del lado del servidor con **Angular**, framework con el que estoy familiarizado para la creación de interfaces de usuario dinámicas, responsivas y modulares, gestionando eficientemente el estado y la reactividad a través de servicios y observables. La combinación de .NET y Angular me permite tener una visión completa del ciclo de vida del dato, desde su extracción y procesamiento hasta su visualización final optimizada en el navegador.

## ⚙️ Instrucciones de Ejecución

### 1. Despliegue del Back-end (.NET)
1. Abrir una terminal en la raíz del proyecto backend.
2. Restaurar las dependencias e iniciar el servidor utilizando el perfil HTTP de Kestrel:
   ```bash
   dotnet run --launch-profile "http"