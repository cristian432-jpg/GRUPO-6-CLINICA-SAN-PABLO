# Clínica San Pablo – API de citas médicas

API REST hecha con C# y ASP.NET Core 10 para manejar las citas de una clínica: registrar una cita, consultarla, cambiarla, cancelarla o borrarla. Es un trabajo académico, así que la clínica, los pacientes y los médicos son inventados y no se guarda ningún dato real.

| | |
|---|---|
| 
| Curso | _(DESARROLLO DE SERVICIO WEB)_ |
| GRUPO 6
| Integrantes | _(VICTOR HUGO IBARRA LLANOS, Zair Moises Collao Taboada, CRISTIAN AIQUIPA CCACCYA, Diego Enrique Arista Babilonia )_ |


## Contenido

1. [De qué trata el proyecto](#1-de-qué-trata-el-proyecto)
2. [Qué necesitas para ejecutarlo](#2-qué-necesitas-para-ejecutarlo)
3. [Cómo ejecutarlo paso a paso](#3-cómo-ejecutarlo-paso-a-paso)
4. [Endpoints](#4-endpoints)
5. [Reglas y validaciones](#5-reglas-y-validaciones)
6. [Cómo responde cuando algo sale mal](#6-cómo-responde-cuando-algo-sale-mal)
7. [Cómo está organizado el código](#7-cómo-está-organizado-el-código)
8. [Pruebas con Postman](#8-pruebas-con-postman)
9. [Problemas que nos aparecieron al ejecutarlo](#9-problemas-que-nos-aparecieron-al-ejecutarlo)
10. [Qué no hace el proyecto](#10-qué-no-hace-el-proyecto)
11. [Equipo](#11-equipo)
12. [Repositorio](#12-repositorio)
13. [Conclusiones](#13-conclusiones)

---

## 1. De qué trata el proyecto

Imaginamos una clínica privada que todavía lleva sus citas en una agenda de papel y confirma por llamada telefónica. Con ese sistema es fácil perder un apunte, dar dos citas al mismo médico a la misma hora o no saber en qué estado quedó una cita.

La API que hicimos es el primer paso para dejar de depender de la agenda: todas las citas pasan por un mismo sitio, que revisa los datos antes de aceptarlos y avisa cuando algo no cuadra.

Para este trabajo no usamos base de datos. Todo vive en listas dentro de la memoria del programa. Mientras la API está encendida, las citas existen; cuando la apagas, se borran. Eso es lo que pedía el trabajo y lo dejamos así a propósito.

Lo que se puede hacer:

- Ver los pacientes y los médicos de ejemplo.
- Registrar una cita nueva.
- Consultar una cita o la lista completa.
- Actualizar una cita que sigue programada.
- Cancelar una cita sin borrarla (queda guardada con el estado "Cancelada").
- Eliminarla del todo.

## 2. Qué necesitas para ejecutarlo

- Windows con el **.NET 10 SDK** instalado. Para comprobarlo, abre una terminal y escribe `dotnet --version`; tiene que salir un número que empiece con 10.
- **Visual Studio Code** o Visual Studio 2022 (solo si quieres mirar el código).
- **Postman**, el programa de escritorio, para repetir las pruebas. La versión web no sirve porque no puede llegar a `localhost`.

## 3. Cómo ejecutarlo paso a paso

**La forma más fácil.** Descomprime el proyecto, entra a la carpeta `ClinicaCitasAPI` y haz doble clic en `EJECUTAR.bat`. Ese archivo hace todo: restaura las dependencias y enciende la API en `http://localhost:5000`.

**Por terminal**, si prefieres hacerlo a mano:

```
cd Clinica_SanPablo_API\ClinicaCitasAPI
dotnet restore
dotnet run --urls http://localhost:5000
```

Sabrás que arrancó cuando aparezca esta línea:

![La API arrancando en la terminal](capturas/01_terminal_api_ejecutando.png)

La terminal se queda "pensando" después de eso y es normal: la API está encendida esperando solicitudes. No la cierres mientras pruebas. Para apagarla, `Ctrl + C`.

Con la API encendida, abre en el navegador:

```
http://localhost:5000/swagger
```

Ahí aparece la documentación de Swagger con todos los endpoints, y se puede probar cada uno con el botón "Try it out". (En la captura el navegador tradujo los nombres de los métodos al español: OBTENER es GET, ELIMINAR es DELETE y PARCHE es PATCH.)

![Swagger con los 8 endpoints](capturas/02_swagger.png)

## 4. Endpoints

| Método | Ruta | Qué hace |
|---|---|---|
| GET | `/api/citas` | Lista todas las citas |
| GET | `/api/citas/{id}` | Trae una cita por su número |
| POST | `/api/citas` | Registra una cita nueva |
| PUT | `/api/citas/{id}` | Cambia los datos de una cita |
| PATCH | `/api/citas/{id}/cancelar` | Marca la cita como cancelada |
| DELETE | `/api/citas/{id}` | Borra la cita definitivamente |
| GET | `/api/citas/pacientes` | Lista los pacientes de ejemplo |
| GET | `/api/citas/medicos` | Lista los médicos de ejemplo |

Los datos de ejemplo que trae la API son:

| Pacientes | Médicos |
|---|---|
| 1 – Ana Torres | 1 – Dr. Luis Ramos (Medicina general) |
| 2 – Carlos Mendoza | 2 – Dra. Carla Ruiz (Pediatría) |
| 3 – Lucía Ramírez | 3 – Dr. Jorge Salas (Cardiología) |

Para registrar o actualizar una cita se manda este JSON. La fecha tiene que ser futura:

```json
{
  "pacienteId": 1,
  "medicoId": 1,
  "fechaHora": "2027-01-15T10:30:00",
  "motivo": "Consulta general"
}
```

## 5. Reglas y validaciones

- `pacienteId` y `medicoId` deben ser mayores que cero y corresponder a alguien que exista (del 1 al 3).
- La fecha y hora son obligatorias y tienen que ser posteriores al momento actual.
- El motivo es obligatorio y debe tener entre 5 y 200 caracteres.
- Un médico no puede tener dos citas programadas a la misma fecha y hora.
- Una cita cancelada se queda guardada, pero ya no se puede actualizar ni volver a cancelar.

## 6. Cómo responde cuando algo sale mal

| Código | Cuándo aparece |
|---|---|
| 200 | La operación salió bien (consultar, actualizar, cancelar, eliminar) |
| 201 | La cita se registró |
| 400 | Los datos no cumplen alguna regla: motivo muy corto, fecha pasada, paciente que no existe, horario ocupado… |
| 404 | La cita que se busca no existe |
| 500 | Falló algo inesperado dentro de la API |

Los errores de formato (por ejemplo un motivo vacío) los detecta solo `[ApiController]` gracias a las anotaciones del DTO. Los errores de reglas de negocio (horario ocupado, paciente inexistente) los lanza el servicio y los atrapa un middleware, que devuelve siempre un mensaje claro en JSON en vez de una pantalla de error.

## 7. Cómo está organizado el código

```
ClinicaCitasAPI/
├── Controllers/     CitasController.cs
├── Services/        ICitaService.cs, CitaService.cs
├── Models/          Cita.cs, Paciente.cs, Medico.cs
├── DTOs/            CrearCitaDto.cs
├── Middleware/      ExceptionMiddleware.cs
├── Postman/         colección y entorno para probar
├── capturas/        las imágenes de este README
├── Program.cs
└── EJECUTAR.bat
```

La idea fue separar responsabilidades:

- El **controlador** solo recibe la petición HTTP y decide qué código devolver. No toma decisiones de negocio.
- El **servicio** tiene la lógica: valida, busca, crea, cambia y guarda en las listas. Se registra como singleton en `Program.cs` para que las citas no se pierdan entre una petición y otra.
- Los **modelos** son las clases `Cita`, `Paciente` y `Medico`.
- El **DTO** define qué datos se aceptan al crear o actualizar y con qué reglas.
- El **middleware** atrapa los errores para que la API nunca responda con un error sin explicar.

## 8. Pruebas con Postman

En la carpeta `Postman/` están los dos archivos para importar:

- `ClinicaCitasAPI.postman_collection.json`
- `Entorno.local.postman_environment.json`

En Postman se importan con `Ctrl + O`. La colección trae los 8 requests numerados en el orden en que conviene ejecutarlos, y usa la variable `{{baseUrl}}` (que vale `http://localhost:5000`). Cuando se registra una cita, el propio request guarda su `id` en la variable `{{citaId}}`, así los siguientes requests (consultar, actualizar, cancelar y eliminar) trabajan sobre esa misma cita sin tener que copiar nada.

Estas son las pruebas que hicimos, en el orden en que las ejecutamos. Todas las capturas son de nuestra computadora con la API corriendo.

### Consultas iniciales

Primero la lista de médicos. Responde 200 con los datos de ejemplo.

![GET médicos, 200](capturas/04_get_medicos_200.png)

Después la lista de citas. Como acabamos de encender la API, no hay ninguna y devuelve una lista vacía.

![GET citas, lista vacía](capturas/05_get_citas_vacia_200.png)

### Registrar una cita (POST)

Registramos una cita para Ana Torres con el Dr. Luis Ramos el 15 de enero de 2027 a las 10:30. La API responde 201 y devuelve la cita con su `id` (1) y el estado "Programada".

![POST registrar cita, 201](capturas/06_post_registrar_201.png)

### Consultar la cita (GET por id)

Con el `id` guardado, pedimos la cita. Responde 200.

![GET cita por id, 200](capturas/08_get_cita_por_id_200.png)

### Actualizar la cita (PUT)

Cambiamos la cita al día 16 de enero a las 11:00, con la Dra. Carla Ruiz y el motivo "Control médico". Responde 200 con los datos nuevos.

![PUT actualizar cita, 200](capturas/09_put_actualizar_200.png)

### Cancelar la cita (PATCH)

Cancelamos la cita. No se borra: solo cambia su estado a "Cancelada".

![PATCH cancelar cita, 200](capturas/10_patch_cancelar_200.png)

### Eliminar la cita (DELETE)

Ahora sí la eliminamos del todo. La API confirma con un mensaje.

![DELETE eliminar cita, 200](capturas/11_delete_eliminar_200.png)

### Comprobar que ya no existe (404)

Para confirmar que se borró de verdad, volvimos a pedir la misma cita. Esta vez responde 404 con el mensaje "No se encontró la cita con ID 1."

![GET cita eliminada, 404](capturas/12_get_cita_eliminada_404.png)

## 9. Problemas que nos aparecieron al ejecutarlo

Por si a alguien más le pasa lo mismo:

**Texto rojo sobre `profile.ps1` al abrir la terminal de VS Code.** Dice que la ejecución de scripts está deshabilitada. Es un aviso de PowerShell sobre un archivo de perfil de Windows y no afecta a la API. Si molesta, se quita con `Set-ExecutionPolicy -Scope CurrentUser RemoteSigned`.

**"No se ha podido encontrar un proyecto para ejecutar".** La terminal está en la carpeta equivocada. Hay que entrar a `Clinica_SanPablo_API\ClinicaCitasAPI`, que es donde está el archivo `.csproj`. Usar `EJECUTAR.bat` evita este problema.

**Muchos subrayados rojos en VS Code.** Casi siempre pasa por abrir la carpeta de más arriba en lugar de `ClinicaCitasAPI`, o por no haber hecho `dotnet restore`. Abre directamente `ClinicaCitasAPI` y ejecuta el restore.

**La API no responde en Postman.** Revisa que la terminal siga encendida. Si aparece "Application is shutting down", la API se detuvo y hay que volver a ejecutarla.

**Error `404` al entrar a `http://localhost:5000/`.** Es normal: la API no tiene página de inicio. Las rutas útiles son `/swagger` y `/api/citas`.

## 10. Qué no hace el proyecto

- Las citas se guardan solo mientras la API está encendida. Al apagarla, la lista vuelve a estar vacía.
- Los pacientes y los médicos son fijos y están escritos en el servicio. No hay forma de agregar nuevos desde la API.
- No tiene login, usuarios ni permisos.
- No usa base de datos, porque el trabajo pedía almacenamiento en memoria.

## 11. Equipo


## 12. Repositorio

_(https://github.com/cristian432-jpg/GRUPO-6-CLINICA-SAN-PABLO.git)_

## 13. Conclusiones

Separar el código en controladores, servicios, modelos y DTOs hizo más fácil encontrar dónde arreglar cada cosa, sobre todo cuando una prueba fallaba. Las validaciones y el middleware dieron respuestas claras en lugar de errores confusos, y Swagger y Postman sirvieron para comprobar que cada endpoint hace lo que dice. Como siguiente paso natural, el almacenamiento en memoria se podría cambiar por una base de datos sin tocar los controladores, porque toda esa lógica está dentro del servicio.
