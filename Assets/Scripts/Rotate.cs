using UnityEngine;

/// <summary>
/// Fait tourner l'objet sur lui-même en continu autour d'un axe choisi.
/// Utile pour l'affichage automatique des modèles 3D en réalité augmentée.
/// </summary>
public class Rotate : MonoBehaviour
{
    [Header("Paramètres de rotation")]
    [Tooltip("Vitesse de rotation en degrés par seconde.")]
    [SerializeField] private float speed = 50f;

    [Tooltip("Axe autour duquel l'objet tourne.")]
    [SerializeField] private Vector3 rotationAxis = Vector3.up;

    [Tooltip("Active ou désactive la rotation automatique.")]
    [SerializeField] private bool isRotating = true;

    [Tooltip("Espace de rotation : Self (axe local) ou World (axe global).")]
    [SerializeField] private Space rotationSpace = Space.Self;

    private void Update()
    {
        if (!isRotating) return;

        transform.Rotate(rotationAxis.normalized * speed * Time.deltaTime, rotationSpace);
    }

    /// <summary>
    /// Active ou coupe la rotation (utile pour un bouton "Pause", par exemple).
    /// </summary>
    public void SetRotating(bool value)
    {
        isRotating = value;
    }

    /// <summary>
    /// Change la vitesse de rotation à la volée.
    /// </summary>
    public void SetSpeed(float newSpeed)
    {
        speed = newSpeed;
    }
}