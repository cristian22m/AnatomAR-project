using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public event Action OnMainMenu;
    public event Action OnItemsMenu;
    public event Action OnARPosition;

    public event Action OnSistemaNervioso;
    public event Action OnSistemaCardiovascular;
    public event Action OnSistemaRespiratorio;
    public event Action OnSistemaDigestivo;
    public event Action OnSistemaEndocrino;
    public event Action OnSistemaEsqueletico;
    public event Action OnSistemaMuscular;
    public event Action OnSistemaReproductor;
    public event Action OnSistemaUrinary;
    public event Action OnSistemaLinfatico;

    public static GameManager instance;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            instance = this;
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        MainMenu();
    }

    public void MainMenu()
    {
        OnMainMenu?.Invoke();
        Debug.Log("Main Menu Activated");
    }

    public void ItemsMenu()
    {
        OnItemsMenu?.Invoke();
        Debug.Log("Items Menu Activated");
    }

    public void ARPosition()
    {
        OnARPosition?.Invoke();
        Debug.Log("ARPosition Position Activated");
    }

    //Todos los sistemas
    public void SistemaNervioso()
    {
        OnSistemaNervioso?.Invoke();
        Debug.Log("Sistema Nervioso Activated");
    }

    public void SistemaCardiovascular()
    {
        OnSistemaCardiovascular?.Invoke();
        Debug.Log("Sistema Cardiovascular Activated");
    }

    public void SistemaRespiratorio()
    {
        OnSistemaRespiratorio?.Invoke();
        Debug.Log("Sistema Respiratorio Activated");
    }

    public void SistemaDigestivo()
    {
        OnSistemaDigestivo?.Invoke();
        Debug.Log("Sistema Digestivo Activated");
    }

    public void SistemaEndocrino()
    {
        OnSistemaEndocrino?.Invoke();
        Debug.Log("Sistema Endocrino Activated");
    }

    public void SistemaEsqueletico()
    {
        OnSistemaEsqueletico?.Invoke();
        Debug.Log("Sistema Esqueletico Activated");
    }

    public void SistemaMuscular()
    {
        OnSistemaMuscular?.Invoke();
        Debug.Log("Sistema Muscular Activated");
    }

    public void SistemaReproductor()
    {
        OnSistemaReproductor?.Invoke();
        Debug.Log("Sistema Reproductor Activated");
    }

    public void SistemaUrinary()
    {
        OnSistemaUrinary?.Invoke();
        Debug.Log("Sistema Urinary Activated");
    }

    public void SistemaLinfatico()
    {
        OnSistemaLinfatico?.Invoke();
        Debug.Log("Sistema Linfatico Activated");
    }

    public void FaceTracker()
    {
        SceneManager.LoadScene("FaceTracker");
        Debug.Log("Sistema ScanHuman Activated");
    }

    public void CloseAPP()
    {
        Application.Quit();
    }

}
