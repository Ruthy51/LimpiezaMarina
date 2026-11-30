using System.Collections;
using UnityEngine;
using FMODUnity;

public class EnemyMeleeAttack : EnemyAttack
{
    [Header("FMOD Audio")]
    [Tooltip("Evento de FMOD para el golpe en el frame de impacto")]
    [SerializeField] private string eventoGolpe = "event:/Golpe";

    [Tooltip("Evento de FMOD para el rugido al iniciar el ataque (déjalo vacío si no lo usas acá)")]
    [SerializeField] private string eventoRugido = "event:/monstruo (mp3cut.net)";

    [Header("Depuración")]
    [SerializeField] private float bannerDuration = 1.5f;

    private bool showBanner = false;
    private string bannerMessage = "";

    private GameObject currentTarget;

    public override void ExecuteAttack()
    {
        // No se utiliza directamente.
    }

    public void ExecuteMeleeAttack(GameObject target)
    {
        if (!CanAttack())
            return;

        Debug.Log(
            $"[MELEE START] Objetivo: {target.name} | " +
            $"Distancia inicio: {Vector3.Distance(transform.position, target.transform.position):F2} | " +
            $"Frame: {Time.frameCount}");

        RegisterAttack();

        if (!string.IsNullOrEmpty(eventoRugido))
        {
            // Prueba rápida (sin posición 3D) para verificar si el evento suena en Unity:
            RuntimeManager.PlayOneShot(eventoRugido);

            // Versión 3D con posición del monstruo (descomentar cuando confirmes que suena):
            // RuntimeManager.PlayOneShot(eventoRugido, transform.position);
        }

        currentTarget = target;

        if (animator != null)
        {
            Debug.Log(
                $"[MELEE START] Lanzando trigger TackleAttack | Frame: {Time.frameCount}");

            animator.SetTrigger("TackleAttack");
        }
    }

    /// <summary>
    /// Animation Event ubicado en el frame de impacto.
    /// </summary>
    public void OnMeleeImpactFrame()
    {
        Debug.Log(
            $"[MELEE IMPACT] Frame de impacto recibido | Frame: {Time.frameCount}");

        if (currentTarget != null)
        {
            float distance =
                Vector3.Distance(
                    transform.position,
                    currentTarget.transform.position);

            Debug.Log(
                $"[MELEE IMPACT] Target: {currentTarget.name} | " +
                $"Distancia actual: {distance:F2}");
        }
        else
        {
            Debug.LogWarning(
                "[MELEE IMPACT] currentTarget es NULL");
        }

        if (!string.IsNullOrEmpty(eventoGolpe))
        {
            RuntimeManager.PlayOneShot(eventoGolpe, transform.position);
        }

        if (currentTarget != null &&
            currentTarget.TryGetComponent<IDamageable>(
                out IDamageable damageable))
        {
            Debug.Log(
                $"[MELEE IMPACT] Aplicando daño: {damage}");

            damageable.TakeDamage(damage);

            currentTarget.SendMessage(
                "OnEnemyImpact",
                SendMessageOptions.DontRequireReceiver);
        }
        else
        {
            Debug.LogWarning(
                "[MELEE IMPACT] No se encontró un objetivo válido para dañar.");
        }
    }

    private IEnumerator DisplayBanner(string message)
    {
        bannerMessage = message;
        showBanner = true;

        Debug.Log(
            $"<color=red><b>[MELEE]</b> {message}</color>");

        yield return new WaitForSeconds(bannerDuration);

        showBanner = false;
    }

    private void OnGUI()
    {
        if (!showBanner)
            return;

        GUIStyle boxStyle = new GUIStyle(GUI.skin.box);

        boxStyle.fontSize = 20;
        boxStyle.fontStyle = FontStyle.Bold;
        boxStyle.normal.textColor = Color.yellow;
        boxStyle.alignment = TextAnchor.MiddleCenter;

        GUI.Box(
            new Rect(Screen.width / 2 - 250, 40, 500, 50),
            bannerMessage,
            boxStyle);
    }
}