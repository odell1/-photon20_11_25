# Nueva versión: Unity 6 y escena Pelotas

La nueva versión tiene dos partes:

1. **Pasar el proyecto a Unity 6.** El repositorio está en Unity 2023.2.18f1. Esta parte está pendiente.
2. **La escena `Pelotas`**, con una pelota por jugador que se mueve con las flechas. Ya está en `main`; la parte 2 explica cómo hacerla a mano.

## Parte 1. Pasar el proyecto a Unity 6

### 1. Descargar y abrir

1. Instala **Unity 6000.0.84f1** desde Unity Hub, si no la tienes.
2. Clona el repositorio en una carpeta nueva:

   ```bash
   git clone https://github.com/odell1/-photon20_11_25.git photon-pelotas
   ```

3. En Unity Hub, pulsa **Add**, elige la carpeta `photon-pelotas` y ábrela con 6000.0.84f1.
4. Acepta el cambio de versión del proyecto.
5. Si Unity pide actualizar scripts (*API Update Required*), acepta. Cambia código de Photon que usa nombres antiguos; por ejemplo, `velocity` pasa a ser `linearVelocity`.
6. Comprueba que la consola no tiene errores en rojo.

### 2. Comprobar la lista de escenas

En **File > Build Profiles > Scene List** deben estar, en este orden:

| Índice | Escena |
|---|---|
| 0 | `Scenes/Cortinilla` |
| 1 | `Scenes/Pelotas` |

El orden importa: `Connection.cs` carga la escena 1 cuando hay dos jugadores en la sala.

### 3. Probar con dos jugadores

1. Abre **ParrelSync > Clones Manager**, crea un clon y ábrelo en un segundo editor.
2. Abre la escena `Cortinilla` en los dos editores y pulsa **Play**.
3. Espera a que la consola de cada uno diga que está conectado al máster.
4. Pulsa el botón de conectar en los dos. Al entrar el segundo jugador se carga `Pelotas`.
5. Haz clic en la ventana **Game** de un editor y usa las flechas. Solo debe moverse la pelota de ese jugador, y el otro editor debe mostrar el movimiento.

### 4. Subir la actualización

Desde la carpeta `photon-pelotas`:

```bash
git add Assets Packages ProjectSettings
git status
git commit -m "Actualiza el proyecto a Unity 6000.0.84f1"
git push
```

No uses `git add .`: el repositorio no tiene `.gitignore` y subirías también `Library`, que Unity genera sola y cambia entera al actualizar.

### 5. Opcional: dejar de subir `Library`

Ahora mismo el repositorio incluye unos 13 000 archivos de `Library`. Para quitarlos de git sin borrarlos de tu disco, crea un archivo `.gitignore` en la raíz:

```gitignore
/Library/
/Temp/
/Logs/
/obj/
/UserSettings/
/.vs/
*.csproj
*.sln
*.slnx
```

Y después:

```bash
git rm -r -q --cached Library Logs obj UserSettings .vs '*.csproj' '*.sln'
git add .gitignore
git commit -m "Deja de subir los archivos que genera Unity"
git push
```

## Parte 2. Cómo hacer la escena Pelotas a mano

No hace falta repetirlo: ya está en el repositorio.

### 1. Los scripts

En `Assets/Scripts`:

- **`BallController.cs`** mueve la pelota. `photonView.IsMine` hace que cada jugador controle solo la suya.
- **`BallSpawner.cs`** crea la pelota de cada jugador con `PhotonNetwork.Instantiate`.

### 2. El prefab `Ball`

1. Crea una esfera: **GameObject > 3D Object > Sphere**. Llámala `Ball`.
2. Añádele estos componentes, en este orden:
   - `Photon View`
   - `Photon Transform View`, con **Position** activado y **Rotation** desactivado
   - `Ball Controller`
3. Comprueba que `Photon Transform View` aparece en **Observed Components** del `Photon View`. Si falta, la posición no se envía al otro jugador.
4. Arrastra la esfera a `Assets/Resources` para crear el prefab y bórrala de la escena.

El prefab debe llamarse `Ball` y estar en una carpeta `Resources`, porque Photon lo busca ahí por su nombre.

### 3. La escena

1. Crea una escena nueva y guárdala como `Assets/Scenes/Pelotas.unity`.
2. En la cámara, pon **Projection** en *Orthographic*, **Size** en 5 y la posición en (0, 0, -10).
3. Crea un objeto vacío llamado `BallSpawner` y añádele el script `Ball Spawner`.
4. Añade `Cortinilla` y `Pelotas` a la lista de escenas, en ese orden.

## Si algo falla

| Problema | Causa probable |
|---|---|
| No aparece ninguna pelota y sale el aviso «No estás en una sala» | Has pulsado Play en `Pelotas`. Empieza en `Cortinilla`. |
| Error al pulsar el botón de conectar | Aún no estaba conectado al máster. Espera al mensaje de la consola. |
| No se carga `Pelotas` al entrar el segundo jugador | Falta en la lista de escenas o no tiene el índice 1. |
| Los jugadores no se encuentran | Pueden estar en regiones distintas de Photon. Escribe la misma, por ejemplo `eu`, en **Fixed Region** de `PhotonServerSettings`. |
| La pelota no responde a las flechas | La ventana Game no tiene el foco. Haz clic en ella. |
