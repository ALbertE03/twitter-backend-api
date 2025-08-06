# Twitter Backend API 

Una API  similar a Twitter construida con .NET 9, que incluye autenticación JWT, gestión de tweets y documentación completa con Swagger.

## 🚀 Características

- **Autenticación segura** con JWT y Refresh Tokens
- **Gestión completa de tweets** (crear, leer, actualizar, eliminar)
- **Sistema de likes** para tweets
- **Tweets en tendencia** basados en popularidad
- **Documentación completa** con Swagger UI
- **Validación robusta** de datos
- **Paginación** para mejor rendimiento
- **CORS configurado** para desarrollo frontend
- **Base de datos en memoria** para pruebas rápidas

## 🛠️ Tecnologías Utilizadas

- **.NET 9** - Framework principal
- **Entity Framework Core** - ORM con base de datos en memoria
- **JWT Bearer Authentication** - Autenticación segura
- **BCrypt** - Hash de contraseñas
- **Swagger/OpenAPI** - Documentación interactiva
- **FluentValidation** - Validación de datos

## 📋 Requisitos

- .NET 9 SDK
- Un editor compatible (Visual Studio, VS Code, Rider)

## 🏃‍♂️ Ejecutar el Proyecto

1. **Clonar el repositorio**
   ```bash
   git clone <tu-repositorio>
   cd TwitterBackend
   ```

2. **Restaurar dependencias**
   ```bash
   dotnet restore
   ```

3. **Ejecutar la aplicación**
   ```bash
   dotnet run
   ```

4. **Abrir Swagger UI**
   - Navega a: `http://localhost:5124`
   - La documentación interactiva se abrirá automáticamente

## 🔐 Autenticación

### Usuarios de Prueba Incluidos

| Email | Contraseña | Rol |
|-------|------------|-----|
| `admin@twitter.com` | `Admin123!` | Admin |
| `test@twitter.com` | `User123!` | User |

### Flujo de Autenticación

1. **Registro/Login**: Obtén un token JWT
2. **Autorización**: Incluye el header `Authorization: Bearer <token>`
3. **Renovación**: Usa el refresh token cuando expire el JWT

### Ejemplo de uso:

```bash
# 1. Login
curl -X POST "http://localhost:5124/api/auth/login" 
  -H "Content-Type: application/json" 
  -d '{
    "email": "test@twitter.com",
    "password": "User123!"
  }'

# 2. Usar el token en requests protegidos
curl -X GET "http://localhost:5124/api/tweets" 
  -H "Authorization: Bearer TU_TOKEN_AQUI"
```

## 📖 Documentación de la API

### 🔍 Swagger UI
Accede a la documentación interactiva en: `http://localhost:5124`

### 📁 Endpoints Principales

#### **Autenticación (`/api/auth`)**
- `POST /register` - Registrar nuevo usuario
- `POST /login` - Iniciar sesión
- `POST /refresh-token` - Renovar token
- `POST /logout` - Cerrar sesión
- `POST /change-password` - Cambiar contraseña
- `GET /me` - Información del usuario actual
- `GET /check-email/{email}` - Verificar email disponible
- `GET /check-username/{username}` - Verificar username disponible

#### **Tweets (`/api/tweets`)**
- `GET /` - Obtener todos los tweets (paginado)
- `GET /{id}` - Obtener tweet específico
- `POST /` - Crear nuevo tweet
- `PUT /{id}` - Actualizar tweet
- `DELETE /{id}` - Eliminar tweet
- `POST /{id}/like` - Like/Unlike tweet
- `GET /trending` - Tweets en tendencia

## 🧪 Pruebas con archivo .http

Incluye un archivo `API_Examples.http` con ejemplos listos para usar en VS Code o herramientas similares.

## 🛡️ Seguridad

- **Passwords hasheados** con BCrypt (12 rounds)
- **JWT con tiempo de expiración** configurable
- **Refresh tokens** para renovación segura
- **Headers de seguridad** configurados
- **CORS** configurado para desarrollo
- **Validación robusta** en todos los endpoints

