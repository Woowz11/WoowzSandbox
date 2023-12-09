using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class FPSLimit : MonoBehaviour
{
    public TMP_Text FPSText;
    public PlayerData PD;

    private void Awake()
    {
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = PD.FPSLimit;
    }

    private void Update()
    {
        if(Application.targetFrameRate != PD.FPSLimit)
        {
            Application.targetFrameRate = PD.FPSLimit;
        }

        FPSText.text = "FPS: "+Mathf.Round(1/Time.smoothDeltaTime);
    }
}
