using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using FMODUnity;

public class GameManager : MonoBehaviour
{
    [Header("Audio")]
    [SerializeField] private StudioEventEmitter musicaAmbientalEmitter;

    [Header("Objetivo de Limpieza")]
    [SerializeField] private TMP_Dropdown objetivos;

    private void Start()
    {
        if (musicaAmbientalEmitter != null && !musicaAmbientalEmitter.IsPlaying())
        {
            musicaAmbientalEmitter.Play();
        }
    }

    public void Jugar()
    {
        if (musicaAmbientalEmitter != null && musicaAmbientalEmitter.IsPlaying())
        {
            musicaAmbientalEmitter.Stop();
        }

        if (objetivos != null)
        {
            switch (objetivos.value)
            {
                case 0:
                    GameSettings.SelectedGoalPercentage = 20f;
                    break;

                case 1:
                    GameSettings.SelectedGoalPercentage = 40f;
                    break;

                case 2:
                    GameSettings.SelectedGoalPercentage = 60f;
                    break;

                case 3:
                    GameSettings.SelectedGoalPercentage = 80f;
                    break;

                case 4:
                    GameSettings.SelectedGoalPercentage = 100f;
                    break;

                default:
                    GameSettings.SelectedGoalPercentage = 60f;
                    break;
            }

            Debug.Log(
                $"Meta seleccionada: {GameSettings.SelectedGoalPercentage}%");
        }

        SceneManager.LoadScene("Acuatico");
    }

    public void VolverAlMenu()
    {
        SceneManager.LoadScene("Inicio");
    }

    public void Salir()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}