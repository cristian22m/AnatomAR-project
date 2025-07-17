using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public void AnatomAR()
    {
        SceneManager.LoadScene("AnatomAR1");
        Debug.Log("Sistema AnatomAR Activated");
    }
    public void Anatom()
    {
        SceneManager.LoadScene("Chatbot");
        Debug.Log("Sistema chatbot Activated");
    }
    public void MenuAnatomAR()
    {
        SceneManager.LoadScene("MenuAnatomAR");
        Debug.Log("Sistema MenuAnatomAR Activated");
    }
    public void LibroAnatomAR()
    {
        SceneManager.LoadScene("LibroAnatomAR");
        Debug.Log("Sistema LibroAnatomAR Activated");
    }
    public void QuizAnatom()
    {
        SceneManager.LoadScene("QuizAnatom");
        Debug.Log("Sistema QuizAnatom Activated");
    }
}
