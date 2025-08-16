# Sistema de Gestión de Registro de Adquisiciones

## Descripción General

Este proyecto es un **Sistema de Gestión de Registro de Adquisiciones** desarrollado para entidades públicas y privadas que requieren gestionar de manera eficiente sus procesos de adquisición de bienes y servicios. El sistema proporciona una solución completa para el registro, seguimiento y análisis de adquisiciones.

---

## Descripción del Proyecto

### Funcionalidad Principal
El sistema gestiona el registro de requerimientos de adquisiciones, recopilando información clave para cada adquisición, permitiendo consulta, creación, desactivación y modificación, destacando la preservación del historial de cada solicitud.

### Información Requerida para cada Adquisición
- **Presupuesto**: Monto asignado
- **Unidad**: Administrativa responsable
- **Tipo de Bien o Servicio**: Descripción
- **Cantidad**: Número de unidades
- **Valor Unitario**: Costo por unidad
- **Valor Total**: Costo total (calculado automáticamente)
- **Fecha de Adquisición**: Fecha de la adquisición
- **Proveedor**: Entidad proveedora
- **Documentación**: Detalles como órdenes de compra, facturas, etc.

### Ejemplo de Adquisición
- **Presupuesto**: $10.000 millones
- **Unidad**: Dirección de Medicamentos y Tecnologías en Salud
- **Tipo de Bien o Servicio**: Medicamentos
- **Cantidad**: 10.000 unidades
- **Valor Unitario**: $1.000
- **Valor Total**: $10.000.000
- **Fecha de Adquisición**: 20 de julio de 2023
- **Proveedor**: Laboratorios Bayer S.A.
- **Documentación**: Orden de compra No. 2023-07-20-001, factura No. 2023-07-20-001

---

## Funcionalidades Implementadas

### Interactividad y Funcionalidades del Sistema
- **Consulta**: Acceso fácil a información existente
- **Creación**: Registro eficiente de nuevas adquisiciones
- **Desactivación**: Posibilidad según necesidad
- **Modificación**: Edición de detalles existentes
- **Reactivación**: Restaurar adquisiciones desactivadas
- **Almacenamiento Histórico**: Registro y visualización del historial de cambios

### Características Adicionales
- **Sección de Filtros Avanzados**: Para aplicar filtros múltiples a la información
- **Lista de Elementos**: Función para mostrar lista con información relevante
- **Estadísticas Completas**: Métricas y análisis de las adquisiciones
- **Validaciones Robustas**: Asegura que los datos ingresados sean válidos
- **API REST Completa**: Endpoints para todas las funcionalidades del sistema

---

## Tecnologías Utilizadas


- **.NET 9**: Framework de desarrollo
- **C#**: Lenguaje de programación
- **MediatR**: Manejo de CQRS y patrones de comandos/queries
- **Entity Framework Core**: ORM con base de datos en memoria
- **Swagger/OpenAPI**: Documentación interactiva de la API
- **InMemoryDatabase**: Persistencia de datos en memoria
- **DDD**: Diseño orientado al dominio
- **Clean Architecture**: Arquitectura limpia con separación de responsabilidades

---

## Estructura del Proyecto

