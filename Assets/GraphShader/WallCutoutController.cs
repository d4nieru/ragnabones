// ========================================
// SCRIPT C#: WallCutoutController.cs
// ========================================
// À placer sur votre caméra ou un objet vide dans la scène

using UnityEngine;
using System.Collections.Generic;

public class WallCutoutController : MonoBehaviour
{
    [Header("Target Settings")]
    [Tooltip("Le joueur ou l'objet à suivre")]
    public Transform target;

    [Header("Cutout Settings")]
    [Range(0.5f, 10f)]
    public float cutoutRadius = 2.5f;

    [Range(0f, 2f)]
    public float edgeSoftness = 0.5f;

    [Range(0f, 3f)]
    public float falloffDistance = 1.0f;

    [Header("Detection Settings")]
    [Tooltip("Layer des murs/obstacles")]
    public LayerMask obstacleLayer;

    [Tooltip("Distance maximale de détection")]
    public float maxDetectionDistance = 50f;

    [Header("Visual Settings")]
    public Color cutoutTint = new Color(1f, 1f, 1f, 0.3f);

    [Header("Performance")]
    [Tooltip("Mettre à jour tous les X frames (1 = chaque frame)")]
    public int updateEveryNFrames = 1;

    private Camera mainCamera;
    private List<Material> affectedMaterials = new List<Material>();
    private int frameCounter = 0;

    // Noms des propriétés du shader
    private static readonly int CutoutPosID = Shader.PropertyToID("_CutoutPos");
    private static readonly int CutoutRadiusID = Shader.PropertyToID("_CutoutRadius");
    private static readonly int EdgeSoftnessID = Shader.PropertyToID("_EdgeSoftness");
    private static readonly int CutoutColorID = Shader.PropertyToID("_CutoutColor");
    private static readonly int FalloffDistanceID = Shader.PropertyToID("_FalloffDistance");

    void Start()
    {
        mainCamera = GetComponent<Camera>();
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }

        if (target == null)
        {
            Debug.LogWarning("WallCutoutController: Aucune cible assignée ! Recherche du joueur...");
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                target = player.transform;
            }
        }

        // Trouver tous les objets avec le shader WallCutout
        FindAllWallCutoutObjects();
    }

    void FindAllWallCutoutObjects()
    {
        affectedMaterials.Clear();

        // Rechercher tous les renderers dans la scène
        Renderer[] allRenderers = FindObjectsOfType<Renderer>();

        foreach (Renderer renderer in allRenderers)
        {
            foreach (Material mat in renderer.materials)
            {
                if (mat.shader.name == "Custom/WallCutout")
                {
                    affectedMaterials.Add(mat);
                }
            }
        }

        Debug.Log($"WallCutoutController: {affectedMaterials.Count} matériaux avec shader WallCutout détectés");
    }

    void LateUpdate()
    {
        if (target == null || mainCamera == null)
            return;

        // Optimisation : ne pas mettre à jour chaque frame
        frameCounter++;
        if (frameCounter % updateEveryNFrames != 0)
            return;

        // Raycaster de la caméra vers le joueur
        Vector3 directionToTarget = target.position - mainCamera.transform.position;
        float distanceToTarget = directionToTarget.magnitude;

        RaycastHit[] hits = Physics.RaycastAll(
            mainCamera.transform.position,
            directionToTarget.normalized,
            distanceToTarget,
            obstacleLayer
        );

        // Mettre à jour tous les matériaux
        UpdateAllMaterials(target.position);

        // Debug visuel (optionnel)
        if (hits.Length > 0)
        {
            Debug.DrawLine(mainCamera.transform.position, target.position, Color.red);
        }
        else
        {
            Debug.DrawLine(mainCamera.transform.position, target.position, Color.green);
        }
    }

    void UpdateAllMaterials(Vector3 cutoutPosition)
    {
        foreach (Material mat in affectedMaterials)
        {
            if (mat != null)
            {
                mat.SetVector(CutoutPosID, cutoutPosition);
                mat.SetFloat(CutoutRadiusID, cutoutRadius);
                mat.SetFloat(EdgeSoftnessID, edgeSoftness);
                mat.SetColor(CutoutColorID, cutoutTint);
                mat.SetFloat(FalloffDistanceID, falloffDistance);
            }
        }
    }

    // Méthode pour rafraîchir la liste des matériaux (utile si vous instanciez des objets)
    public void RefreshMaterials()
    {
        FindAllWallCutoutObjects();
    }

    void OnDrawGizmos()
    {
        if (target != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(target.position, cutoutRadius);
        }
    }
}