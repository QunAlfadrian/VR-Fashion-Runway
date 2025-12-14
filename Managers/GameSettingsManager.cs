using UnityEngine;

public class GameSettingsManager : MonoBehaviour
{
    [SerializeField][Range(30, 120, order = 1)] private int fpsRate = 60;

    void Awake()
    {
        SetFPS();
    }

    public void SetFPS()
    {
        Application.targetFrameRate = fpsRate;
    }
}
