/**************************
- Proyecto: LimpiezaMarina
- Universidad de la Ciudad de Buenos Aires
- Periodo: 2do cuatrimestre 2026
- Materia: Programación 2
- Integrantes: Ariana Ruiz, Ruth Wulf
- Función: Gestión del flujo general de la partida y audio adaptativo/ambiental en FMOD.
- Explicación: Controla la visualización de paneles auxiliares,
-              la navegación entre escenas, la secuencia inicial
-              de presentación del lago, el ambiente sonoro dinámico
-              y la música adaptativa asociada al desarrollo de la partida.
 *********************************************************************************************/

using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using FMODUnity;
using FMOD.Studio;

public class GameFlowManager : MonoBehaviour
{
    public static GameFlowManager Instance { get; private set; }

    [Header("Panel")]
    [SerializeField] private GameObject panelControles;

    [Header("Cámaras")]
    [SerializeField] private Camera mainCamera;
    [SerializeField] private Camera introCamera;

    [Header("Jugador")]
    [SerializeField] private PlayerController3D playerController;

    [Header("Intro")]
    [SerializeField] private float introDuration = 6f;

    [Header("Texto Intro")]
    [SerializeField] private TMP_Text objetivoIntroText;

    [Header("Audio Intro")]
    [SerializeField] private AudioSource introAudioSource;
    [SerializeField] private AudioClip introAmbientClip;

    [Header("FMOD Música y Ambiente")]
    [SerializeField] private string eventoMusicaLago = "event:/MusicaLago";
    [SerializeField] private string eventoLagoYViento = "event:/LagoYViento";
    [SerializeField] private string parametroLimpieza = "Limpieza";

    [Header("Ducking de Música según Limpieza")]
    [Tooltip("Volumen inicial de MusicaLago antes de empezar a limpiar (0 a 1).")]
    [SerializeField] [Range(0f, 1f)] private float volumenMusicaInicial = 0.45f;
    [Tooltip("Volumen mínimo de MusicaLago cuando avanza la limpieza.")]
    [SerializeField] [Range(0f, 1f)] private float volumenMusicaAlLimpiar = 0.05f;
    [Tooltip("Qué tan rápido cae la música al empezar a limpiar (menor a 1 = caída rápida apenas recolectás).")]
    [SerializeField] [Range(0.1f, 1f)] private float curvaCaidaMusica = 0.35f;

    [Header("Audio en Pausa / Paneles")]
    [SerializeField] [Range(0f, 1f)] private float volumenMusicaEnPausa = 0.12f;
    [SerializeField] [Range(0f, 1f)] private float volumenAmbienteEnPausa = 0.25f;

    private EventInstance musicaLagoInstance;
    private EventInstance lagoYVientoInstance;

    private float volumenMusicaActual = 0.45f;
    private bool controlesAbiertos;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        if (panelControles != null)
        {
            panelControles.SetActive(false);
        }

        if (CleaningManager.Instance != null)
        {
            CleaningManager.Instance.GoalReached += IrAVictoria;
        }

