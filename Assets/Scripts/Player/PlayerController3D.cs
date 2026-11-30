/**************************
 * Proyecto: LimpiezaMarina
 * Universidad de la Ciudad de Buenos Aires
 * Periodo: 2do cuatrimestre 2026
 * Materia: Programación 2
 * Integrantes: Ariana Ruiz, Ruth Wulf
 * Función: Controlador principal del jugador (Aqua-Drone).
 * Explicación: Gestiona movimiento, orientación mediante mouse,
 * disparo de burbujas y activación temporal del cono recolector.
 * Además limita la navegación al área de agua utilizando el Terrain.
 *********************************************************************************************/

using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using FMODUnity;

[RequireComponent(typeof(CharacterController))]
public class PlayerController3D : MonoBehaviour
{
    [Header("Configuración de Movimiento")]
    [SerializeField] private float moveSpeed = 6.0f;
    [SerializeField] private LayerMask groundLayer;

    [Header("Límites del Lago")]
    [SerializeField] private Terrain terrain;
    [SerializeField] private float waterY = 0f;

    [SerializeField]
    [Tooltip("Margen de seguridad respecto a la costa. Valores más negativos alejan al dron de la orilla.")]
    private float coastOffset = -0.05f;

    [Header("Referencias de Ataque")]
    [SerializeField] private Transform firePoint;
    [SerializeField] private GameObject scannerConeObject;
    [SerializeField] private ObjectPool bubblePool;

    [Header("FMOD Audio")]
    [SerializeField] private string eventoBurbujas = "event:/burbuja sonido ataque";

    [Header("Visor")]
    [SerializeField] private Transform visor;
    [SerializeField] private float visorDistance = 1.2f;

    [Header("Configuración del Cono")]
    [SerializeField] private float scannerDuration = 0.3f;

    private CharacterController characterController;
    private Camera mainCamera;
    private bool isScanning = false;

    private Vector3 currentMoveDirection;
    private Vector3 visorIdlePosition;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
        mainCamera = Camera.main;

        if (visor != null)
        {
            visorIdlePosition = visor.localPosition;
        }

        if (scannerConeObject != null)
        {
            scannerConeObject.SetActive(false);
        }
    }

    private void Start()
    {
        if (terrain != null)
        {
            float terrainHeight =
                terrain.SampleHeight(transform.position)
                + terrain.transform.position.y;
        }
    }

    private void Update()
    {
        HandleMovement();
        HandleRotationToMouse();
        UpdateVisorPosition();
        HandleAttacks();
    }

    private void HandleMovement()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        Vector3 moveDirection =
            new Vector3(horizontal, 0f, vertical).normalized;

        currentMoveDirection = moveDirection;

        if (moveDirection.magnitude < 0.1f)
            return;

        Vector3 delta =
            moveDirection *
            moveSpeed *
            Time.deltaTime;

        Vector3 nextPosition =
            transform.position + delta;

        if (IsWater(nextPosition))
        {
            characterController.Move(delta);
        }
        else
        {
            float terrainHeight =
                terrain.SampleHeight(nextPosition)
                + terrain.transform.position.y;

            // Permite deslizar por la costa

            Vector3 deltaX =
                new Vector3(delta.x, 0f, 0f);

            Vector3 deltaZ =
                new Vector3(0f, 0f, delta.z);

            if (IsWater(transform.position + deltaX))
            {
                characterController.Move(deltaX);
            }
            else if (IsWater(transform.position + deltaZ))
            {
                characterController.Move(deltaZ);
            }
        }
    }

    private bool IsWater(Vector3 position)
    {
        if (terrain == null)
            return true;

        float terrainHeight =
            terrain.SampleHeight(position)
            + terrain.transform.position.y;

        return terrainHeight <= waterY + coastOffset;
    }

    private void UpdateVisorPosition()
    {
        if (visor == null)
            return;

        float radius = Mathf.Abs(visorIdlePosition.z);

        if (currentMoveDirection.sqrMagnitude < 0.01f)
        {
            visor.localPosition =
                Vector3.Lerp(
                    visor.localPosition,
                    visorIdlePosition,
                    10f * Time.deltaTime);

            return;
        }

        Vector3 localMoveDirection =
            transform.InverseTransformDirection(
                currentMoveDirection);

        localMoveDirection.y = 0f;

        if (localMoveDirection.sqrMagnitude < 0.001f)
            return;

        localMoveDirection.Normalize();

        Vector3 targetPosition =
            new Vector3(
                localMoveDirection.x * radius,
                visorIdlePosition.y,
                localMoveDirection.z * radius);

        visor.localPosition =
            Vector3.Lerp(
                visor.localPosition,
                targetPosition,
                12f * Time.deltaTime);
    }

    private void HandleRotationToMouse()
    {
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);

        Plane waterPlane =
            new Plane(
                Vector3.up,
                new Vector3(
                    0,
                    transform.position.y,
                    0));

        if (waterPlane.Raycast(ray, out float rayDistance))
        {
            Vector3 pointToLook =
                ray.GetPoint(rayDistance);

            Vector3 lookDirection =
                pointToLook - transform.position;

            lookDirection.y = 0f;

            if (lookDirection.sqrMagnitude > 0.001f)
            {
                transform.rotation =
                    Quaternion.LookRotation(
                        lookDirection);
            }
        }
    }

    private void HandleAttacks()
    {
        if (Input.GetMouseButtonDown(0) &&
            !EventSystem.current.IsPointerOverGameObject())
        {
            ExecuteRangedAttack();
        }

        if ((Input.GetMouseButtonDown(1) ||
            Input.GetKeyDown(KeyCode.Space))
            && !isScanning
            && !EventSystem.current.IsPointerOverGameObject())
        {
            StartCoroutine(ActivateCollectorCone());
        }
    }

    private void ExecuteRangedAttack()
    {
        if (bubblePool == null || firePoint == null)
            return;

        GameObject bubble =
            bubblePool.GetPooledObject();

        if (bubble != null)
        {
            bubble.transform.position =
                firePoint.position;

            bubble.transform.rotation =
                firePoint.rotation;

            bubble.SetActive(true);

            if (!string.IsNullOrEmpty(eventoBurbujas))
            {
                RuntimeManager.PlayOneShot(eventoBurbujas);
            }
        }
    }

    private IEnumerator ActivateCollectorCone()
    {
        isScanning = true;

        if (scannerConeObject != null)
        {
            scannerConeObject.SetActive(true);
        }

        yield return new WaitForSeconds(
            scannerDuration);

        if (scannerConeObject != null)
        {
            scannerConeObject.SetActive(false);
        }

        isScanning = false;
    }
}