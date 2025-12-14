using System.Collections.Generic;
using UnityEngine;

public class CameraProfileFollowManager : MonoBehaviour
{
    public static CameraProfileFollowManager Instance;
    [SerializeField] private Transform _followCamera;
    [SerializeField] private Transform _followSpotlightLeft;
    [SerializeField] private Transform _followSpotlightMiddle;
    [SerializeField] private Transform _followSpotlightRight;
    [SerializeField] private Vector3 _velocity = new Vector3(0, 0, 1);
    [SerializeField] private float _smoothTime = .25f;

    private Queue<Transform> _followTargetQueue = new Queue<Transform>();
    [SerializeField] private Transform _currentFollowTarget;

    private void Awake()
    {
        InitiateSingletion();
    }

    private void Start()
    {
        _followCamera.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (_currentFollowTarget != null)
        {
            HandleFollowSpotlight();
        }
    }

    private void LateUpdate()
    {
        if (_currentFollowTarget != null)
        {
            HandleFollowCamera();
        }
    }

    private void InitiateSingletion()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(this);
        }
    }

    public void EnqueueFollowTarget(Transform target)
    {
        _followTargetQueue.Enqueue(target);
    }

    public void SwitchFollowTarget()
    {
        if (!_followCamera.gameObject.activeSelf)
        {
            _followCamera.gameObject.SetActive(true);
        }

        if (_followTargetQueue.Count > 0)
        {
            _currentFollowTarget = _followTargetQueue.Dequeue();
        }
        else
        {
            _followCamera.gameObject.SetActive(false);
        }
    }

    private void HandleFollowCamera()
    {
        Vector3 currentPosition = _followCamera.position;
            Vector3 followTargetPosition = _currentFollowTarget.position;
            Vector3 targetPosition = new Vector3(
                followTargetPosition.x, 
                currentPosition.y,
                followTargetPosition.z
            );
            _followCamera.position = Vector3.SmoothDamp(
                _followCamera.position, 
                targetPosition, 
                ref _velocity, 
                _smoothTime
            );
    }

    private void HandleFollowSpotlight()
    {
        _followSpotlightLeft?.LookAt(_currentFollowTarget);
        _followSpotlightMiddle?.LookAt(_currentFollowTarget);
        _followSpotlightRight?.LookAt(_currentFollowTarget);
    }
}
