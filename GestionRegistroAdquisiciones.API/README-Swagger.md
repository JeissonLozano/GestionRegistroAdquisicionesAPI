# 📚 Configuración de Swagger en la API de Gestión de Adquisiciones

## 🎯 Descripción

Esta API está configurada con **Swagger/OpenAPI** para proporcionar documentación interactiva y pruebas de endpoints en tiempo real.

## 🚀 Acceso a Swagger

### **URL de Acceso**
- **Swagger UI**: `http://localhost:5195/swagger`
- **JSON de la API**: `http://localhost:5195/swagger/v1/swagger.json`

### **Configuración del Puerto**
El puerto por defecto es **5195** según la configuración en `launchSettings.json`.

## 🔧 Características Configuradas

### **1. Documentación Automática**
- ✅ **Comentarios XML**: Generación automática de documentación desde comentarios del código
- ✅ **Atributos Swagger**: Uso de `[SwaggerOperation]`, `[SwaggerResponse]`, `[SwaggerTag]`
- ✅ **Validaciones**: Documentación de códigos de respuesta HTTP
- ✅ **Parámetros**: Descripción detallada de parámetros de entrada

### **2. Interfaz de Usuario Mejorada**
- ✅ **Tags organizados**: Endpoints agrupados por controlador
- ✅ **Operaciones expandibles**: Cada endpoint muestra información detallada
- ✅ **Filtros**: Búsqueda y filtrado de endpoints
- ✅ **Duración de requests**: Muestra tiempo de respuesta
- ✅ **Try it out**: Pruebas directas desde la interfaz

### **3. Configuraciones Avanzadas**
- ✅ **Esquemas personalizados**: Mapeo de tipos DateTime y decimal
- ✅ **Operaciones con tags**: Agrupación automática por controlador
- ✅ **Respuestas tipadas**: Documentación de tipos de retorno
- ✅ **Validaciones de entrada**: Restricciones de parámetros

## 📋 Endpoints Documentados

### **🔹 Adquisiciones (`/api/adquisiciones`)**
| Método | Endpoint | Descripción | Tags |
|--------|----------|-------------|------|
| `POST` | `/` | Crear nueva adquisición | Adquisiciones |
| `GET` | `/` | Obtener todas las adquisiciones | Adquisiciones |
| `GET` | `/{id}` | Obtener adquisición por ID | Adquisiciones |
| `PUT` | `/{id}` | Modificar adquisición existente | Adquisiciones |
| `PUT` | `/{id}/desactivar` | Desactivar adquisición | Adquisiciones |

### **🔹 Historial (`/api/historial`)**
| Método | Endpoint | Descripción | Tags |
|--------|----------|-------------|------|
| `GET` | `/{adquisicionId}` | Obtener historial de cambios | Historial |

## 🛠️ Uso de Swagger

### **1. Navegación**
- **Tags**: Usa los tags para filtrar endpoints por categoría
- **Búsqueda**: Utiliza el campo de búsqueda para encontrar endpoints específicos
- **Expansión**: Haz clic en cada endpoint para ver detalles completos

### **2. Pruebas de Endpoints**
- **Try it out**: Haz clic en el botón "Try it out" de cualquier endpoint
- **Parámetros**: Completa los parámetros requeridos
- **Ejecución**: Haz clic en "Execute" para probar el endpoint
- **Respuesta**: Revisa la respuesta, códigos de estado y tiempo de ejecución

### **3. Documentación**
- **Modelos**: Revisa los esquemas de datos en la sección "Schemas"
- **Respuestas**: Consulta los códigos de respuesta HTTP documentados
- **Ejemplos**: Usa los ejemplos proporcionados para entender el formato de datos

## 🔍 Configuración Técnica

### **Dependencias**
```xml
<PackageReference Include="Swashbuckle.AspNetCore" Version="7.0.0" />
<PackageReference Include="Swashbuckle.AspNetCore.Annotations" Version="7.0.0" />
```

### **Configuración en Program.cs**
```csharp
// Configuración de Swagger
builder.Services.AddSwaggerGen(cfg =>
{
    cfg.SwaggerDoc("v1", new OpenApiInfo { ... });
    cfg.EnableAnnotations();
    cfg.IncludeXmlComments(xmlPath);
    // ... más configuraciones
});

// Pipeline de Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(cfg => { ... });
}
```

### **Generación de Documentación XML**
```xml
<PropertyGroup>
    <GenerateDocumentationFile>true</GenerateDocumentationFile>
    <NoWarn>$(NoWarn);1591</NoWarn>
</PropertyGroup>
```

## 📝 Mejores Prácticas Implementadas

### **1. Documentación de Controladores**
- ✅ Comentarios XML descriptivos para cada método
- ✅ Atributos `[SwaggerOperation]` con resúmenes claros
- ✅ Atributos `[SwaggerResponse]` para códigos de estado
- ✅ Atributos `[SwaggerTag]` para agrupación

### **2. Validaciones de Entrada**
- ✅ Atributos `[Range]` para validación de parámetros
- ✅ Restricciones de tipo en rutas (`{id:int}`)
- ✅ Validaciones de negocio documentadas

### **3. Respuestas HTTP**
- ✅ Códigos de estado apropiados (200, 201, 204, 400, 404, 500)
- ✅ Tipos de respuesta documentados
- ✅ Mensajes de error descriptivos

## 🚨 Solución de Problemas

### **Problema**: Swagger no se muestra
**Solución**: Verifica que estés en modo Development y accedas a `/swagger`

### **Problema**: Documentación XML no aparece
**Solución**: Asegúrate de que `GenerateDocumentationFile` esté en `true`

### **Problema**: Endpoints no aparecen
**Solución**: Verifica que los controladores tengan atributos `[ApiController]` y `[Route]`

## 🔮 Próximas Mejoras

- [ ] **Autenticación**: Integrar JWT tokens en Swagger
- [ ] **Ejemplos**: Agregar ejemplos de request/response
- [ ] **Validaciones**: Implementar FluentValidation con Swagger
- [ ] **Rate Limiting**: Documentar límites de uso
- [ ] **Webhooks**: Documentar endpoints de webhooks si se implementan

---

## 📞 Soporte

Para problemas o mejoras relacionadas con Swagger, contacta al equipo de desarrollo:
- **Email**: desarrollo@empresa.com
- **Documentación**: [https://empresa.com/desarrollo](https://empresa.com/desarrollo) 