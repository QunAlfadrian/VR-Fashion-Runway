using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.Assertions;
using Google.XR.Cardboard;
using System.Collections.Generic;
using System.Collections;
using UnityEditor;
using UnityEngine.Analytics;

public class ReticlePointer : MonoBehaviour
{
    public static ReticlePointer Instance;

    private const float _RETICLE_MAX_DISTANCE = 20f;
    private GameObject _gazedAtObject = null;

    [Header("Raycaster Config")]
    private const int _RETICLE_INTERACTION_DEFAULT_LAYER = 8;
    public LayerMask ReticleInteractionLayerMask = 1 << _RETICLE_INTERACTION_DEFAULT_LAYER;
    [SerializeField] private GraphicRaycaster _graphicRaycaster;
    [SerializeField] private EventSystem _eventSystem;

    [Header("Reticle Pointer UI Object")]
    [SerializeField] private GameObject _reticlePointerUIObject;
    [SerializeField] private Animator _reticlePointerAnimator;
    [SerializeField] private Slider _reticlePointerSlider;
    private int enterHash;
    private int exitHash;

    [Header("Click Timer Config")]
    [SerializeField] private float _clickTimeDelay = 1.0f;
    private Coroutine _clickTimeRoutine;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(this);
        }

        ValidateConstraints();
        _reticlePointerAnimator = _reticlePointerUIObject.GetComponent<Animator>();
        _reticlePointerSlider = _reticlePointerUIObject.GetComponent<Slider>();

        enterHash = Animator.StringToHash("Enter");
        exitHash = Animator.StringToHash("Exit");
    }

    private void ValidateConstraints()
    {
        Assert.IsNotNull(_reticlePointerUIObject, $"{this.name}: Reticle Pointer UI Object is required on ReticlePointer");
    }

    private void Update()
    {
        // Perform UI Raycast
        PointerEventData pointerData = new PointerEventData(_eventSystem);
        pointerData.position = new Vector2(Screen.width / 2, Screen.height / 2);

        List<RaycastResult> uiHits = new List<RaycastResult>();
        _graphicRaycaster.Raycast(pointerData, uiHits);

        GameObject closestUIHit = null;

        if (uiHits.Count > 0)
        {
            closestUIHit = uiHits[0].gameObject;
        }

        if (closestUIHit != null && IsInteractive(closestUIHit))
        {
            if (_gazedAtObject != closestUIHit)
            {
                _gazedAtObject?.SendMessage("OnPointerExit", SendMessageOptions.DontRequireReceiver);
            }

            _gazedAtObject = closestUIHit;
            _gazedAtObject?.SendMessage("OnPointerEnter", SendMessageOptions.DontRequireReceiver);
            PlayEnterAnimation();
        }
        else
        {
            _gazedAtObject?.SendMessage("OnPointerExit", SendMessageOptions.DontRequireReceiver);
            _gazedAtObject = null;
            PlayExitAnimation();
        }
    }

    private IEnumerator ClickDelayTimer()
    {
        yield return new WaitForSeconds(_clickTimeDelay);
    }

    private void PlayEnterAnimation()
    {
        _reticlePointerAnimator.SetBool(exitHash, false);
        _reticlePointerAnimator.SetBool(enterHash, true);
    }

    private void PlayExitAnimation()
    {
        _reticlePointerAnimator.SetBool(enterHash, false);
        _reticlePointerAnimator.SetBool(exitHash, true);
    }

    private bool IsInteractive(GameObject gameObject)
    {
        return (1 << gameObject?.layer & ReticleInteractionLayerMask) != 0;
    }
}
