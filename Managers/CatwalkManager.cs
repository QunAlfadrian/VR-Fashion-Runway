using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CatwalkManager : MonoBehaviour
{
    public static CatwalkManager Instance;

    // External References
    [SerializeField] private GameObject _testLeoAvatar; 

    [Header("Male Spawn Settings")]
    [SerializeField] private Vector3 _spawnPoint;
    [SerializeField] private float _spawnPointRotationOffset;
    [SerializeField] private float _spawnTimeOffset = 6;

    [Header("Avatar Data List")]
    [SerializeField] private string AVATAR_DATA_PATH = "Avatar Data";
    [SerializeField] private List<AvatarDataSO> _avatarDataLists = new List<AvatarDataSO>();
    private Queue<AvatarDataSO> _avatarDataQueue = new Queue<AvatarDataSO>();
    
    private Coroutine _spawnAvatarRoutine = null;

    private void Awake()
    {
        InitiateSingleton();
        PopulateAvatarDataList();
    }

    private void Start()
    {
        InitiateSpawnAvatarRoutine();
    }

    private void InitiateSingleton()
    {
        if (Instance == null)
        {
            Instance = this;
        } else
        {
            Destroy(this);
        }
    }

    private void PopulateAvatarDataList()
    {
        AvatarDataSO[] avatarDataObjects = Resources.LoadAll<AvatarDataSO>(AVATAR_DATA_PATH);
        foreach (AvatarDataSO avatarData in avatarDataObjects)
        {
            _avatarDataLists.Add(avatarData);
            _avatarDataQueue.Enqueue(avatarData);
        }
    }

    private void SpawnAvatar(AvatarDataSO avatarData)
    {
        AvatarDataSO currentAvatar = avatarData;
        GameObject avatar = AvatarPoolingManager.Instance.RequestAvatar(currentAvatar.SelectedAvatarType);

        // we move the avatar to the catwalk spawn point
        avatar.transform.position = _spawnPoint;
        Vector3 currentEuler = avatar.transform.rotation.eulerAngles;
        float newRotation = currentEuler.y + _spawnPointRotationOffset;
        avatar.transform.rotation = Quaternion.Euler(currentEuler.x, newRotation, currentEuler.z);

        // we assign the avatar data to the avatar animation controller so
        // that later on it can return to avatar pool correctly
        AvatarAnimationController avatarControl = avatar.GetComponent<AvatarAnimationController>();
        avatarControl.SetAvatarData(currentAvatar);

        // we activate the avatar so that the runtime logic applies
        avatar.gameObject.SetActive(true);

        // we enqueue the current avatar transform to camera follow manager target 
        // queue to display on the big screen
        CameraProfileFollowManager.Instance.EnqueueFollowTarget(avatar.transform);
    }

    private void InitiateSpawnAvatarRoutine()
    {
        _spawnAvatarRoutine = StartCoroutine(SpawnAvatarCoroutine());
    }

    private IEnumerator SpawnAvatarCoroutine()
    {
        AvatarDataSO currentAvatar = _avatarDataQueue.Dequeue();
        SpawnAvatar(currentAvatar);
        yield return new WaitForSeconds(_spawnTimeOffset);
        if (_avatarDataQueue.Count > 0)
        {
            _spawnAvatarRoutine = StartCoroutine(SpawnAvatarCoroutine());
        }
    }
}
