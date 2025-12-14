using UnityEngine;

public class AvatarAnimationController : MonoBehaviour
{
    // External References
    [SerializeField] private Animator _animator;

    // Animation Hash
    private int BeginWalkHash;
    private int TurnRightHash;
    private int TurnLeftHash;
    private int TurnAroundHash;

    // Avatar Property
    [SerializeField] private AvatarDataSO _avatarData;
    private string _garmentsParentName = "body";

    private void Awake()
    {
        if (_animator == null)
        {
            _animator = GetComponent<Animator>();
        }

        InitiateAnimationHash();
    }

    private void InitiateAnimationHash()
    {
        BeginWalkHash = Animator.StringToHash("BeginWalk");
        TurnRightHash = Animator.StringToHash("TurnRight");
        TurnLeftHash = Animator.StringToHash("TurnLeft");
        TurnAroundHash = Animator.StringToHash("TurnAround");
    }

    public void SetAvatarData(AvatarDataSO avatarData)
    {
        this._avatarData = avatarData;
        SetGarment();
    }

    public AvatarDataSO GetAvatarData()
    {
        return _avatarData;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("TurnAroundTrigger"))
        {
            TurnAround();
        }
        else if (other.CompareTag("TurnRightTrigger"))
        {
            TurnRight();
        }
        else if (other.CompareTag("TurnLeftTrigger"))
        {
            TurnLeft();
        }
        else if (other.CompareTag("DestroyTrigger"))
        {
            AvatarPoolingManager.Instance.ReturnAvatar(_avatarData.SelectedAvatarType, this.gameObject);
        }
        else if (other.CompareTag("CameraFollowTargetTrigger"))
        {
            CameraProfileFollowManager.Instance.SwitchFollowTarget();
        }
    }

    private void TurnRight()
    {
        _animator.SetTrigger(TurnRightHash);
    }

    private void TurnLeft()
    {
        _animator.SetTrigger(TurnLeftHash);
    }

    private void TurnAround()
    {
        _animator.SetTrigger(TurnAroundHash);
        _animator.SetTrigger(BeginWalkHash);
    }

    public void SetGarment()
    {
        Transform garmentParent = this.transform.Find(_garmentsParentName);
        int garmentCount = garmentParent.childCount;

        for (int idx = 0; idx < garmentCount; idx++)
        {
            GameObject garment = garmentParent.GetChild(idx).gameObject;
            if (garment.name == _avatarData.SelectedGarment.name)
            {
                Debug.Log($"Hello This is true from {this.name}");
                garment.SetActive(true);
            }
        }
    }
}
