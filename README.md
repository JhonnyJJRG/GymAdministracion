🏢 MS-Administracion - Microservicio de Gestión Central
Este microservicio constituye el núcleo operativo del ecosistema GymMaster. Es el encargado de administrar la lógica de negocio principal del gimnasio, incluyendo el catálogo comercial (membresías), la gestión del personal técnico (entrenadores) y la información física y de contacto de los clientes (socios).

📝 Descripción
El MS-Administracion procesa la información relacional del negocio. Funciona bajo un modelo de datos estrictamente normalizado donde los perfiles operativos (Socios, Entrenadores) extienden la identidad base creada previamente en el microservicio de Seguridad (MS-Auth).

🛠️ Stack Tecnológico
Framework: .NET 8/9 (ASP.NET Core Web API).

ORM: Entity Framework Core (Code-First / Scaffold-DbContext).

Base de Datos: SQL Server (Tablas principales: Socios, Entrenadores, Membresias).

Seguridad: Autorización basada en roles (RBAC) mediante validación de JWT (Microsoft.AspNetCore.Authentication.JwtBearer).

📋 Prerrequisitos
Antes de iniciar, asegúrese de:

Tener en ejecución el microservicio MS-Auth para la generación de tokens.

Thunder Client o Postman configurado para enviar peticiones HTTP con cabeceras Authorization: Bearer <token>.

⚙️ Configuración (appsettings.json)
Es crítico que la Jwt:Key configurada aquí sea exactamente la misma que la utilizada en MS-Auth; de lo contrario, el servicio rechazará los tokens.

{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=GimnasioDB;User Id=sa;Password=TU_PASSWORD;TrustServerCertificate=True;"
  },
  "Jwt": {
    "Key": "MiClaveSuperSecretaParaElGimnasio2026",
    "Issuer": "GymBackend",
    "Audience": "GymUsers"
  }
}

📦 Inicialización de Datos e Integridad
Este servicio asume que la base de datos GimnasioDB ya ha sido creada mediante el archivo script-bdgym.sql.

[!IMPORTANT]

Dependencia de Identidad: Para registrar un Socio o Entrenador en este microservicio, el UserId enviado en el JSON de la petición debe existir previamente en la tabla Users gestionada por MS-Auth, o la base de datos retornará un error de Llave Foránea (Foreign Key Constraint).

📍 Endpoints Principales
Todos los endpoints de escritura (POST, PUT, DELETE) en este servicio están protegidos y requieren el rol de ADMIN.

Gestión de Catálogo Comercial

POST /api/membresias: Crea un nuevo plan de entrenamiento (ej. Mensual, Cuatrimestral) definiendo su precio, duración en días y beneficios.

GET /api/membresias: Lista el catálogo de planes disponibles (Acceso público/Socios).

Gestión de Personal (Staff)

POST /api/entrenadores: Registra un entrenador, vinculando un UserId con su especialidad técnica y certificaciones internacionales.

GET /api/entrenadores: Consulta el personal activo del gimnasio.

Fichas de Clientes

POST /api/socios: Da de alta el perfil físico de un usuario, incluyendo medidas antropométricas (peso, altura) y contacto de emergencia.

GET /api/socios/{id}: Obtiene la ficha detallada de un socio.

🚀 Ejecución
Para levantar este servicio, abra una nueva terminal, navegue a la carpeta del microservicio y ejecute:

cd MS-Administracion
dotnet restore
dotnet run

Puerto por defecto: http://localhost:5221.🛡️ Seguridad y Control de Acceso (RBAC)A diferencia de Auth (que emite los tokens), este microservicio consume e interpreta los tokens.
Utiliza atributos decoradores en los controladores como [Authorize(Roles = "ADMIN")] para asegurar que ningún usuario sin los privilegios correctos pueda alterar las tarifas comerciales o falsificar fichas médicas.