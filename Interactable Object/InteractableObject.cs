using UnityEngine;

public class InteractableObject : MonoBehaviour
{
    private const float _minObjectDistance = 2.5f;
    private const float _maxObjectDistance = 3.5f;
    private const float _gazeTime = 1f;

    public void OnPointerEnter()
    {
        Debug.Log("On Pointer Enter!");
    }

    public void OnPointerExit()
    {
        Debug.Log("On Pointer Exit!");
    }

    public void OnPointerClick()
    {
        Debug.Log("On Pointer click!");
    }
}
