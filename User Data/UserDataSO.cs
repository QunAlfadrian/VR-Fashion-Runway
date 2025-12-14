using UnityEngine;

public class UserDataSO : ScriptableObject
{
    [SerializeField] private string userID;
    [SerializeField] private string userName;
    [SerializeField] private GameObject avatarPrefab;
    [SerializeField] private GameObject garmentPrefab;
    
}
