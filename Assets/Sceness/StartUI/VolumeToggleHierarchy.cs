using UnityEngine;

public class VolumeToggleHierarchy : MonoBehaviour
{
    [SerializeField] private GameObject iconOn;   // Icon_On 오브젝트
    [SerializeField] private GameObject iconOff;  // Icon_Off 오브젝트

    private bool muted;

    void Awake()
    {
        muted = PlayerPrefs.GetInt("muted", 0) == 1;
        Apply();
    }

    public void Toggle()
    {
        muted = !muted;
        PlayerPrefs.SetInt("muted", muted ? 1 : 0);
        Apply();
    }

    private void Apply()
    {
        AudioListener.pause = muted;

        if (iconOn) iconOn.SetActive(!muted);
        if (iconOff) iconOff.SetActive(muted);
    }
}
