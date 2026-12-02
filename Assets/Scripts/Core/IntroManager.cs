/**********
- Proyecto: LimpiezaMarina
- Universidad de la Ciudad de Buenos Aires
- Periodo: 2do cuatrimestre 2026
- Materia: Programación 2
- Integrantes: Ariana Ruiz, Ruth Wulf
- Función: Gestión de la introducción narrativa y música del juego/lago.
- Explicación: Reproduce la introducción inicial una única vez.
-              En regresos posteriores al menú se omite y se
-              habilita directamente la interfaz principal.
-              MusicaLago se inicia únicamente al llamar a IniciarMusicaLago()
-              (por ejemplo, al tocar el botón Jugar).
 *******************************/
using UnityEngine;
using System.Collections;
using FMODUnity;
using FMOD.Studio;

public class IntroManager : MonoBehaviour
{
    [Header("Referencias del Momento 1 (Intro)")]

    [Header("Pantalla de Inicio Web")]
    [SerializeField] private GameObject panelInicioWeb;

    [SerializeField] private GameObject cartelHistoria;

    [Tooltip("Ruta del evento de FMOD para la voz de la historia")]
    [SerializeField] private string eventoIntroduccion = "event:/Lumi intro";

    [Header("Audio del Juego (Lago)")]
    [Tooltip("Ruta del evento de FMOD para la música del lago (se inicia al tocar Jugar)")]
    [SerializeField] private string eventoMusicaLago = "event:/MusicaLago";

    [Tooltip("Nombre del parámetro de limpieza en FMOD")]
    [SerializeField] private string nombreParametroLimpieza = "Limpieza";

    [Header("Referencias del Momento 2 (Menú Interactivo)")]
    [Tooltip("El botón Jugar")]
    [SerializeField] private GameObject botonJugar;

    [Tooltip("El componente o panel para Elegir Tipo de Ecologista")]
    [SerializeField] private GameObject slotElegirTipoEcologista;

    [Tooltip("El componente o panel de Objetivos")]
    [SerializeField] private GameObject slotObjetivos;

    [Header("Configuración de Lumi")]
    [SerializeField] private Animator animatorLumi;

    [Tooltip("El Transform de Lumi para moverla a la posición del trigger al reingresar")]
    [SerializeField] private Transform transformLumi;

    private EventInstance instanciaMusicaLago;
    private bool musicaLagoIniciada = false;

    private void Awake()
    {
        if (!GameSettings.IntroYaVista)
        {
            if (cartelHistoria != null) cartelHistoria.SetActive(true);
            if (botonJugar != null) botonJugar.SetActive(false);
            if (slotElegirTipoEcologista != null) slotElegirTipoEcologista.SetActive(false);
            if (slotObjetivos != null) slotObjetivos.SetActive(false);
        }
    }

    private void Start()
    {
        if (GameSettings.IntroYaVista)
        {
            if (panelInicioWeb != null)
                panelInicioWeb.SetActive(false);

            IrAlMomento2Directamente();
        }
        else
        {
            if (panelInicioWeb != null)
                panelInicioWeb.SetActive(true);
        }
    }

    public void IniciarMusicaLago()
    {
        if (musicaLagoIniciada || string.IsNullOrEmpty(eventoMusicaLago))
            return;

        instanciaMusicaLago = RuntimeManager.CreateInstance(eventoMusicaLago);

        if (instanciaMusicaLago.isValid())
        {
            instanciaMusicaLago.start();
            musicaLagoIniciada = true;
        }
    }

    public void ActualizarParametroLimpieza(float valor)
    {
        if (instanciaMusicaLago.isValid() && !string.IsNullOrEmpty(nombreParametroLimpieza))
        {
            instanciaMusicaLago.setParameterByName(nombreParametroLimpieza, valor);
        }
    }

    private IEnumerator SecuenciaMomento1()
    {
   
        if (animatorLumi != null)
        {
            animatorLumi.SetTrigger("Caminar");
            animatorLumi.SetBool("Caminando", true);
        }
        if (!string.IsNullOrEmpty(eventoIntroduccion))
        {
            EventInstance instanciaIntro = RuntimeManager.CreateInstance(eventoIntroduccion);
            instanciaIntro.start();

            PLAYBACK_STATE estado;

            do
            {
                yield return null;
                instanciaIntro.getPlaybackState(out estado);
            }
            while (estado != PLAYBACK_STATE.STOPPED);

            instanciaIntro.release();
        }
        else
        {
            yield return new WaitForSeconds(3f);
        }

        if (animatorLumi != null)
            animatorLumi.SetBool("Caminando", false);

        GameSettings.IntroYaVista = true;
        ActivarMomento2Visualmente();
    }

    private void ActivarMomento2Visualmente()
    {
        if (cartelHistoria != null)
            cartelHistoria.SetActive(false);

        if (botonJugar != null)
            botonJugar.SetActive(true);

        if (slotElegirTipoEcologista != null)
            slotElegirTipoEcologista.SetActive(true);

        if (slotObjetivos != null)
            slotObjetivos.SetActive(true);
    }

    private void IrAlMomento2Directamente()
    {
        if (transformLumi != null)
        {
            Vector3 posicionTrigger = new Vector3(85f, transformLumi.position.y, 74f);
            transformLumi.position = posicionTrigger;
        }

        if (animatorLumi != null)
            animatorLumi.SetBool("Caminando", false);

        ActivarMomento2Visualmente();
    }

    private void OnDestroy()
    {
        if (instanciaMusicaLago.isValid())
        {
            instanciaMusicaLago.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
            instanciaMusicaLago.release();
        }
    }

    public void ComenzarExperiencia()
    {
    
        if (panelInicioWeb != null)
            panelInicioWeb.SetActive(false);

        StartCoroutine(SecuenciaMomento1());
    }
}