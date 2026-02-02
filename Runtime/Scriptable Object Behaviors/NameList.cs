using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization;

[CreateAssetMenu(fileName = "Name List_ New", menuName = "Settings/Name List")]
public class NameList : ScriptableObject
{
    public List<Name> names;

    [Serializable]
    public class Name
    {
        [Tooltip("Common string name used for backend processing")]
        public string name;
        [Tooltip("A localized string displayed in UI")]
        public LocalizedString localizedString;
        [Tooltip("IDs associated with this mapping")]
        public List<string> ids;
    }

    /// <summary>
    /// Gets the localized string for a given ID.
    /// </summary>
    public bool TryGetLocalizedString(string id, out LocalizedString localizedString)
    {
        if (TryGet(id, out Name mapping))
        {
            localizedString = mapping.localizedString;
            return true;
        }
        else
        {
            localizedString = null;
            return false;
        }
    }

    /// <summary>
    /// Gets the common string name for a given ID.
    /// </summary>
    public bool TryGetName(string id, out string name)
    {
        if (TryGet(id, out Name mapping))
        {
            name = mapping.name;
            return true;
        }
        else
        {
            name = id;
            return false;
        }
    }

    private bool TryGet(string id, out Name mapping)
    {
        mapping = names.Find(s => s.ids.Contains(id));
        return mapping != null;
    }
}