using UnityEngine;

// Element mapy. Własność osady przyjmuje barwę drużyny i znika razem z jej zamkiem.
public sealed class MapProp : MonoBehaviour
{
    [Tooltip("0 niebiescy, 1 czerwoni, 2 złoci, 3 zieloni, -1 niczyje")] public int team=-1;
    [Tooltip("Promień cienia w metrach")] public float shadow=.6f;
}
