using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Networking;

public class QuizManager : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI preguntaText;
    [SerializeField] private Button[] botonesOpciones;
    [SerializeField] private TextMeshProUGUI feedbackText;
    [SerializeField] private Button botonSiguiente;
    [SerializeField] private Image panelFondo;
    [SerializeField] private Button botonCorrectoVisual;
    [SerializeField] private Button botonIncorrectoVisual;

    [Header("UI - Progreso y Puntaje")]
    [SerializeField] private TextMeshProUGUI contadorPreguntasText;
    [SerializeField] private GameObject panelResultadoFinal;
    [SerializeField] private TextMeshProUGUI textoResultadoFinal;
    [SerializeField] private Button botonReintentar;
    [SerializeField] private Button botonVolverMenu;

    [Header("Configuration")]
    [SerializeField] private string geminiApiKey = "TU_API_KEY_AQUI";
    [SerializeField] private Color colorCorrecto = Color.green;
    [SerializeField] private Color colorIncorrecto = Color.red;
    [SerializeField] private Color colorNormal = Color.white;

    private QuestionData currentQuestion;
    private bool hasAnswered = false;
    private int correctAnswerIndex;


    // Control interno
    private int totalPreguntas = 10;
    private int preguntasRespondidas = 0;
    private int respuestasCorrectas = 0;

    private List<string> sistemasDisponibles;

    private void Start()
    {
        sistemasDisponibles = new List<string>(new string[] {
        "Sistema Cardiovascular",
        "Sistema Digestivo",
        "Sistema Endocrino",
        "Sistema Esquelético",
        "Sistema Linfático",
        "Sistema Muscular",
        "Sistema Nervioso",
        "Sistema Reproductor",
        "Sistema Respiratorio",
        "Sistema Urinario"
         });
        InitializeUI();
        GenerateNewQuestion();

        // Asignar acciones a botones de resultado final
        botonReintentar.onClick.AddListener(ReiniciarQuiz);
        botonVolverMenu.onClick.AddListener(VolverAlMenu);
    }

    private void InitializeUI()
    {
        botonCorrectoVisual.gameObject.SetActive(false);
        botonIncorrectoVisual.gameObject.SetActive(false);
        botonCorrectoVisual.interactable = false;
        botonIncorrectoVisual.interactable = false;
        panelResultadoFinal.SetActive(false);

        // Configurar botones de opciones
        for (int i = 0; i < botonesOpciones.Length; i++)
        {
            int index = i; // Captura local para el closure
            botonesOpciones[i].onClick.AddListener(() => OnOptionSelected(index));
        }

        // Configurar botón siguiente
        botonSiguiente.onClick.AddListener(OnNextQuestion);
        botonSiguiente.gameObject.SetActive(false);

        // Ocultar feedback inicialmente
        feedbackText.gameObject.SetActive(false);
    }

    public void GenerateNewQuestion()
    {
        preguntasRespondidas++; // Aumentamos aquí al mostrar la pregunta
        contadorPreguntasText.text = $"{preguntasRespondidas}/{totalPreguntas}";
        StartCoroutine(RequestQuestionFromGemini());
    }

    private IEnumerator RequestQuestionFromGemini()
    {
        preguntaText.text = "Generando pregunta...";
        SetButtonsInteractable(false);

        if (sistemasDisponibles.Count == 0)
        {
            MostrarResultadoFinal();
            yield break;
        }

        int randomIndex = UnityEngine.Random.Range(0, sistemasDisponibles.Count);
        string sistemaSeleccionado = sistemasDisponibles[randomIndex];
        sistemasDisponibles.RemoveAt(randomIndex); // lo eliminamos para que no se repita


        string prompt = $@"Genera una pregunta educativa sobre el {sistemaSeleccionado} para niños de 4to y 5to de primaria (9-11 años). 
        La pregunta debe ser apropiada para esa edad, clara y fácil de entender.
        
        Responde ÚNICAMENTE en formato JSON con esta estructura exacta:
        {{
            ""pregunta"": ""texto de la pregunta sobre {sistemaSeleccionado}"",
            ""opciones"": [""opción 1"", ""opción 2"", ""opción 3"", ""opción 4""],
            ""respuesta_correcta"": 0,
            ""explicacion"": ""breve explicación de por qué es correcta esta respuesta""
        }}
        
        Donde respuesta_correcta es el índice (0-3) de la opción correcta.
        Ejemplos de temas según el sistema (puedes combinarlos y ampliarlos):
        Sistema Cardiovascular
        ¿Qué hace el corazón? ¿Cómo viaja la sangre por el cuerpo? ¿Qué son las venas y arterias? ¿Por qué necesitamos oxígeno? ¿Qué hacen los glóbulos rojos? ¿Cómo cuidamos el corazón con el ejercicio y la alimentación? ¿Por qué el corazón late más rápido cuando corremos? ¿Qué pasa si el corazón no funciona bien? ¿Qué alimentos ayudan al corazón? ¿Qué significa tener la presión alta?
        Sistema Digestivo
        ¿Cómo viaja la comida desde la boca hasta el estómago? ¿Qué hacen el estómago y los intestinos? ¿Para qué sirve el hígado? ¿Cómo se absorben los nutrientes? ¿Qué alimentos ayudan a tener una buena digestión? ¿Qué pasa si comemos muy rápido? ¿Por qué debemos masticar bien los alimentos? ¿Qué hace el páncreas en la digestión? ¿Qué sucede si no comemos frutas y verduras? ¿Cómo influye el agua en la digestión?
        Sistema Endocrino
        ¿Qué son las hormonas? ¿Qué hacen las glándulas como la tiroides o el páncreas? ¿Cómo ayudan las hormonas a que crezcamos? ¿Por qué el cuerpo cambia al crecer? ¿Qué es el azúcar en la sangre y cómo la controlamos? ¿Qué pasa cuando crecemos muy rápido? ¿Qué cambios hay en la pubertad? ¿Cómo influye el sistema endocrino en nuestras emociones? ¿Qué relación tiene con el sueño? ¿Por qué el páncreas es importante para controlar la energía?
        Sistema Esquelético
        ¿Cuántos huesos tenemos? ¿Cómo se llaman algunos huesos importantes como el cráneo o el fémur? ¿Qué hacen las articulaciones? ¿Por qué es importante tener buena postura? ¿Cómo cuidamos nuestros huesos? ¿Qué alimentos ayudan a que los huesos sean fuertes? ¿Qué pasa si no consumimos suficiente calcio? ¿Qué función tiene la columna vertebral? ¿Por qué se rompen los huesos? ¿Qué podemos hacer para evitar caídas?
        Sistema Linfático
        ¿Qué es la linfa? ¿Cómo se defiende nuestro cuerpo de las enfermedades? ¿Qué hacen los ganglios linfáticos? ¿Cómo nos ayudan las vacunas? ¿Por qué es importante lavarse las manos y comer saludable? ¿Qué hacen los glóbulos blancos? ¿Qué pasa cuando nos enfermamos y se inflaman los ganglios? ¿Cómo el cuerpo recuerda virus que ya conoció? ¿Qué enfermedades puede prevenir el sistema linfático? ¿Qué alimentos ayudan a nuestras defensas?
        Sistema Muscular
        ¿Qué músculos usamos para correr o levantar cosas? ¿Qué diferencia hay entre músculos que movemos y los que trabajan solos como el corazón? ¿Cómo se relacionan los músculos con los huesos? ¿Por qué el ejercicio es importante? ¿Qué músculos usamos al sonreír o hablar? ¿Qué sucede si no usamos los músculos? ¿Qué tipos de ejercicios ayudan a fortalecer los músculos? ¿Cómo se siente un músculo cansado? ¿Por qué estiramos antes de hacer deporte?
        Sistema Nervioso
        ¿Qué hace el cerebro? ¿Cómo usamos los cinco sentidos? ¿Qué hacen los nervios? ¿Qué es un reflejo? ¿Por qué es importante dormir bien? ¿Cómo piensa y siente nuestro cuerpo? ¿Qué parte del cerebro nos ayuda a mantener el equilibrio? ¿Cómo reaccionamos cuando algo nos asusta? ¿Por qué necesitamos descansar después de estudiar? ¿Cómo se comunica el cerebro con el resto del cuerpo?
        Sistema Reproductor (contenido apropiado para niños)
        ¿Qué órganos forman el sistema reproductor masculino y femenino? ¿Dónde se encuentran los órganos reproductores en el cuerpo? ¿Qué función tienen los ovarios en las niñas y los testículos en los niños? ¿Para qué sirve el útero en el cuerpo de una mujer? ¿Qué cambios físicos aparecen en el cuerpo al crecer? ¿Por qué a las niñas les crecen los senos en la pubertad? ¿Qué es la menstruación? ¿Qué significa tener privacidad? ¿Por qué debemos respetar nuestro cuerpo y el de los demás? ¿Qué es la higiene personal en las partes íntimas?
        Sistema Respiratorio
        ¿Cómo respiran los pulmones? ¿Qué pasa cuando inhalamos y exhalamos? ¿Qué hace la tráquea y los bronquios? ¿Por qué es importante respirar aire limpio? ¿Cómo afecta correr o saltar a la respiración? ¿Qué sucede cuando estamos resfriados? ¿Cómo ayuda la nariz a limpiar el aire? ¿Qué pasa si respiramos humo o aire contaminado? ¿Cómo cuidamos nuestros pulmones? ¿Qué ejercicios ayudan a respirar mejor?
        Sistema Urinario
        ¿Qué hacen los riñones? ¿Cómo se limpia la sangre? ¿Qué es la orina y cómo se forma? ¿Por qué es importante tomar agua? ¿Qué pasa si no vamos al baño cuando tenemos ganas? ¿Por dónde pasa la orina antes de salir del cuerpo? ¿Qué alimentos ayudan a cuidar nuestros riñones? ¿Por qué debemos ir al baño antes de dormir? ¿Qué pasa si tomamos muy pocos líquidos? ¿Cómo saber si nuestros riñones están sanos?
        
        Haz la pregunta interesante y educativa.";

        string url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.0-flash:generateContent?key={geminiApiKey}";


        var requestData = new GeminiRequest
        {
            contents = new GeminiContent[]
            {
                new GeminiContent
                {
                    parts = new GeminiPart[]
                    {
                        new GeminiPart { text = prompt }
                    }
                }
            }
        };

        string jsonRequest = JsonUtility.ToJson(requestData);

        using (UnityWebRequest request = new UnityWebRequest(url, "POST"))
        {
            byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(jsonRequest);
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");

            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                ProcessGeminiResponse(request.downloadHandler.text);
            }
            else
            {
                Debug.LogError($"Error en la petición: {request.error}");
                Debug.LogError($"Código de respuesta: {request.responseCode}");
                Debug.LogError($"Respuesta del servidor: {request.downloadHandler.text}");

                if (request.responseCode == 403)
                {
                    ShowError("Error 403: Verifica tu API Key de Gemini");
                }
                else
                {
                    ShowError("Error al generar la pregunta. Intentando de nuevo...");
                    yield return new WaitForSeconds(2f);
                    GenerateNewQuestion();
                }
            }
        }
    }

    private void ProcessGeminiResponse(string response)
    {
        try
        {
            var geminiResponse = JsonUtility.FromJson<GeminiResponse>(response);
            string content = geminiResponse.candidates[0].content.parts[0].text;

            // Limpiar la respuesta para extraer solo el JSON
            content = content.Trim();
            if (content.StartsWith("```json"))
            {
                content = content.Substring(7);
            }
            if (content.EndsWith("```"))
            {
                content = content.Substring(0, content.Length - 3);
            }

            currentQuestion = JsonUtility.FromJson<QuestionData>(content);
            DisplayQuestion();
        }
        catch (Exception e)
        {
            Debug.LogError($"Error procesando respuesta: {e.Message}");
            Debug.LogError($"Contenido recibido: {response}");
            ShowError("Error al procesar la pregunta. Intentando de nuevo...");
            StartCoroutine(DelayedRetry());
        }
    }

    private IEnumerator DelayedRetry()
    {
        yield return new WaitForSeconds(2f);
        GenerateNewQuestion();
    }

    private void DisplayQuestion()
    {
        botonCorrectoVisual.gameObject.SetActive(false);
        botonIncorrectoVisual.gameObject.SetActive(false);

        if (currentQuestion == null || currentQuestion.opciones == null || currentQuestion.opciones.Length != 4)
        {
            ShowError("Pregunta inválida. Generando nueva...");
            StartCoroutine(DelayedRetry());
            return;
        }

        // Mostrar pregunta
        preguntaText.text = currentQuestion.pregunta;

        // Mostrar opciones
        for (int i = 0; i < botonesOpciones.Length; i++)
        {
            if (i < currentQuestion.opciones.Length)
            {
                botonesOpciones[i].GetComponentInChildren<TextMeshProUGUI>().text = currentQuestion.opciones[i];
                botonesOpciones[i].gameObject.SetActive(true);
                botonesOpciones[i].GetComponent<Image>().color = colorNormal;
            }
            else
            {
                botonesOpciones[i].gameObject.SetActive(false);
            }
        }

        // Guardar índice de respuesta correcta
        correctAnswerIndex = currentQuestion.respuesta_correcta;

        // Resetear estado
        hasAnswered = false;
        SetButtonsInteractable(true);
        feedbackText.gameObject.SetActive(false);
        botonSiguiente.gameObject.SetActive(false);
    }

    private void OnOptionSelected(int selectedIndex)
    {
        if (hasAnswered) return;

        hasAnswered = true;
        SetButtonsInteractable(false);

        // Mostrar resultado visual en botones de selección
        for (int i = 0; i < botonesOpciones.Length; i++)
        {
            if (i == correctAnswerIndex)
            {
                botonesOpciones[i].GetComponent<Image>().color = colorCorrecto;
            }
            else if (i == selectedIndex)
            {
                botonesOpciones[i].GetComponent<Image>().color = colorIncorrecto;
            }
        }

        // Mostrar botón visual correspondiente
        if (selectedIndex == correctAnswerIndex)
        {
            botonCorrectoVisual.gameObject.SetActive(true);
            botonIncorrectoVisual.gameObject.SetActive(false);
        }
        else
        {
            botonIncorrectoVisual.gameObject.SetActive(true);
            botonCorrectoVisual.gameObject.SetActive(false);
        }

        // Mostrar feedback
        feedbackText.gameObject.SetActive(true);
        if (selectedIndex == correctAnswerIndex)
        {
            feedbackText.text = $"¡Correcto! \n{currentQuestion.explicacion}";
        }
        else
        {
            feedbackText.text = $"Incorrecto. La respuesta correcta era: {currentQuestion.opciones[correctAnswerIndex]}\n{currentQuestion.explicacion}";
        }

        // Sumar puntaje si es correcto
        if (selectedIndex == correctAnswerIndex)
        {
            respuestasCorrectas++;
        }

        // Mostrar botón siguiente
        botonSiguiente.gameObject.SetActive(true);
    }

    private void OnNextQuestion()
    {
        // Resetear colores
        for (int i = 0; i < botonesOpciones.Length; i++)
        {
            botonesOpciones[i].GetComponent<Image>().color = colorNormal;
        }

        if (preguntasRespondidas >= totalPreguntas)
        {
            MostrarResultadoFinal();
        }
        else
        {
            GenerateNewQuestion();
        }
    }

    private void MostrarResultadoFinal()
    {
        // Ocultar elementos del quiz
        preguntaText.gameObject.SetActive(false);
        foreach (var boton in botonesOpciones) boton.gameObject.SetActive(false);
        feedbackText.gameObject.SetActive(false);
        botonSiguiente.gameObject.SetActive(false);
        contadorPreguntasText.gameObject.SetActive(false);
        botonCorrectoVisual.gameObject.SetActive(false);
        botonIncorrectoVisual.gameObject.SetActive(false);

        // Calcular nota sobre 20
        float nota = ((float)respuestasCorrectas / totalPreguntas) * 20f;

        textoResultadoFinal.text = $"¡Terminaste! Tu nota es: <b>{Mathf.RoundToInt(nota)}/20</b>\n" +
                                   $"Respuestas correctas: {respuestasCorrectas} de {totalPreguntas}";

        panelResultadoFinal.SetActive(true);
    }

    public void ReiniciarQuiz()
    {
        sistemasDisponibles = new List<string>(new string[] {
        "Sistema Cardiovascular",
        "Sistema Digestivo",
        "Sistema Endocrino",
        "Sistema Esquelético",
        "Sistema Linfático",
        "Sistema Muscular",
        "Sistema Nervioso",
        "Sistema Reproductor",
        "Sistema Respiratorio",
        "Sistema Urinario"
        });

        respuestasCorrectas = 0;
        preguntasRespondidas = 0;

        panelResultadoFinal.SetActive(false);
        contadorPreguntasText.gameObject.SetActive(true);
        contadorPreguntasText.text = $"1/{totalPreguntas}";

        // Mostrar elementos del quiz
        preguntaText.gameObject.SetActive(true);
        foreach (var boton in botonesOpciones) boton.gameObject.SetActive(true);
        GenerateNewQuestion();
    }



    private void SetButtonsInteractable(bool interactable)
    {
        foreach (Button button in botonesOpciones)
        {
            button.interactable = interactable;
        }
    }

    private void ShowError(string message)
    {
        preguntaText.text = message;
        SetButtonsInteractable(false);
        feedbackText.gameObject.SetActive(false);
        botonSiguiente.gameObject.SetActive(false);
    }

    public void VolverAlMenu()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("MenuAnatomAR");
    }
}

// Clases para deserializar las respuestas usando JsonUtility
[System.Serializable]
public class QuestionData
{
    public string pregunta;
    public string[] opciones;
    public int respuesta_correcta;
    public string explicacion; // Nueva propiedad para explicaciones
}

[System.Serializable]
public class GeminiRequest
{
    public GeminiContent[] contents;
}

[System.Serializable]
public class GeminiContent
{
    public GeminiPart[] parts;
}

[System.Serializable]
public class GeminiPart
{
    public string text;
}

[System.Serializable]
public class GeminiResponse
{
    public Candidate[] candidates;
}

[System.Serializable]
public class Candidate
{
    public Content content;
}

[System.Serializable]
public class Content
{
    public Part[] parts;
}

[System.Serializable]
public class Part
{
    public string text;
}