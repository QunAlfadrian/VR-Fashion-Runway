using System;
using System.Collections;
using Unity.Mathematics;
using UnityEngine;

public class AnimatorRootMotion : MonoBehaviour
{
    public bool ApplyRootMotion = true;

    [SerializeField] private Rigidbody _rigidbody = null;
    [SerializeField] private float _rotationDuration = .5f;
    private Animator _animator = null;
    private Coroutine _snapCoroutine;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
    }

    private void OnAnimatorMove()
    {
        if (ApplyRootMotion)
        {
            MoveRootMotion();
        }
    }

    private void MoveRootMotion()
    {
        Vector3 newPosition = transform.position + _animator.deltaPosition;
        _rigidbody.MovePosition(newPosition);
        Quaternion newRotation = _rigidbody.rotation * _animator.deltaRotation;
        _rigidbody.MoveRotation(newRotation);
    }

    public void SnapPostTurnRotation(float expectedAngle)
    {
        if (_snapCoroutine != null)
        {   
            StopCoroutine(_snapCoroutine);
        }
        _snapCoroutine = StartCoroutine(SnapRotationCoroutine(expectedAngle, _rotationDuration));
    }

    private IEnumerator SnapRotationCoroutine(float expectedAngle, float duration)
    {
        Vector3 currentEuler = _rigidbody.rotation.eulerAngles;
        float snappedY = Mathf.Round(currentEuler.y / expectedAngle) * expectedAngle;

        Quaternion startRotation = _rigidbody.rotation;
        Quaternion targetRotation = Quaternion.Euler(currentEuler.x, snappedY, currentEuler.z);

        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            float t = elapsedTime / duration;
            _rigidbody.MoveRotation(Quaternion.Slerp(startRotation, targetRotation, t));

            elapsedTime += Time.deltaTime;

            yield return null;
        }

        _rigidbody.MoveRotation(targetRotation);
    }
}
