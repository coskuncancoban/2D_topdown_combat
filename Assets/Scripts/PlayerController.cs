using UnityEngine;

public class denmono : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 1f;
    /* what is [SerializeField]?
     * it allows private fields to be visible and editable in the Unity Inspector.
     * without it, private fields would not show up in the Inspector.
     * we use private variables to encapsulate data and prevent direct access from other classes,
     * so [SerializeField] provides a way to keep the variable private while still allowing designers
     */
}
