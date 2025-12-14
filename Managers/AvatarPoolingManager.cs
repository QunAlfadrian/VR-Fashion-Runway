using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class AvatarPoolingManager : MonoBehaviour
{
    public static AvatarPoolingManager Instance;

    [SerializeField][Range(5, 10)] private int _avatarCount = 7;
    [SerializeField] private Vector3 _poolPosition;
    private Queue<GameObject> _leoAvatarQueue = new Queue<GameObject>();
    private Queue<GameObject> _yunaAvatarQueue = new Queue<GameObject>();

    private const string LEO_AVATAR_PATH = "Prefabs/Leo Rig With Garments";
    private const string YUNA_AVATAR_PATH = "Prefabs/Yuna Rig With Garments";

    private void Awake()
    {
        InitiateSingleton();
        PopulateAvatarList();
    }

    private void InitiateSingleton()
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

    private void PopulateAvatarList()
    {
        GameObject leoAvatar = Resources.Load<GameObject>(LEO_AVATAR_PATH);
        GameObject yunaAvatar = Resources.Load<GameObject>(YUNA_AVATAR_PATH);

        for (int i = 0; i < _avatarCount; i++)
        {
            GameObject leoObject = InstantiateAvatar(leoAvatar);
            GameObject yunaObject = InstantiateAvatar(yunaAvatar);

            _leoAvatarQueue.Enqueue(leoObject);
            _yunaAvatarQueue.Enqueue(yunaObject);
        }
    }

    private GameObject InstantiateAvatar(GameObject avatar)
    {
        GameObject instantiated = Instantiate(avatar, _poolPosition, avatar.transform.rotation);
        DeactivateAvatar(instantiated);
        return instantiated;
    }

    public GameObject RequestAvatar(AvatarDataSO.AvatarType avatarType)
    {
        GameObject avatar = null;
        if (avatarType == AvatarDataSO.AvatarType.Leo)
        {
            avatar = _leoAvatarQueue.Dequeue();
            Debug.Log($"Request Leo, left {_leoAvatarQueue.Count}");
        }
        else
        {
            avatar = _yunaAvatarQueue.Dequeue();
            Debug.Log($"Request Yuna, left {_yunaAvatarQueue.Count}");
        }
        avatar.transform.SetParent(null);
        return avatar;
    }

    public void ReturnAvatar(AvatarDataSO.AvatarType avatarType, GameObject avatar)
    {
        if (avatarType == AvatarDataSO.AvatarType.Leo)
        {
            _leoAvatarQueue.Enqueue(avatar);
        }
        else
        {
            _yunaAvatarQueue.Enqueue(avatar);
        }
        DeactivateAvatar(avatar);
    }

    private void DeactivateAvatar(GameObject avatar)
    {
        avatar.gameObject.SetActive(false);
        avatar.transform.position = _poolPosition;
        avatar.transform.rotation = Quaternion.Euler(0, 0, 0);
    }
}
