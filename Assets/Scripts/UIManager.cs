using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class UIManager : MonoBehaviour
{
    [SerializeField] private GameObject mainMenuCanvas;
    [SerializeField] private GameObject itemMenuCanvas;
    [SerializeField] private GameObject ARPositionCanvas;

    // Referencias a los Canvases de los sistemas
    [SerializeField] private GameObject sistemaNerviosoCanvas;
    [SerializeField] private GameObject sistemaCardiovascularCanvas;
    [SerializeField] private GameObject sistemaRespiratorioCanvas;
    [SerializeField] private GameObject sistemaDigestivoCanvas;
    [SerializeField] private GameObject sistemaEndocrinoCanvas;
    [SerializeField] private GameObject sistemaEsqueleticoCanvas;
    [SerializeField] private GameObject sistemaMuscularCanvas;
    [SerializeField] private GameObject sistemaReproductorCanvas;
    [SerializeField] private GameObject sistemaUrinaryCanvas;
    [SerializeField] private GameObject sistemaLinfaticoCanvas;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameManager.instance.OnMainMenu += ActivateMainMenu;
        GameManager.instance.OnItemsMenu += ActivateItemsMenu;
        GameManager.instance.OnARPosition += ActivateARPosition;

        GameManager.instance.OnSistemaNervioso += ShowSistemaNervioso;
        GameManager.instance.OnSistemaCardiovascular += ShowSistemaCardiovascular;
        GameManager.instance.OnSistemaRespiratorio += ShowSistemaRespiratorio;
        GameManager.instance.OnSistemaDigestivo += ShowSistemaDigestivo;
        GameManager.instance.OnSistemaEndocrino += ShowSistemaEndocrino;
        GameManager.instance.OnSistemaEsqueletico += ShowSistemaEsqueletico;
        GameManager.instance.OnSistemaMuscular += ShowSistemaMuscular;
        GameManager.instance.OnSistemaReproductor += ShowSistemaReproductor;
        GameManager.instance.OnSistemaUrinary += ShowSistemaUrinary;
        GameManager.instance.OnSistemaLinfatico += ShowSistemaLinfatico;

    }

    private void ActivateMainMenu()
    {
        mainMenuCanvas.transform.GetChild(0).transform.DOScale(new Vector3(1, 1, 1), 0.3f);
        mainMenuCanvas.transform.GetChild(1).transform.DOScale(new Vector3(1, 1, 1), 0.3f);
        mainMenuCanvas.transform.GetChild(2).transform.DOScale(new Vector3(1, 1, 1), 0.3f);

        itemMenuCanvas.transform.GetChild(0).transform.DOScale(new Vector3(0, 0, 0), 0.5f);
        itemMenuCanvas.transform.GetChild(1).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
        itemMenuCanvas.transform.GetChild(1).transform.DOMoveY(180, 0.3f);

        sistemaNerviosoCanvas.transform.GetChild(0).transform.DOScale(new Vector3(0, 0, 0), 0.5f);
        sistemaNerviosoCanvas.transform.GetChild(1).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
        sistemaNerviosoCanvas.transform.GetChild(1).transform.DOMoveY(300, 0.3f);

        sistemaCardiovascularCanvas.transform.GetChild(0).transform.DOScale(new Vector3(0, 0, 0), 0.5f);
        sistemaCardiovascularCanvas.transform.GetChild(1).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
        sistemaCardiovascularCanvas.transform.GetChild(1).transform.DOMoveY(300, 0.3f);

        sistemaRespiratorioCanvas.transform.GetChild(0).transform.DOScale(new Vector3(0, 0, 0), 0.5f);
        sistemaRespiratorioCanvas.transform.GetChild(1).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
        sistemaRespiratorioCanvas.transform.GetChild(1).transform.DOMoveY(300, 0.3f);

        sistemaDigestivoCanvas.transform.GetChild(0).transform.DOScale(new Vector3(0, 0, 0), 0.5f);
        sistemaDigestivoCanvas.transform.GetChild(1).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
        sistemaDigestivoCanvas.transform.GetChild(1).transform.DOMoveY(300, 0.3f);

        sistemaEndocrinoCanvas.transform.GetChild(0).transform.DOScale(new Vector3(0, 0, 0), 0.5f);
        sistemaEndocrinoCanvas.transform.GetChild(1).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
        sistemaEndocrinoCanvas.transform.GetChild(1).transform.DOMoveY(300, 0.3f);

        sistemaEsqueleticoCanvas.transform.GetChild(0).transform.DOScale(new Vector3(0, 0, 0), 0.5f);
        sistemaEsqueleticoCanvas.transform.GetChild(1).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
        sistemaEsqueleticoCanvas.transform.GetChild(1).transform.DOMoveY(300, 0.3f);

        sistemaMuscularCanvas.transform.GetChild(0).transform.DOScale(new Vector3(0, 0, 0), 0.5f);
        sistemaMuscularCanvas.transform.GetChild(1).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
        sistemaMuscularCanvas.transform.GetChild(1).transform.DOMoveY(300, 0.3f);

        sistemaReproductorCanvas.transform.GetChild(0).transform.DOScale(new Vector3(0, 0, 0), 0.5f);
        sistemaReproductorCanvas.transform.GetChild(1).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
        sistemaReproductorCanvas.transform.GetChild(1).transform.DOMoveY(300, 0.3f);

        sistemaUrinaryCanvas.transform.GetChild(0).transform.DOScale(new Vector3(0, 0, 0), 0.5f);
        sistemaUrinaryCanvas.transform.GetChild(1).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
        sistemaUrinaryCanvas.transform.GetChild(1).transform.DOMoveY(300, 0.3f);

        sistemaLinfaticoCanvas.transform.GetChild(0).transform.DOScale(new Vector3(0, 0, 0), 0.5f);
        sistemaLinfaticoCanvas.transform.GetChild(1).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
        sistemaLinfaticoCanvas.transform.GetChild(1).transform.DOMoveY(300, 0.3f);

        ARPositionCanvas.transform.GetChild(0).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
        ARPositionCanvas.transform.GetChild(1).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
    }

    private void ActivateItemsMenu()
    {
        mainMenuCanvas.transform.GetChild(0).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
        mainMenuCanvas.transform.GetChild(1).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
        mainMenuCanvas.transform.GetChild(2).transform.DOScale(new Vector3(0, 0, 0), 0.3f);

        itemMenuCanvas.transform.GetChild(0).transform.DOScale(new Vector3(1, 1, 1), 0.5f);
        itemMenuCanvas.transform.GetChild(1).transform.DOScale(new Vector3(1, 1, 1), 0.3f);
        itemMenuCanvas.transform.GetChild(1).transform.DOMoveY(300, 0.3f);
    }

    private void ActivateARPosition()
    {
        mainMenuCanvas.transform.GetChild(0).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
        mainMenuCanvas.transform.GetChild(1).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
        mainMenuCanvas.transform.GetChild(2).transform.DOScale(new Vector3(0, 0, 0), 0.3f);

        itemMenuCanvas.transform.GetChild(0).transform.DOScale(new Vector3(0, 0, 0), 0.5f);
        itemMenuCanvas.transform.GetChild(1).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
        itemMenuCanvas.transform.GetChild(1).transform.DOMoveY(180, 0.3f);

        sistemaNerviosoCanvas.transform.GetChild(0).transform.DOScale(new Vector3(0, 0, 0), 0.5f);
        sistemaNerviosoCanvas.transform.GetChild(1).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
        sistemaNerviosoCanvas.transform.GetChild(1).transform.DOMoveY(300, 0.3f);

        sistemaCardiovascularCanvas.transform.GetChild(0).transform.DOScale(new Vector3(0, 0, 0), 0.5f);
        sistemaCardiovascularCanvas.transform.GetChild(1).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
        sistemaCardiovascularCanvas.transform.GetChild(1).transform.DOMoveY(300, 0.3f);

        sistemaRespiratorioCanvas.transform.GetChild(0).transform.DOScale(new Vector3(0, 0, 0), 0.5f);
        sistemaRespiratorioCanvas.transform.GetChild(1).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
        sistemaRespiratorioCanvas.transform.GetChild(1).transform.DOMoveY(300, 0.3f);

        sistemaDigestivoCanvas.transform.GetChild(0).transform.DOScale(new Vector3(0, 0, 0), 0.5f);
        sistemaDigestivoCanvas.transform.GetChild(1).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
        sistemaDigestivoCanvas.transform.GetChild(1).transform.DOMoveY(300, 0.3f);

        sistemaEndocrinoCanvas.transform.GetChild(0).transform.DOScale(new Vector3(0, 0, 0), 0.5f);
        sistemaEndocrinoCanvas.transform.GetChild(1).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
        sistemaEndocrinoCanvas.transform.GetChild(1).transform.DOMoveY(300, 0.3f);

        sistemaEsqueleticoCanvas.transform.GetChild(0).transform.DOScale(new Vector3(0, 0, 0), 0.5f);
        sistemaEsqueleticoCanvas.transform.GetChild(1).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
        sistemaEsqueleticoCanvas.transform.GetChild(1).transform.DOMoveY(300, 0.3f);

        sistemaMuscularCanvas.transform.GetChild(0).transform.DOScale(new Vector3(0, 0, 0), 0.5f);
        sistemaMuscularCanvas.transform.GetChild(1).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
        sistemaMuscularCanvas.transform.GetChild(1).transform.DOMoveY(300, 0.3f);

        sistemaReproductorCanvas.transform.GetChild(0).transform.DOScale(new Vector3(0, 0, 0), 0.5f);
        sistemaReproductorCanvas.transform.GetChild(1).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
        sistemaReproductorCanvas.transform.GetChild(1).transform.DOMoveY(300, 0.3f);

        sistemaUrinaryCanvas.transform.GetChild(0).transform.DOScale(new Vector3(0, 0, 0), 0.5f);
        sistemaUrinaryCanvas.transform.GetChild(1).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
        sistemaUrinaryCanvas.transform.GetChild(1).transform.DOMoveY(300, 0.3f);

        sistemaLinfaticoCanvas.transform.GetChild(0).transform.DOScale(new Vector3(0, 0, 0), 0.5f);
        sistemaLinfaticoCanvas.transform.GetChild(1).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
        sistemaLinfaticoCanvas.transform.GetChild(1).transform.DOMoveY(300, 0.3f);

        ARPositionCanvas.transform.GetChild(0).transform.DOScale(new Vector3(1, 1, 1), 0.3f);
        ARPositionCanvas.transform.GetChild(1).transform.DOScale(new Vector3(1, 1, 1), 0.3f);

    }

    private void ShowSistemaNervioso()
    {
        // Ocultar Main Menu
        mainMenuCanvas.transform.GetChild(0).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
        mainMenuCanvas.transform.GetChild(1).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
        mainMenuCanvas.transform.GetChild(2).transform.DOScale(new Vector3(0, 0, 0), 0.3f);

        // Ocultar Items Menu
        itemMenuCanvas.transform.GetChild(0).transform.DOScale(new Vector3(0, 0, 0), 0.5f);
        itemMenuCanvas.transform.GetChild(1).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
        itemMenuCanvas.transform.GetChild(1).transform.DOMoveY(180, 0.3f);

        // Ocultar AR Position Menu
        ARPositionCanvas.transform.GetChild(0).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
        ARPositionCanvas.transform.GetChild(1).transform.DOScale(new Vector3(0, 0, 0), 0.3f);

        // Mostrar Sistema Nervioso
        sistemaNerviosoCanvas.transform.GetChild(0).transform.DOScale(new Vector3(1, 1, 1), 0.5f);
        sistemaNerviosoCanvas.transform.GetChild(1).transform.DOScale(new Vector3(1, 1, 1), 0.3f);
        sistemaNerviosoCanvas.transform.GetChild(1).transform.DOMoveY(300, 0.3f);
    }

    private void ShowSistemaCardiovascular()
    {
        // Ocultar Main Menu
        mainMenuCanvas.transform.GetChild(0).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
        mainMenuCanvas.transform.GetChild(1).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
        mainMenuCanvas.transform.GetChild(2).transform.DOScale(new Vector3(0, 0, 0), 0.3f);

        // Ocultar Items Menu
        itemMenuCanvas.transform.GetChild(0).transform.DOScale(new Vector3(0, 0, 0), 0.5f);
        itemMenuCanvas.transform.GetChild(1).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
        itemMenuCanvas.transform.GetChild(1).transform.DOMoveY(180, 0.3f);

        // Ocultar AR Position Menu
        ARPositionCanvas.transform.GetChild(0).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
        ARPositionCanvas.transform.GetChild(1).transform.DOScale(new Vector3(0, 0, 0), 0.3f);

        // Mostrar Sistema Cardiovascular
        sistemaCardiovascularCanvas.transform.GetChild(0).transform.DOScale(new Vector3(1, 1, 1), 0.5f);
        sistemaCardiovascularCanvas.transform.GetChild(1).transform.DOScale(new Vector3(1, 1, 1), 0.3f);
        sistemaCardiovascularCanvas.transform.GetChild(1).transform.DOMoveY(300, 0.3f);
    }

    private void ShowSistemaRespiratorio()
    {
        // Ocultar Main Menu
        mainMenuCanvas.transform.GetChild(0).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
        mainMenuCanvas.transform.GetChild(1).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
        mainMenuCanvas.transform.GetChild(2).transform.DOScale(new Vector3(0, 0, 0), 0.3f);

        // Ocultar Items Menu
        itemMenuCanvas.transform.GetChild(0).transform.DOScale(new Vector3(0, 0, 0), 0.5f);
        itemMenuCanvas.transform.GetChild(1).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
        itemMenuCanvas.transform.GetChild(1).transform.DOMoveY(180, 0.3f);

        // Ocultar AR Position Menu
        ARPositionCanvas.transform.GetChild(0).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
        ARPositionCanvas.transform.GetChild(1).transform.DOScale(new Vector3(0, 0, 0), 0.3f);

        // Mostrar Sistema Respiratorio
        sistemaRespiratorioCanvas.transform.GetChild(0).transform.DOScale(new Vector3(1, 1, 1), 0.5f);
        sistemaRespiratorioCanvas.transform.GetChild(1).transform.DOScale(new Vector3(1, 1, 1), 0.3f);
        sistemaRespiratorioCanvas.transform.GetChild(1).transform.DOMoveY(300, 0.3f);
    }

    private void ShowSistemaDigestivo()
    {
        // Ocultar Main Menu
        mainMenuCanvas.transform.GetChild(0).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
        mainMenuCanvas.transform.GetChild(1).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
        mainMenuCanvas.transform.GetChild(2).transform.DOScale(new Vector3(0, 0, 0), 0.3f);

        // Ocultar Items Menu
        itemMenuCanvas.transform.GetChild(0).transform.DOScale(new Vector3(0, 0, 0), 0.5f);
        itemMenuCanvas.transform.GetChild(1).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
        itemMenuCanvas.transform.GetChild(1).transform.DOMoveY(180, 0.3f);

        // Ocultar AR Position Menu
        ARPositionCanvas.transform.GetChild(0).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
        ARPositionCanvas.transform.GetChild(1).transform.DOScale(new Vector3(0, 0, 0), 0.3f);

        // Mostrar Sistema Digestivo
        sistemaDigestivoCanvas.transform.GetChild(0).transform.DOScale(new Vector3(1, 1, 1), 0.5f);
        sistemaDigestivoCanvas.transform.GetChild(1).transform.DOScale(new Vector3(1, 1, 1), 0.3f);
        sistemaDigestivoCanvas.transform.GetChild(1).transform.DOMoveY(300, 0.3f);
    }

    private void ShowSistemaEndocrino()
    {
        // Ocultar Main Menu
        mainMenuCanvas.transform.GetChild(0).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
        mainMenuCanvas.transform.GetChild(1).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
        mainMenuCanvas.transform.GetChild(2).transform.DOScale(new Vector3(0, 0, 0), 0.3f);

        // Ocultar Items Menu
        itemMenuCanvas.transform.GetChild(0).transform.DOScale(new Vector3(0, 0, 0), 0.5f);
        itemMenuCanvas.transform.GetChild(1).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
        itemMenuCanvas.transform.GetChild(1).transform.DOMoveY(180, 0.3f);

        // Ocultar AR Position Menu
        ARPositionCanvas.transform.GetChild(0).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
        ARPositionCanvas.transform.GetChild(1).transform.DOScale(new Vector3(0, 0, 0), 0.3f);

        // Mostrar Sistema Endocrino
        sistemaEndocrinoCanvas.transform.GetChild(0).transform.DOScale(new Vector3(1, 1, 1), 0.5f);
        sistemaEndocrinoCanvas.transform.GetChild(1).transform.DOScale(new Vector3(1, 1, 1), 0.3f);
        sistemaEndocrinoCanvas.transform.GetChild(1).transform.DOMoveY(300, 0.3f);
    }

    private void ShowSistemaEsqueletico()
    {
        // Ocultar Main Menu
        mainMenuCanvas.transform.GetChild(0).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
        mainMenuCanvas.transform.GetChild(1).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
        mainMenuCanvas.transform.GetChild(2).transform.DOScale(new Vector3(0, 0, 0), 0.3f);

        // Ocultar Items Menu
        itemMenuCanvas.transform.GetChild(0).transform.DOScale(new Vector3(0, 0, 0), 0.5f);
        itemMenuCanvas.transform.GetChild(1).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
        itemMenuCanvas.transform.GetChild(1).transform.DOMoveY(180, 0.3f);

        // Ocultar AR Position Menu
        ARPositionCanvas.transform.GetChild(0).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
        ARPositionCanvas.transform.GetChild(1).transform.DOScale(new Vector3(0, 0, 0), 0.3f);

        // Mostrar Sistema Esquelético
        sistemaEsqueleticoCanvas.transform.GetChild(0).transform.DOScale(new Vector3(1, 1, 1), 0.5f);
        sistemaEsqueleticoCanvas.transform.GetChild(1).transform.DOScale(new Vector3(1, 1, 1), 0.3f);
        sistemaEsqueleticoCanvas.transform.GetChild(1).transform.DOMoveY(300, 0.3f);
    }

    private void ShowSistemaMuscular()
    {
        // Ocultar Main Menu
        mainMenuCanvas.transform.GetChild(0).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
        mainMenuCanvas.transform.GetChild(1).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
        mainMenuCanvas.transform.GetChild(2).transform.DOScale(new Vector3(0, 0, 0), 0.3f);

        // Ocultar Items Menu
        itemMenuCanvas.transform.GetChild(0).transform.DOScale(new Vector3(0, 0, 0), 0.5f);
        itemMenuCanvas.transform.GetChild(1).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
        itemMenuCanvas.transform.GetChild(1).transform.DOMoveY(180, 0.3f);

        // Ocultar AR Position Menu
        ARPositionCanvas.transform.GetChild(0).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
        ARPositionCanvas.transform.GetChild(1).transform.DOScale(new Vector3(0, 0, 0), 0.3f);

        // Mostrar Sistema Muscular
        sistemaMuscularCanvas.transform.GetChild(0).transform.DOScale(new Vector3(1, 1, 1), 0.5f);
        sistemaMuscularCanvas.transform.GetChild(1).transform.DOScale(new Vector3(1, 1, 1), 0.3f);
        sistemaMuscularCanvas.transform.GetChild(1).transform.DOMoveY(300, 0.3f);
    }

    private void ShowSistemaReproductor()
    {
        // Ocultar Main Menu
        mainMenuCanvas.transform.GetChild(0).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
        mainMenuCanvas.transform.GetChild(1).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
        mainMenuCanvas.transform.GetChild(2).transform.DOScale(new Vector3(0, 0, 0), 0.3f);

        // Ocultar Items Menu
        itemMenuCanvas.transform.GetChild(0).transform.DOScale(new Vector3(0, 0, 0), 0.5f);
        itemMenuCanvas.transform.GetChild(1).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
        itemMenuCanvas.transform.GetChild(1).transform.DOMoveY(180, 0.3f);

        // Ocultar AR Position Menu
        ARPositionCanvas.transform.GetChild(0).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
        ARPositionCanvas.transform.GetChild(1).transform.DOScale(new Vector3(0, 0, 0), 0.3f);

        // Mostrar Sistema Reproductor
        sistemaReproductorCanvas.transform.GetChild(0).transform.DOScale(new Vector3(1, 1, 1), 0.5f);
        sistemaReproductorCanvas.transform.GetChild(1).transform.DOScale(new Vector3(1, 1, 1), 0.3f);
        sistemaReproductorCanvas.transform.GetChild(1).transform.DOMoveY(300, 0.3f);
    }

    private void ShowSistemaUrinary()
    {
        // Ocultar Main Menu
        mainMenuCanvas.transform.GetChild(0).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
        mainMenuCanvas.transform.GetChild(1).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
        mainMenuCanvas.transform.GetChild(2).transform.DOScale(new Vector3(0, 0, 0), 0.3f);

        // Ocultar Items Menu
        itemMenuCanvas.transform.GetChild(0).transform.DOScale(new Vector3(0, 0, 0), 0.5f);
        itemMenuCanvas.transform.GetChild(1).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
        itemMenuCanvas.transform.GetChild(1).transform.DOMoveY(180, 0.3f);

        // Ocultar AR Position Menu
        ARPositionCanvas.transform.GetChild(0).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
        ARPositionCanvas.transform.GetChild(1).transform.DOScale(new Vector3(0, 0, 0), 0.3f);

        // Mostrar Sistema Urinario
        sistemaUrinaryCanvas.transform.GetChild(0).transform.DOScale(new Vector3(1, 1, 1), 0.5f);
        sistemaUrinaryCanvas.transform.GetChild(1).transform.DOScale(new Vector3(1, 1, 1), 0.3f);
        sistemaUrinaryCanvas.transform.GetChild(1).transform.DOMoveY(300, 0.3f);
    }

    private void ShowSistemaLinfatico()
    {
        // Ocultar Main Menu
        mainMenuCanvas.transform.GetChild(0).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
        mainMenuCanvas.transform.GetChild(1).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
        mainMenuCanvas.transform.GetChild(2).transform.DOScale(new Vector3(0, 0, 0), 0.3f);

        // Ocultar Items Menu
        itemMenuCanvas.transform.GetChild(0).transform.DOScale(new Vector3(0, 0, 0), 0.5f);
        itemMenuCanvas.transform.GetChild(1).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
        itemMenuCanvas.transform.GetChild(1).transform.DOMoveY(180, 0.3f);

        // Ocultar AR Position Menu
        ARPositionCanvas.transform.GetChild(0).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
        ARPositionCanvas.transform.GetChild(1).transform.DOScale(new Vector3(0, 0, 0), 0.3f);

        // Mostrar Sistema Linfático
        sistemaLinfaticoCanvas.transform.GetChild(0).transform.DOScale(new Vector3(1, 1, 1), 0.5f);
        sistemaLinfaticoCanvas.transform.GetChild(1).transform.DOScale(new Vector3(1, 1, 1), 0.3f);
        sistemaLinfaticoCanvas.transform.GetChild(1).transform.DOMoveY(300, 0.3f);
    }

}