        volumenMusicaActual = volumenMusicaInicial;
        IniciarAudioNivel();
        StartCoroutine(PlayIntro());
    }

    private void Update()
    {
        // TODO: Conectá acá el porcentaje actual de limpieza (0 a 100) desde CleaningManager.
        // Ejemplo:
        // if (CleaningManager.Instance != null)
        // {
        //     ActualizarLimpiezaSegunObjetivo(CleaningManager.Instance.CurrentCleaningPercentage);
        // }
    }

    /// <summary>
    /// Escala el avance de limpieza de 0 a 100 según la meta del nivel actual
    /// (ej: 20%, 40%, 60% o 100%), actualiza el parámetro "Limpieza" del ambiente
    /// y reduce progresivamente el volumen de MusicaLago.
    /// </summary>
    public void ActualizarLimpiezaSegunObjetivo(float limpiezaActualPorcentaje)
    {
        float meta = GameSettings.SelectedGoalPercentage;
        if (meta <= 0f)
        {
            meta = 100f;
        }

        float progresoRelativo = Mathf.Clamp((limpiezaActualPorcentaje / meta) * 100f, 0f, 100f);
        float factorNormalizado = progresoRelativo / 100f;

        if (lagoYVientoInstance.isValid() && !string.IsNullOrEmpty(parametroLimpieza))
        {
            lagoYVientoInstance.setParameterByName(parametroLimpieza, progresoRelativo);
        }

        float factorCurva = limpiezaActualPorcentaje > 0f
            ? Mathf.Pow(factorNormalizado, curvaCaidaMusica)
            : 0f;

        volumenMusicaActual = Mathf.Lerp(volumenMusicaInicial, volumenMusicaAlLimpiar, factorCurva);

        if (musicaLagoInstance.isValid() && !controlesAbiertos)
        {
            musicaLagoInstance.setVolume(volumenMusicaActual);
        }
    }

    public void SetPanelAbierto(bool abierto)
    {
        controlesAbiertos = abierto;

        if (musicaLagoInstance.isValid())
        {
            musicaLagoInstance.setVolume(abierto ? volumenMusicaEnPausa : volumenMusicaActual);
        }

        if (lagoYVientoInstance.isValid())
        {
            lagoYVientoInstance.setVolume(abierto ? volumenAmbienteEnPausa : 1f);
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }

        if (CleaningManager.Instance != null)
        {
            CleaningManager.Instance.GoalReached -= IrAVictoria;
        }

        LiberarAudioNivel();
    }

    private void IniciarAudioNivel()
    {
        if (!string.IsNullOrEmpty(eventoMusicaLago))
        {
            musicaLagoInstance = RuntimeManager.CreateInstance(eventoMusicaLago);
            FMOD.RESULT resMusica = musicaLagoInstance.start();
            if (resMusica != FMOD.RESULT.OK)
            {
                Debug.LogWarning($"[FMOD] No se pudo iniciar '{eventoMusicaLago}': {resMusica}");
            }
            else
            {
                musicaLagoInstance.setVolume(volumenMusicaActual);
            }
        }

        if (!string.IsNullOrEmpty(eventoLagoYViento))
        {
            lagoYVientoInstance = RuntimeManager.CreateInstance(eventoLagoYViento);
            FMOD.RESULT resAmbiente = lagoYVientoInstance.start();
            if (resAmbiente != FMOD.RESULT.OK)
            {
                Debug.LogWarning($"[FMOD] No se pudo iniciar '{eventoLagoYViento}': {resAmbiente}");
            }
            ActualizarLimpiezaSegunObjetivo(0f);
        }
    }

    private void DetenerAudioNivel()
    {
        if (musicaLagoInstance.isValid())
        {
            musicaLagoInstance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
        }

        if (lagoYVientoInstance.isValid())
        {
            lagoYVientoInstance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
        }
    }

    private void LiberarAudioNivel()
    {
        if (musicaLagoInstance.isValid())
        {
            musicaLagoInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
            musicaLagoInstance.release();
        }

        if (lagoYVientoInstance.isValid())
        {
            lagoYVientoInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
            lagoYVientoInstance.release();
        }
    }

    private IEnumerator PlayIntro()
    {
        if (objetivoIntroText != null)
        {
            objetivoIntroText.text =
                $"OBJETIVO DE LIMPIEZA\n\n{Mathf.RoundToInt(GameSettings.SelectedGoalPercentage)}%";

            objetivoIntroText.gameObject.SetActive(true);
        }

        if (introAudioSource != null &&
            introAmbientClip != null)
        {
            Debug.Log("[INTRO] Reproduciendo ambiente.");

            introAudioSource.clip = introAmbientClip;
            introAudioSource.Play();
        }

        if (introCamera != null)
        {
            introCamera.gameObject.SetActive(true);
        }

        if (mainCamera != null)
        {
            mainCamera.gameObject.SetActive(false);
        }

        if (playerController != null)
        {
            playerController.enabled = false;
        }

        yield return new WaitForSeconds(introDuration);

        if (introAudioSource != null &&
            introAudioSource.isPlaying)
        {
            introAudioSource.Stop();
        }

        if (introCamera != null)
        {
            introCamera.gameObject.SetActive(false);
        }

        if (mainCamera != null)
        {
            mainCamera.gameObject.SetActive(true);
        }

        if (playerController != null)
        {
            playerController.enabled = true;
        }

        if (objetivoIntroText != null)
        {
            objetivoIntroText.gameObject.SetActive(false);
        }
    }

    public void ToggleControles()
    {
        if (panelControles == null)
        {
            Debug.LogWarning(
                "[GameFlowManager] No se asignó PanelControles.");
            return;
        }

        controlesAbiertos = !controlesAbiertos;
        panelControles.SetActive(controlesAbiertos);
        SetPanelAbierto(controlesAbiertos);
    }

    public void IrAVictoria()
    {
        Debug.Log(
            "[GameFlowManager] Cargando escena Victoria.");

        DetenerAudioNivel();
        SceneManager.LoadScene("Victoria");
    }

    public void IrADerrota()
    {
        Debug.Log(
            "[GameFlowManager] Cargando escena Derrota.");

        DetenerAudioNivel();
        SceneManager.LoadScene("Derrota");
    }
}