```
📂 GestionRegistroAdquisiciones.sln
│
├── 📂 GestionRegistroAdquisiciones.API       # Capa de Presentación (Web API)
│   ├── 📂 Controladores              # Endpoints de Adquisiciones e Historial
│   ├── 📄 Program.cs                 # Configuración de la API y Swagger
│
├── 📂 GestionRegistroAdquisiciones.Aplicacion # Capa de Aplicación (Casos de Uso)
│   ├── 📂 Adquisiciones
│   │   ├── 📂 Commands               # Comandos para operaciones de escritura
│   │   └── 📂 Queries                # Queries para operaciones de lectura
│
├── 📂 GestionRegistroAdquisiciones.Dominio    # Capa de Dominio (Reglas de Negocio)
│   ├── 📂 Entidades                  # Modelos y Lógica de Negocio
│   ├── 📂 Puertos                    # Contratos de Servicios y Repositorios
│   └── 📂 Servicios                  # Servicios de Dominio
│
├── 📂 GestionRegistroAdquisiciones.Infraestructura # Capa de Infraestructura (Persistencia)
│   ├── 📂 Adaptadores                # Implementaciones de repositorios
│   ├── 📂 Extensiones                # Configuración de inyección de dependencias
│   ├── 📂 Persistencia               # Contexto de Base de Datos y Configuración
│   └── 📂 Puerto                     # Interfaces de repositorios genéricos
│
├── 📄 README.md                      # Documentación del Proyecto
```

---

## Instalación y Configuración

### Requisitos Previos
- **.NET 9 SDK** instalado en tu máquina
- **Visual Studio / Visual Studio Code**
- **Postman o Swagger** para probar la API

### Clonar el Repositorio
```sh
git clone https://github.com/titoespitia/GestionRegistroAdquisicionesBackend.git
cd gestion-adquisiciones
```

### Restaurar Dependencias
```sh
dotnet restore
```

### Ejecutar la Aplicación
```sh
dotnet run --project GestionRegistroAdquisiciones.API
```

> **Nota:** Se ejecutará en `http://localhost:5195` por defecto.

---

## Documentación con Swagger

### Acceso a Swagger
- **URL**: `http://localhost:5195/swagger`
- **Características**: Documentación interactiva, pruebas de endpoints, esquemas de datos

### Funcionalidades de Swagger
- **Documentación automática** desde comentarios XML
- **Interfaz interactiva** para probar endpoints
- **Validaciones de entrada** documentadas
- **Códigos de respuesta HTTP** explicados
- **Agrupación por tags** (Adquisiciones, Historial)
- **Esquemas de datos** detallados

---

## Endpoints Disponibles

### Adquisiciones
| Método  | Endpoint                     | Descripción |
|---------|------------------------------|-------------|
| `POST`  | `/api/adquisiciones`         | Crear una adquisición |
| `GET`   | `/api/adquisiciones`         | Obtener todas las adquisiciones |
| `GET`   | `/api/adquisiciones/filtrar` | Filtrar adquisiciones con criterios múltiples |
| `GET`   | `/api/adquisiciones/estadisticas` | Obtener estadísticas completas |
| `GET`   | `/api/adquisiciones/{id}`    | Obtener una adquisición por ID |
| `PUT`   | `/api/adquisiciones/{id}`    | Modificar una adquisición |
| `PUT`   | `/api/adquisiciones/{id}/desactivar` | Desactivar una adquisición |
| `PUT`   | `/api/adquisiciones/{id}/reactivar` | Reactivar una adquisición desactivada |

### Historial
| Método  | Endpoint                          | Descripción |
|---------|-----------------------------------|-------------|
| `GET`   | `/api/historial/{adquisicionId}` | Obtener historial de cambios de una adquisición |

---

## Funcionalidades Avanzadas

### Sistema de Filtros Avanzados
El endpoint `/api/adquisiciones/filtrar` permite aplicar múltiples criterios de búsqueda:

- **Unidad Administrativa**: Filtro por texto (búsqueda parcial)
- **Tipo de Bien/Servicio**: Filtro por texto (búsqueda parcial)
- **Rango de Presupuesto**: Filtro por valor mínimo y máximo
- **Rango de Fechas**: Filtro por fecha desde y hasta
- **Proveedor**: Filtro por texto (búsqueda parcial)
- **Estado**: Filtro por adquisiciones activas o inactivas

**Ejemplo de uso:**
```
GET /api/adquisiciones/filtrar?unidadAdministrativa=Medicamentos&presupuestoMin=1000000&activo=true
```

