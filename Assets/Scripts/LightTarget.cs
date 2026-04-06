using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class LightTarget : MonoBehaviour
{
    [Header("Eventos")]
    public UnityEvent onActivate;    // abre puerta, activa plataforma, etc.
    public UnityEvent onDeactivate;

    [Header("Visual")]
    public SpriteRenderer indicatorSprite; // el sprite que cambia de color
    public Color activeColor = Color.yellow;
    public Color inactiveColor = Color.gray;

    private bool isActive = false;
    private static List<LightTarget> allTargets = new List<LightTarget>();

    void OnEnable() => allTargets.Add(this);
    void OnDisable() => allTargets.Remove(this);

    public static void DeactivateAll()
    {
        foreach (var t in allTargets)
            t.SetActive(false);
    }

    public void Activate() => SetActive(true);

    private void SetActive(bool value)
    {
        if (isActive == value) return;
        isActive = value;

        if (indicatorSprite != null)
            indicatorSprite.color = isActive ? activeColor : inactiveColor;

        if (isActive) onActivate?.Invoke();
        else onDeactivate?.Invoke();
    }
}