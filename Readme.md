# 📌 Sistema de Gestión de Adquisiciones - Backend

Este proyecto es una **API REST** desarrollada con **.NET 9 y MediatR**, que permite gestionar adquisiciones y su historial de modificaciones.  
El sistema está diseñado con **arquitectura limpia** y usa una **base de datos en memoria** para pruebas rápidas.

---

## 🚀 Tecnologías Utilizadas
- **.NET 9**
- **C#**
- **MediatR** (Manejo de CQRS)
- **Entity Framework Core** (Base de datos en memoria)
- **Swagger/OpenAPI** (Documentación interactiva de la API)
- **InMemoryDatabase** (Persistencia de datos en memoria)
- **DDD** (Diseño orientado al dominio)

---

## 📂 Estructura del Proyecto
```
📂 GestionRegistroAdquisiciones.sln
│
├── 📂 GestionRegistroAdquisiciones.API       # Capa de Presentación (Web API)
│   ├── 📂 Controladores              # Endpoints de Adquisiciones e Historial
│   ├── 📄 Program.cs                 # Configuración de la API y Swagger
│   ├── 📄 README-Swagger.md          # Documentación específica de Swagger
│
├── 📂 GestionRegistroAdquisiciones.Aplicacion # Capa de Aplicación (Casos de Uso)
│   ├── 📂 CasosDeUso                 # Handlers de MediatR
│
├── 📂 GestionRegistroAdquisiciones.Dominio    # Capa de Dominio (Reglas de Negocio)
│   ├── 📂 Entidades                  # Modelos y Lógica de Negocio
│   ├── 📂 Interfaces                  # Contratos de Servicios y Repositorios
│
├── 📂 GestionRegistroAdquisiciones.Infraestructura # Capa de Infraestructura (Persistencia)
│   ├── 📂 Persistencia               # Contexto de Base de Datos y Configuración
│   ├── 📂 Repositorios               # Implementaciones de los repositorios
│
├── 📄 README.md                      # Documentación del Proyecto
```

---

## 📦 Instalación y Configuración

### **1️⃣ Requisitos Previos**
- **.NET 9 SDK** instalado en tu máquina.
- **Visual Studio / Visual Studio Code**.
- **Postman o Swagger** para probar la API.

### **2️⃣ Clonar el Repositorio**
```sh
git clone https://github.com/titoespitia/GestionRegistroAdquisicionesBackend.git
cd gestion-adquisiciones
```

### **3️⃣ Restaurar Dependencias**
```sh
dotnet restore
```

### **4️⃣ Ejecutar la Aplicación**
```sh
dotnet run --project GestionRegistroAdquisiciones.API
```

> **Nota:** Se ejecutará en `http://localhost:5195` por defecto.

---

## 🔍 Documentación con Swagger

### **📚 Acceso a Swagger**
- **URL**: `http://localhost:5195/swagger`
- **Características**: Documentación interactiva, pruebas de endpoints, esquemas de datos

### **✨ Funcionalidades de Swagger**
- ✅ **Documentación automática** desde comentarios XML
- ✅ **Interfaz interactiva** para probar endpoints
- ✅ **Validaciones de entrada** documentadas
- ✅ **Códigos de respuesta HTTP** explicados
- ✅ **Agrupación por tags** (Adquisiciones, Historial)
- ✅ **Esquemas de datos** detallados

### **📖 Documentación Detallada**
Para información completa sobre Swagger, consulta: [README-Swagger.md](GestionRegistroAdquisiciones.API/README-Swagger.md)

---

## 📖 Endpoints Disponibles
### **🔹 Adquisiciones**
| Método  | Endpoint                     | Descripción |
|---------|------------------------------|-------------|
| `POST`  | `/api/adquisiciones`         | Crear una adquisición |
| `GET`   | `/api/adquisiciones`         | Obtener todas las adquisiciones |
| `GET`   | `/api/adquisiciones/{id}`    | Obtener una adquisición por ID |
| `PUT`   | `/api/adquisiciones/{id}`    | Modificar una adquisición |
| `PUT`| `/api/adquisiciones/{id}/desactivar`    | Desactivar una adquisición |

### **🔹 Historial**
| Método  | Endpoint                          | Descripción |
|---------|-----------------------------------|-------------|
| `GET`   | `/api/historial/{adquisicionId}` | Obtener historial de cambios de una adquisición |

---

## 🔧 Configuración Adicional
### **🛠️ Base de Datos en Memoria**
El proyecto utiliza **InMemoryDatabase** para pruebas rápidas. Los datos de prueba se cargan automáticamente en la inicialización.

📌 **Para modificar la data semilla**, edita el archivo:  
📂 GestionRegistroAdquisiciones.Infraestructura  
│── 📂 Persistencia  
│   ├── 📄 InicializadorBaseDatos.cs  

### **📚 Swagger y Documentación**
- **Generación automática** de documentación desde comentarios XML
- **Atributos Swagger** para documentación enriquecida
- **Validaciones de entrada** con restricciones de tipo
- **Respuestas HTTP** documentadas con códigos de estado

---

## 📋 Pruebas con Swagger
1️⃣ Ejecuta la aplicación con `dotnet run --project GestionRegistroAdquisiciones.API`.  
2️⃣ Abre tu navegador y ve a:  
   👉 [`http://localhost:5195/swagger`](http://localhost:5195/swagger)  
3️⃣ Prueba los endpoints directamente desde la interfaz de Swagger.

### **🎯 Ventajas de Swagger**
- **Documentación siempre actualizada** con el código
- **Pruebas interactivas** sin necesidad de herramientas externas
- **Esquemas de datos** generados automáticamente
- **Validaciones de entrada** visibles y documentadas
- **Códigos de respuesta** explicados para cada endpoint

---

## 🚀 Características Destacadas

### **🏗️ Arquitectura Limpia**
- ✅ Separación clara de responsabilidades
- ✅ Inversión de dependencias
- ✅ Patrón CQRS con MediatR
- ✅ Entidades de dominio bien modeladas

### **📊 Gestión de Datos**
- ✅ CRUD completo de adquisiciones
- ✅ Historial automático de cambios
- ✅ Validaciones de negocio robustas
- ✅ Auditoría completa de modificaciones

### **🔍 Documentación y Testing**
- ✅ Swagger/OpenAPI integrado
- ✅ Documentación automática desde código
- ✅ Interfaz interactiva para pruebas
- ✅ Esquemas de datos detallados

---

## 🔮 Próximas Mejoras

- [ ] **Autenticación JWT** con Swagger
- [ ] **Validaciones FluentValidation** integradas
- [ ] **Rate Limiting** y throttling
- [ ] **Logging estructurado** con Serilog
- [ ] **Métricas y monitoreo** con Prometheus
- [ ] **Tests unitarios** completos
- [ ] **Tests de integración** con TestServer
