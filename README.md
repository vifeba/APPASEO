# APPASEO

App para el cuidado de mascotas que pone en contacto a dueños con cuidadores. El frontend está hecho en **Unity** con **C#** y se comunica con una API REST en **Node.js** y **Express**, con base de datos **MySQL** y desplegada en **Railway**.

Proyecto en equipo de primer curso de Desarrollo de Aplicaciones Multiplataforma.

![Logo de APPASEO](img/logo.jpg)

## Qué se puede hacer

- Registrarse, iniciar sesión y recuperar la contraseña.
- Publicar anuncios pidiendo un cuidador para una mascota, y verlos todos en el tablón.
- Hacerse cuidador y rellenar el perfil.
- Ver los perfiles de los cuidadores y dejarles valoraciones.
- Mantener la sesión iniciada entre aperturas de la app.

## Pantallas

- **Login**: inicio de sesión, registro y recuperación de contraseña.
- **Inicio**: menú principal y tarjetas de cuidadores.
- **Tablón**: lista de anuncios publicados, con filtros.
- **Petición**: formulario para publicar un anuncio.
- **Perfil**: datos del usuario, sus anuncios y sus valoraciones.

## Qué hay en el código

- **`ApiManager.cs`**: todas las peticiones HTTP al servidor (login, registro, anuncios, usuarios y valoraciones) con `UnityWebRequest`.
- **`GestorLogin.cs`**, **`GestorMenuInicio.cs`**, **`GestorTablon.cs`**, **`GestorPeticion.cs`** y **`GestorPerfil.cs`**: la lógica de cada pantalla.
- **`Usuario.cs`**, **`Anuncio.cs`**, **`Mascota.cs`** y **`Valoracion.cs`**: las clases de datos.
- **`SesionActual.cs`**: guarda el usuario que ha iniciado sesión.
- Los scripts **`Prefab...`** rellenan las tarjetas que se generan en las listas.
