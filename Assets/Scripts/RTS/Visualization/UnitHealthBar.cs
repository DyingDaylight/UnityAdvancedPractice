using System;
using RTS.Units;
using UnityEngine;
using UnityEngine.UI;

public class UnitHealthBar : MonoBehaviour
{
    [SerializeField] private Canvas canvas;
    [SerializeField] private Unit unit;
    [SerializeField] private Slider slider;
    [SerializeField] private Image image;
    
    private Camera targetCamera;

    private void Awake()
    {
        targetCamera = Camera.main;
    }
    
    private void OnEnable()
    {
        unit.Health.OnHealthChanged += UpdateHealth;
    }

    private void OnDisable()
    {
        unit.Health.OnHealthChanged -= UpdateHealth;
    }
    
    private void LateUpdate()
    {
        transform.rotation = targetCamera.transform.rotation;
    }

    private void UpdateHealth(int currentHealth, int maxHealth)
    {
        slider.maxValue = maxHealth;
        slider.value = currentHealth;
        
        if (currentHealth <= 0)
            canvas.enabled = false;
    }

    private void Start()
    {
        switch (unit.Team)
        {
            case Team.Player:
                image.color = Color.green;
                break;
            case Team.Enemy:
                image.color = Color.red;
                break;
        }
        
        UpdateHealth(unit.Health.CurrentHealth, unit.Health.MaxHealth);
    }
}
