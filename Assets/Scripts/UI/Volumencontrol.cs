/**************************
- Proyecto: LimpiezaMarina
- Universidad de la Ciudad de Buenos Aires
- Periodo: 2do cuatrimestre 2026
- Materia: Programación 2
- Integrantes: Ariana Ruiz, Ruth Wulf
- Función: Conecta cada slider de volumen del menú con el Bus general o un VCA de FMOD.
 *********************************************************************************************/

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using FMODUnity;
using FMOD.Studio;

[RequireComponent(typeof(Slider))]
public class VolumenControl : MonoBehaviour, IPointerUpHandler
{
    public enum CanalAudio
    {
        General,
        Musica,
        Efectos,
        Ambiente
    }

    [Header("Configuración FMOD")]
    [SerializeField] private CanalAudio canal = CanalAudio.General;
    [SerializeField, Range(0f, 1f)] private float valorPorDefecto = 0.8f;

    private Slider slider;
    private Bus masterBus;
    private VCA vcaSeleccionado;
    private string clavePlayerPrefs;

    private void Awake()
    {
        slider = GetComponent<Slider>();

        switch (canal)
        {
            case CanalAudio.Musica:
                clavePlayerPrefs = "Volumen_Musica";
                vcaSeleccionado = RuntimeManager.GetVCA("vca:/Musica");
                break;

            case CanalAudio.Efectos:
                clavePlayerPrefs = "Volumen_Efectos";
                vcaSeleccionado = RuntimeManager.GetVCA("vca:/Efectos");
                break;

            case CanalAudio.Ambiente:
                clavePlayerPrefs = "Volumen_Ambiente";
                vcaSeleccionado = RuntimeManager.GetVCA("vca:/Ambiente");
                break;

            default:
                clavePlayerPrefs = "VolumenGeneral";
                masterBus = RuntimeManager.GetBus("bus:/");
                break;
        }

        slider.minValue = 0f;
        slider.maxValue = 1f;

        float guardado = PlayerPrefs.GetFloat(clavePlayerPrefs, valorPorDefecto);

        slider.SetValueWithoutNotify(guardado);
        AplicarVolumen(guardado);

        slider.onValueChanged.AddListener(CambiarVolumen);
    }

    private void OnDestroy()
    {
        if (slider != null)
        {
            slider.onValueChanged.RemoveListener(CambiarVolumen);
        }
    }

    private void CambiarVolumen(float valor)
    {
        AplicarVolumen(valor);
        PlayerPrefs.SetFloat(clavePlayerPrefs, valor);
    }

    private void AplicarVolumen(float valor)
    {
        if (canal == CanalAudio.General)
        {
            if (masterBus.isValid())
            {
                masterBus.setVolume(valor);
            }
        }
        else
        {
            if (vcaSeleccionado.isValid())
            {
                vcaSeleccionado.setVolume(valor);
            }
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        PlayerPrefs.Save();
    }
}