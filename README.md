# Aplicación Registro Estudiantes - Prueba técnica 

## Resumen de la Aplicación

Aplicación de tipo Cliente-Servidor desarrollada con **.NET 8** y **Angular 20**.
Objetivo: implementar un sistema para registrar a estudiantes.
Funciones: permite registrarse, iniciar sesión e inscribir materias bajo el conjunto de reglas de negocio.
---

## Reglas de negocio
1.  Realizar un CRUD que le permita a un usuario realizar un registro en l铆nea.
2.  El estudiante se adhiere a un programa de créditos.
3.  Existen 10 materias.
4.  Cada materia equivale a 3 créditos.
5.  El estudiante solo podrá seleccionar 3 materias.
6.  Hay 5 profesores que dictan 2 materias cada uno.
7.  El estudiante no podrá tener clases con el mismo profesor.
8.  Cada estudiante puede ver en línea los registros de otros estudiantes.
9.  El estudiante podría ver solo el nombre de los alumnos con quienes compartirá cada clase.

---

## Arquitectura y Puntos a Destacar

### Backend (.NET 8)

* **Arquitectura Limpia (Clean Architecture)**: Se separaron las responsabilidades del sistema en capas (`Domain`, `Application`, `Infrastructure`, `Presentation`).      
* **Contratos de Datos con DTOs y AutoMapper**: Se utiliza el patron DTO (Data Transfer Object) para crear "contratos" de API explícitos, enviando solo la información necesaria. El mapeo entre entidades y DTOs se gestiona de forma eficiente y automática con **AutoMapper**.
* **Patron CQRS con MediatR**: La lógica de negocio está aislada en `Commands` y `Queries`.
* **Unit of Work y Repositorio**: Se abstrajo el acceso a datos para centralizar la gestión de la base de datos.
* **Manejo de Errores Global**: Un `Middleware` personalizado captura excepciones no controladas.
* **Data Seeding con Bogus**: El API puebla automáticamente la base de datos con datos de prueba realistas.

### Frontend (Angular 20)

* **Arquitectura Standalone**: Se utiliza la arquitectura de componentes `standalone` más reciente.
* **Formularios Reactivos**: Manejo robusto del estado del formulario y validaciones.
* **autenticación Segura**: Uso de **Route Guards** y un **HTTP Interceptor** para gestionar el ciclo de vida de los tokens (JWT y Refresh) y proteger las rutas.
* **Alias de Rutas (`tsconfig.json`)**: Se configuraron alias para importaciones limpias (`@features`, `@shared`).
* **Interfaz Atractiva**: Se utiliza **Angular Material** para construir una interfaz de usuario intuitiva.

### JWT Autenticacion

### SQL Server

---

## Configuración  de la Base de Datos

**1. Cadena de Conexión **
	Esta se conecta al servidor sql Server local. Asegurarse de configurar primero los datos de conexión a la BD.

**2. Base de Datos/tablas**

	Por defecto al iniciar el bancked se creará la BD y tablas. Pero de igual manera se deja el script de la correspondiente creación.
	
---

## Iniciar el Proyecto


**1. Clonar el Repositorio**

git clone https://github.com/vcarolina570/Prueba_RegistroEstudiantes.git


**2. Ejecutar el Backend (.NET API)**

* Navega a la carpeta del proyecto API desde una terminal.

	cd RegistroEstudiantes/RegsitroEstudiantes.Presentation.API

* Ejecuta el comando para iniciar el API.

   dotnet run

    
* **Observa la URL** en la que está escuchando la API. Por ejemplo: `https://localhost:5283`.

**3. Configurar y ejecutar el Frontend (Angular)**

* en otra terminal ir a la carpeta del proyecto Angular.
  
    cd RegistroEstudiantes/RegistroEstudiantes.UI
    
* **Paso de configuración**:
    En el archivo RegistroEstudiantes.UI/src/app/environments/environment.ts busca la propiedad `apiUrl` y **asegúrate de que su valor coincida exactamente con la URL del backend** del paso anterior.
      
* Instalar las dependencias (solo la primera vez).
  
    npm install
    
* Levantar el servidor de desarrollo.

    ng serve
    
**4. Acceder a la Aplicación**

* Abrir el navegador e ir a http://localhost:4200
* Para usar la aplicación, inicia sesión creando una cuenta o utiliza las credenciales por defecto:
    * **Usuario**: prueba@gmail.com
    * **Contraseña**: 123456
 
 ---

