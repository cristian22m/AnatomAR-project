<p align="center">
  <img src="docs/imagenes/anatom-ar.webp" alt="Anatom, la mascota de la aplicación" width="108">
</p>

<h1 align="center">Anatom AR</h1>

<p align="center">
  <strong>El cuerpo humano en realidad aumentada para estudiantes de primaria</strong><br>
  Android · Unity · C# · AR Foundation · Google ARCore
</p>

<p align="center">
  🏆 <strong>Primer puesto</strong> en la Feria Internacional de Emprendimiento e Innovación<br>
  Universidad César Vallejo · Julio de 2025
</p>

![Modelo 3D de un cráneo sobre una ficha impresa, junto a un panel que explica su función y ubicación](docs/imagenes/craneo.webp)

¿Qué protege el cráneo? En **Anatom AR**, los estudiantes apuntan la cámara del celular a una ficha impresa, observan el cráneo en 3D y leen cómo protege el cerebro. También pueden colocar órganos sobre una mesa, examinarlos desde distintos ángulos y comprobar lo aprendido con preguntas.

## Explorar el cuerpo humano

El estudiante elige un sistema del cuerpo y coloca un modelo en una superficie que detecta la cámara. Puede arrastrarlo con un dedo y girarlo con dos. Cada estructura tiene una ficha que explica dónde se encuentra y qué función cumple.

| Elegir un sistema | Colocar un órgano | Consultar la ficha |
| :---: | :---: | :---: |
| ![Selector de los sistemas nervioso, cardiovascular, respiratorio y digestivo](docs/imagenes/sistemas.webp) | ![Modelo de los intestinos sobre una mesa con controles para confirmar su posición](docs/imagenes/intestinos.webp) | ![Pulmones en 3D junto a su ficha explicativa](docs/imagenes/pulmones.webp) |

## Preguntar y repasar

**Anatom**, el asistente de la aplicación, responde dudas en lenguaje sencillo. Para repasar, el estudiante completa un cuestionario de diez preguntas. Después de cada respuesta, recibe una explicación y, al terminar, puede consultar su puntaje.

| Preguntar a Anatom | Elegir una respuesta | Entender el resultado |
| :---: | :---: | :---: |
| ![Anatom explica cuántos huesos tiene una persona adulta](docs/imagenes/asistente.webp) | ![Pregunta sobre la función del corazón con cuatro alternativas](docs/imagenes/cuestionario.webp) | ![Explicación de cómo el corazón bombea sangre por el cuerpo](docs/imagenes/respuesta.webp) |

## Tecnologías e implementación

| Tecnología | Uso en Anatom AR |
| --- | --- |
| **Unity y C#** | [Navegación entre escenas](Assets/Scripts/MenuManager.cs), modelos 3D e [interacción táctil](Assets/Scripts/ARInteractionsManager.cs). |
| **AR Foundation y Google ARCore** | Detección de superficies y [reconocimiento de imágenes](Assets/Scripts/ARImageModelLoader.cs) para situar los modelos en el entorno. |
| **Unity UI y TextMesh Pro** | Menús, fichas de anatomía y controles del cuestionario. |
| **Google Gemini** | Respuestas del [asistente](Assets/GeminiManager/Scripts/UnityAndGeminiV3.cs) y generación de [preguntas y explicaciones](Assets/Scripts/QuizScrips/QuizManager.cs). |

## Probar el proyecto en Android

Necesitas **Unity 2022.3.61f1** con el módulo **Android Build Support**, el SDK, el NDK y OpenJDK. Para probar la realidad aumentada, usa un dispositivo compatible con **ARCore** y Android 8.0 o superior.

```bash
git clone https://github.com/cristian22m/AnatomAR-project.git
```

1. Abre la carpeta `AnatomAR-project` desde Unity Hub y espera a que Unity importe los recursos y paquetes.
2. Abre la escena [MenuAnatomAR.unity](Assets/Scenes/MenuAnatomAR.unity).
3. Conecta el teléfono por USB con la depuración habilitada. En **File → Build Settings**, selecciona **Android** y pulsa **Switch Platform** si hace falta.
4. Pulsa **Build And Run** y concede acceso a la cámara cuando se abra la aplicación.

**Para reproducir la portada**, imprime la [ficha del cráneo](Assets/Recursos/IMGLibroAnatomAR/IMAGENES/Sistema%20Esquel%C3%A9tico/Cr%C3%A1neo/craneoimagen.png) a 10 × 10 cm. Abre el libro de realidad aumentada y enfoca la ficha completa con la cámara.

> [!NOTE]
> La exploración en realidad aumentada funciona sin Gemini. El asistente y la generación de cuestionarios requieren conexión a internet y acceso a la API. La copia pública no incluye credenciales, por lo que estas dos funciones no están activas al clonar el proyecto.

---

Proyecto universitario de [Cristian Mena](https://github.com/cristian22m) · Universidad César Vallejo