## 📊 Estructura del Proyecto

```
TwitterBackend/
├── Controllers/          # Controladores de la API
│   ├── AuthController.cs     # Autenticación
│   └── TweetsController.cs   # Gestión de tweets
├── DTOs/                # Objetos de transferencia de datos
│   ├── AuthDTOs.cs          # DTOs de autenticación
│   └── TweetDTOs.cs         # DTOs de tweets
├── Models/              # Modelos de datos
│   ├── User.cs              # Modelo de usuario
│   ├── Tweet.cs             # Modelo de tweet
│   ├── Like.cs              # Modelo de like
│   └── RefreshToken.cs      # Modelo de refresh token
├── Services/            # Lógica de negocio
│   ├── AuthService.cs       # Servicio de autenticación
│   └── TokenService.cs      # Servicio de tokens
├── Data/                # Contexto de base de datos
│   └── TwitterContext.cs    # EF Core DbContext
└── Program.cs           # Configuración principal
```

## 🚀 Próximas Funcionalidades

- [ ] Seguir/No seguir usuarios
- [ ] Timeline personalizado
- [ ] Retweets
- [ ] Menciones (@usuario)
- [ ] Hashtags (#tema)
- [ ] Notificaciones en tiempo real
- [ ] Subida de imágenes
- [ ] Base de datos persistente (PostgreSQL/SQL Server)

## 🤝 Contribuir

1. Fork el proyecto
2. Crea tu rama de característica (`git checkout -b feature/nueva-caracteristica`)
3. Commit tus cambios (`git commit -m 'Añadir nueva característica'`)
4. Push a la rama (`git push origin feature/nueva-caracteristica`)
5. Abre un Pull Request

## 📄 Licencia

Este proyecto está bajo la Licencia MIT - ver el archivo [LICENSE](LICENSE) para detalles.

## 📞 Soporte

¿Tienes preguntas o necesitas ayuda?
- Abre un [Issue](../../issues)
- Revisa la documentación en Swagger UI
- Consulta los ejemplos en `API_Examples.http`

---

**¡Disfruta construyendo con esta API! 🎉** - Sistema de Autenticación Moderno 🚀

Un backend completo para una aplicación tipo Twitter construido con .NET 9, implementando **autenticación JWT obligatoria**, autorización basada en roles y características de seguridad avanzadas.

## 🚨 IMPORTANTE: AUTENTICACIÓN OBLIGATORIA

**⚠️ Solo 2 endpoints son públicos (register/login). Todo lo demás requiere JWT token.**

**Sin autenticación = Sin acceso a datos. Máxima seguridad implementada.**

## 📋 Tabla de Contenidos

- [Características](#-características)
- [Tecnologías](#-tecnologías)
- [Instalación](#-instalación)
- [Configuración](#-configuración)
- [Arquitectura](#-arquitectura)
- [Endpoints API](#-endpoints-api)
- [Flujos de Autenticación](#-flujos-de-autenticación)
- [Seguridad](#-seguridad)
- [Testing](#-testing)
- [Despliegue](#-despliegue)

## ✨ Características

### 🔐 Autenticación y Autorización
- **JWT Tokens** con acceso de corta duración (15 min)
- **Refresh Tokens** de larga duración (7 días) 
- **Autorización basada en roles** (Admin, User, Moderator)
- **Account Lockout** tras intentos fallidos
- **Secure Cookies** para refresh tokens

### 🛡️ Seguridad
- **BCrypt** para hash de contraseñas (12 salt rounds)
- **Validación robusta** de contraseñas
- **Headers de seguridad** (XSS, CSRF, etc.)
- **CORS** configurado
- **Rate limiting** básico

## 🛠️ Tecnologías

- **.NET 9** - Framework principal
- **ASP.NET Core Web API** - API REST
- **Entity Framework Core** - ORM
- **JWT Bearer Authentication** - Autenticación
- **BCrypt.Net** - Hash de contraseñas
- **Swagger/OpenAPI** - Documentación
- **Base de datos en memoria** - Para desarrollo

## 🚀 Instalación

### Prerrequisitos
- .NET 9 SDK
- Git
- Editor de código (VS Code recomendado)

### Pasos

1. **Clonar el repositorio**
```bash
git clone https://github.com/tu-usuario/twitterbackend.git
cd twitterbackend
```

2. **Restaurar dependencias**
```bash
dotnet restore
```

3. **Ejecutar la aplicación**
```bash
dotnet run
```

4. **Acceder a la documentación**
```
http://localhost:5125/swagger
```

**🔗 URLs importantes:**
- **API Base:** `http://localhost:5125/api`
- **Swagger:** `http://localhost:5125/swagger`

## ⚙️ Configuración

### appsettings.json
```json
{
  "JWT": {
    "SecretKey": "tu-clave-secreta-minimo-32-caracteres",
    "Issuer": "TwitterBackend",
    "Audience": "TwitterBackend"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information"
    }
  }
}
```

### Variables de Entorno (Producción)
```bash
JWT__SecretKey=tu-clave-super-secreta-para-produccion
ASPNETCORE_ENVIRONMENT=Production
```

## 🏗️ Arquitectura

```
TwiterBackend/
├── Controllers/          # Controladores API
│   ├── AuthController.cs    # Autenticación
│   ├── UsersController.cs   # Gestión usuarios
│   └── TweetsController.cs  # Gestión tweets
├── Services/             # Lógica de negocio
│   ├── IAuthService.cs      # Interface autenticación
│   ├── AuthService.cs       # Implementación autenticación
│   ├── ITokenService.cs     # Interface tokens
│   └── TokenService.cs      # Implementación tokens
├── Models/               # Modelos de datos
│   ├── User.cs             # Usuario
│   ├── Tweet.cs            # Tweet
│   ├── Like.cs             # Like
│   └── RefreshToken.cs     # Refresh token
├── DTOs/                 # Objetos de transferencia
│   └── AuthDTOs.cs         # DTOs de autenticación
├── Data/                 # Contexto de datos
│   └── TwitterContext.cs   # Contexto EF Core
└── Program.cs            # Punto de entrada
```

## 📡 Endpoints API

### Base URL: `http://localhost:5125/api`

**🚨 IMPORTANTE: Actualiza todas las URLs en tus pruebas**

### 🔐 Autenticación (`/auth`)

| Método | Endpoint | Descripción | Auth Requerida |
|--------|----------|-------------|----------------|
| `POST` | `/auth/register` | Registrar usuario | ❌ No (PÚBLICO) |
| `POST` | `/auth/login` | Iniciar sesión | ❌ No (PÚBLICO) |
| `GET` | `/auth/me` | Info usuario actual | ✅ Sí |
| `POST` | `/auth/refresh-token` | Renovar token | ✅ Sí |
| `POST` | `/auth/logout` | Cerrar sesión | ✅ Sí |
| `POST` | `/auth/revoke-token` | Revocar refresh token | ✅ Sí |
| `POST` | `/auth/change-password` | Cambiar contraseña | ✅ Sí |
| `GET` | `/auth/check-email/{email}` | Verificar email disponible | ✅ Sí |
| `GET` | `/auth/check-username/{username}` | Verificar username disponible | ✅ Sí |

### 📝 Tweets (`/tweets`)

| Método | Endpoint | Descripción | Auth Requerida |
|--------|----------|-------------|----------------|
| `GET` | `/tweets` | Listar tweets (paginado) | ✅ Sí |
| `GET` | `/tweets/{id}` | Obtener tweet específico | ✅ Sí |
| `POST` | `/tweets` | Crear tweet | ✅ Sí |
| `PUT` | `/tweets/{id}` | Editar tweet | ✅ Sí (autor/admin) |
| `DELETE` | `/tweets/{id}` | Eliminar tweet | ✅ Sí (autor/admin) |
| `POST` | `/tweets/{id}/like` | Like/Unlike tweet | ✅ Sí |
| `GET` | `/tweets/trending` | Tweets trending (24h) | ✅ Sí |

### 👥 Usuarios (`/users`)

| Método | Endpoint | Descripción | Auth Requerida | Rol Requerido |
|--------|----------|-------------|----------------|---------------|
| `GET` | `/users` | Listar todos los usuarios | ✅ Sí | Admin |
| `GET` | `/users/{id}` | Obtener usuario por ID | ✅ Sí | Propio/Admin |
| `GET` | `/users/profile` | Perfil del usuario actual | ✅ Sí | - |
| `PUT` | `/users/{id}` | Actualizar perfil | ✅ Sí | Propio/Admin |
| `DELETE` | `/users/{id}` | Eliminar usuario | ✅ Sí | Propio/Admin |
| `GET` | `/users/{id}/tweets` | Tweets de un usuario | ✅ Sí | - |

## 🚨 **RESUMEN DE SEGURIDAD**

### 📊 **ESTADÍSTICAS DE ENDPOINTS:**
- **Total:** 22 endpoints
- **Públicos:** 2 (solo register y login)
- **Protegidos:** 20 (requieren JWT token)
- **Protección:** 91% de endpoints protegidos

### 🔒 **ENDPOINTS PÚBLICOS (únicos 2):**
1. `POST /auth/register` - Crear cuenta nueva
2. `POST /auth/login` - Iniciar sesión

### 🛡️ **TODOS LOS DEMÁS REQUIEREN AUTENTICACIÓN:**
- ❌ **Sin token = 401 Unauthorized**
- ❌ **No se puede ver NINGÚN dato sin autenticarse**
- ✅ **Máxima seguridad implementada**

## 🔄 Flujos de Autenticación

### 1. Registro de Usuario

```mermaid
sequenceDiagram
    participant C as Cliente
    participant API as API
    participant DB as Base de Datos

    C->>API: POST /auth/register
    API->>API: Validar datos
    API->>API: Hash contraseña (BCrypt)
    API->>DB: Guardar usuario
    API->>API: Generar JWT + Refresh Token
    API->>C: Respuesta con tokens
```

### 2. Inicio de Sesión

```mermaid
sequenceDiagram
    participant C as Cliente
    participant API as API
    participant DB as Base de Datos

    C->>API: POST /auth/login
    API->>DB: Buscar usuario por email
    API->>API: Verificar contraseña (BCrypt)
    API->>API: Verificar cuenta activa
    API->>API: Generar JWT + Refresh Token
    API->>DB: Guardar refresh token
    API->>C: Respuesta con tokens
```

### 3. Operaciones Protegidas

```mermaid
sequenceDiagram
    participant C as Cliente
    participant API as API
    participant JWT as JWT Middleware

    C->>API: Request con Bearer Token
    API->>JWT: Validar JWT
    JWT->>JWT: Verificar firma y expiración
    JWT->>API: Usuario autenticado
    API->>API: Verificar autorización
    API->>C: Respuesta
```

### 4. Renovación de Token

```mermaid
sequenceDiagram
    participant C as Cliente
    participant API as API
    participant DB as Base de Datos

    C->>API: POST /auth/refresh-token
    API->>DB: Validar refresh token
    API->>API: Generar nuevo JWT
    API->>API: Generar nuevo refresh token
    API->>DB: Revocar token anterior
    API->>DB: Guardar nuevo token
    API->>C: Nuevos tokens
```

## 🛡️ Seguridad

### Validación de Contraseñas
- **Mínimo 8 caracteres**
- **Al menos 1 mayúscula**
- **Al menos 1 minúscula** 
- **Al menos 1 número**
- **Al menos 1 carácter especial** (@$!%*?&)

### Protección contra Ataques
- **Brute Force**: Bloqueo tras 5 intentos (30 min)
- **JWT Hijacking**: Tokens de corta duración
- **XSS**: Headers de seguridad
- **CSRF**: Secure cookies SameSite

### Headers de Seguridad
```
X-Content-Type-Options: nosniff
X-Frame-Options: DENY  
X-XSS-Protection: 1; mode=block
Referrer-Policy: strict-origin-when-cross-origin
Strict-Transport-Security: max-age=31536000; includeSubDomains
```

## 🧪 Testing

### ⚠️ **FLUJO OBLIGATORIO DE TESTING**

**Para probar CUALQUIER endpoint (excepto register/login):**

1. **Registro/Login primero** ✅
2. **Obtener JWT token** ✅  
3. **Usar token en Authorization header** ✅
4. **Sin token = 401 Unauthorized** ❌

### Usuarios de Prueba

**Administrador:**
```json
{
  "email": "admin@twitter.com",
  "password": "Admin123!"
}
```

**Usuario Regular:**
```json
{
  "email": "test@twitter.com", 
  "password": "User123!"
}
```

### Pruebas con cURL

**Registro:**
```bash
curl -X POST http://localhost:5125/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "username": "testuser",
    "email": "test@example.com", 
    "password": "Test123!",
    "confirmPassword": "Test123!"
  }'
```

**Login:**
```bash
curl -X POST http://localhost:5125/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "test@twitter.com",
    "password": "User123!"
  }'
```

**Crear Tweet (⚠️ REQUIERE TOKEN):**
```bash
curl -X POST http://localhost:5125/api/tweets \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer YOUR_JWT_TOKEN" \
  -d '{
    "content": "¡Mi primer tweet!"
  }'
```

**❌ SIN TOKEN = ERROR:**
```bash
curl -X GET http://localhost:5125/api/tweets
# Respuesta: 401 Unauthorized
```

### Testing con Swagger
1. Accede a `http://localhost:5125/swagger`
2. Haz login para obtener el JWT
3. Haz clic en "Authorize"
4. Ingresa: `Bearer tu_jwt_token`
5. Prueba los endpoints

### ⚠️ **RECORDATORIO IMPORTANTE:**
**SIN AUTENTICACIÓN = SIN ACCESO**. Todos los endpoints (excepto register/login) requieren token JWT válido.

## 🚀 Despliegue

### Desarrollo
```bash
dotnet run --environment Development
```

### Producción
```bash
dotnet publish -c Release
dotnet run --environment Production
```

### Docker (Opcional)
```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["TwiterBackend.csproj", "."]
RUN dotnet restore
COPY . .
RUN dotnet publish -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "TwiterBackend.dll"]
```

## 📝 Notas de Desarrollo

### Modelos Principales

**User:**
- Información básica del usuario
- Roles y permisos
- Estado de la cuenta
- Relaciones con tweets y likes

**Tweet:**
- Contenido del tweet (máx. 280 caracteres)
- Autor y fecha
- Relación con likes

**RefreshToken:**
- Token de renovación
- Información de seguridad (IP, fecha)
- Estado de revocación

### Próximas Mejoras
- [ ] Base de datos persistente (PostgreSQL/SQL Server)
- [ ] Rate limiting avanzado
- [ ] Verificación de email
- [ ] Autenticación 2FA
- [ ] Notificaciones en tiempo real
- [ ] Carga de imágenes
- [ ] Sistema de seguidores
- [ ] Búsqueda de tweets

## 🤝 Contribuir

1. Fork el proyecto
2. Crea una rama para tu feature (`git checkout -b feature/AmazingFeature`)
3. Commit tus cambios (`git commit -m 'Add some AmazingFeature'`)
4. Push a la rama (`git push origin feature/AmazingFeature`)
5. Abre un Pull Request

## 📄 Licencia

Este proyecto está bajo la Licencia MIT - ver el archivo [LICENSE](LICENSE) para detalles.

---

⭐ Si te gusta este proyecto, ¡dale una estrella!

📧 Contacto: [tu-email@example.com](mailto:tu-email@example.com)