### Estadísticas Completas
El endpoint `/api/adquisiciones/estadisticas` proporciona métricas detalladas:

- **Contadores**: Total de adquisiciones, presupuesto total, valor total
- **Promedios**: Valor unitario promedio
- **Análisis por Categoría**: Unidades administrativas, tipos de bienes, proveedores
- **Estado de Presupuesto**: Utilizado vs disponible
- **Rankings**: Top 5 unidades administrativas y proveedores por cantidad

### Validaciones de Negocio
El sistema implementa validaciones robustas:

- **Presupuesto**: No puede ser menor al valor total de la adquisición
- **Fechas**: No pueden ser futuras
- **Valores**: Cantidades y valores unitarios deben ser positivos
- **Campos Obligatorios**: Todos los campos requeridos deben estar completos
- **Longitudes**: Límites de caracteres para campos de texto

---

## Configuración Adicional

### Base de Datos en Memoria
El proyecto utiliza **InMemoryDatabase** para pruebas rápidas. Los datos de prueba se cargan automáticamente en la inicialización.

**Para modificar la data semilla**, edita el archivo:  
📂 GestionRegistroAdquisiciones.Infraestructura  
│── 📂 Persistencia  
│   ├── 📄 InicializadorBaseDatos.cs  

### Arquitectura y Patrones
- **Clean Architecture**: Separación clara de capas y responsabilidades
- **CQRS**: Separación de comandos (escritura) y queries (lectura)
- **Repository Pattern**: Abstracción del acceso a datos
- **Unit of Work**: Manejo de transacciones
- **Domain-Driven Design**: Modelado centrado en el dominio de negocio

### Swagger y Documentación
- **Generación automática** de documentación desde comentarios XML
- **Atributos Swagger** para documentación enriquecida
- **Validaciones de entrada** con restricciones de tipo
- **Respuestas HTTP** documentadas con códigos de estado

---

## Pruebas con Swagger

1. Ejecuta la aplicación con `dotnet run --project GestionRegistroAdquisiciones.API`.  
2. Abre tu navegador y ve a:  
   👉 [`http://localhost:5195/swagger`](http://localhost:5195/swagger)  
3. Prueba los endpoints directamente desde la interfaz de Swagger.

### Ventajas de Swagger
- **Documentación siempre actualizada** con el código
- **Pruebas interactivas** sin necesidad de herramientas externas
- **Esquemas de datos** generados automáticamente
- **Validaciones de entrada** visibles y documentadas
- **Códigos de respuesta** explicados para cada endpoint

---

## Características Destacadas

### Arquitectura Limpia
- Separación clara de responsabilidades entre capas
- Inversión de dependencias mediante interfaces
- Patrón CQRS con MediatR para separar comandos y queries
- Entidades de dominio bien modeladas con lógica de negocio

### Gestión de Datos
- CRUD completo de adquisiciones con validaciones
- Historial automático de cambios con auditoría completa
- Sistema de filtros avanzados para consultas complejas
- Estadísticas en tiempo real para análisis de datos
- Soft delete con posibilidad de reactivación

### Seguridad y Validaciones
- Validaciones de negocio robustas en el dominio
- Control de acceso mediante parámetros de usuario
- Auditoría completa de todas las modificaciones
- Manejo de errores con mensajes descriptivos

### Documentación y Testing
- Swagger/OpenAPI integrado con documentación automática
- Atributos de validación documentados
- Interfaz interactiva para pruebas de API
- Esquemas de datos detallados y actualizados

---

## Información de Contacto

**Desarrollador**: Jeisson Julian Lozano Ortiz  
**Email**: ing.jeissonlozano@hotmail.com  
**GitHub**: [https://github.com/JeissonLozano](https://github.com/JeissonLozano)

---

## Estado del Proyecto

**Estado Actual**: Sistema completamente funcional con backend implementado y documentado.  
**Próxima Fase**: Desarrollo del frontend para completar la aplicación web.
