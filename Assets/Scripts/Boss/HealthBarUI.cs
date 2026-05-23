using UnityEngine;
using UnityEngine.UI;

public class HealthBarUI : MonoBehaviour
{
    [SerializeField] private Slider slider;

    void Awake()
    {
        if (slider == null)
            slider = GetComponent<Slider>();
    }

    public void SetMaxHP(int max)
    {
        slider.maxValue = max;
        slider.value = max;
    }

    public void SetHP(int hp)
    {
        slider.value = hp;
    }
}
