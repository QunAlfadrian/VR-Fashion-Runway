using System;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;

[CreateAssetMenu(fileName = "New Avatar Data", menuName = "Avatar Data")]
public class AvatarDataSO : ScriptableObject
{
    public enum AvatarType
    {
        Leo,
        Yuna
    }

    private const string LEO_AVATAR_PATH = "Prefabs/Leo Rig With Garments";
    private const string YUNA_AVATAR_PATH = "Prefabs/Yuna Rig With Garments";

    [SerializeField] private string _designerName;

    [Header("Avatar Config")]
    [SerializeField] private AvatarType _avatarTypeSelection = AvatarType.Leo; // inspector selection & flag for avatar type
    [SerializeField] private string _garmentsParentName = "body";
    [SerializeField] private GameObject _avatar;
    private AvatarType _selectedAvatarType; // actual selectd avatar type

    [Header("Garment Config")]
    [SerializeField] private GameObject _selectedGarment;
    [Tooltip("Please ensure the selected garment is at index 0")]
    [SerializeField] [ReadOnly(true)] private int _selectedGarmentIndex = 0;
    [Tooltip("Please ensure the selected garment is at index 0")]
    [SerializeField] private List<GameObject> _garmentList = new List<GameObject>();

    // public field
    public AvatarType SelectedAvatarType => _selectedAvatarType;
    public GameObject SelectedGarment => _selectedGarment;

    public GameObject GetAvatarTemplate()
    {
        return _avatar;
    }

    private void OnValidate()
    {
        _selectedGarmentIndex = 0;
        InitializeAvatar();
        PopulateGarmentList();
        UpdateSelectedAvatar();
        UpdateSelectedGarment();
    }

    private void InitializeAvatar()
    {
        // if avatar is unchanged, we skip the reassignment
        if (_avatarTypeSelection == _selectedAvatarType)
        {
            return;
        }

        switch (_avatarTypeSelection)
        {
            case AvatarType.Leo:
                _avatar = Resources.Load<GameObject>(LEO_AVATAR_PATH);
                break;
            case AvatarType.Yuna:
                _avatar = Resources.Load<GameObject>(YUNA_AVATAR_PATH);
                break;
        }
    }

    private void PopulateGarmentList()
    {
        // if the avatar is unchanged, we skip the reassignment to save resources
        if (_avatarTypeSelection == _selectedAvatarType)
        {
            return;
        }

        // we reset the list to ensure no mismatch avatar garments
        _garmentList.Clear();
        _garmentList.Capacity = 0;

        Transform garmentsParent = _avatar.transform.Find(_garmentsParentName);
        int garmentCount = garmentsParent.childCount;
        _garmentList.Capacity = garmentCount;

        // iterate through the garments parent object to add the garment
        // into the garment list
        for (int idx = 0; idx < garmentCount; idx++)
        {
            GameObject garment = garmentsParent.GetChild(idx).gameObject;
            _garmentList.Add(garment);
        }
    }

    private void UpdateSelectedAvatar()
    {
        // if the avatar is unchanged, we skip the reassignment to save resources
        if (_avatarTypeSelection == _selectedAvatarType)
        {
            return;
        }

        // avatar type is changed
        _selectedAvatarType = _avatarTypeSelection;
    }

    private void UpdateSelectedGarment()
    {
        // if the first index of garment list is the same as selected garment,
        // we skip the reassignment to save resources
        if (_garmentList[0] == _selectedGarment)
        {
            return;
        }

        _selectedGarment = _garmentList[0];
    }
}