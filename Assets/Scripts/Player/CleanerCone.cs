using UnityEngine;
using FMODUnity;

public class CleanerCone : MonoBehaviour
{
    [Header("FMOD Audio")]
    [SerializeField] private string eventoAgarre = "event:/sonidoAgarre";

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") ||
            other.gameObject.layer == LayerMask.NameToLayer("Player"))
        {
            return;
        }

        if (other.gameObject.name.Contains("WaterSurface"))
        {
            return;
        }

        if (other.TryGetComponent<Contaminant>(out Contaminant contaminant))
        {
            Debug.Log(
                $"[CleanerCone] Contaminante recolectado: {other.gameObject.name}");

            if (!string.IsNullOrEmpty(eventoAgarre))
            {
                RuntimeManager.PlayOneShot(eventoAgarre);
            }

            contaminant.Collect();
        }
    }
}