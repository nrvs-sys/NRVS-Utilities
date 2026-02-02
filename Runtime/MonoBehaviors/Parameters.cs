using NaughtyAttributes;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using Utility;

/// <summary>
/// A class to store parameter values and triggers. 
/// 
/// Parameters are using string references as keys, making it suitable for general use.
/// </summary>
public class Parameters : Parameters<UnityAtoms.BaseAtoms.StringReference> 
{
    /// <summary>
    /// An overload for use with UnityEvent calls in the inspector
    /// </summary>
    /// <param name="key"></param>
    public void CallMethod(string key) => base.CallMethod(new UnityAtoms.BaseAtoms.StringReference(key));
}

/// <summary>
/// A class to store parameter values and triggers. 
/// Helpful for storing state, stats, etc. without needing to create a bunch of variables.
/// 
/// TODO - Networked version
/// TODO - Reset methods for each type (one to clear everything, then others to clear each type)
/// </summary>
/// <typeparam name="Key"></typeparam>
public abstract class Parameters<Key> : MonoBehaviour
{
    [System.Serializable]
    public struct SetEvent<T>
    {
        public Key key;
        public T value;
        public T previousValue;
    }

    [System.Serializable]
    public class ValueEntry<T>
    {
        [SerializeField]
        T value;

        public T Value => value;

        public UnityEvent<SetEvent<T>> onSet;

        public ValueEntry(T value)
        {
            this.value = value;
        }

        public void Set(T value)
        {
            var previousValue = this.value;
            this.value = value;
            onSet?.Invoke(new() { value = value, previousValue = previousValue });
        }
    }

    [Header("Parameters")]

    [SerializeField]
    SerializableDictionary<Key, ValueEntry<int>> ints = new();
    [SerializeField]
    SerializableDictionary<Key, ValueEntry<float>> floats = new();
    [SerializeField]
    SerializableDictionary<Key, ValueEntry<bool>> bools = new();
    [SerializeField]
    SerializableDictionary<Key, ValueEntry<string>> strings = new();

    [Space(10)]

    [SerializeField]
    SerializableDictionary<Key, UnityEvent> methods = new();

    [Space(10)]

    [SerializeField]
    List<Key> triggers = new();
    public UnityEvent<Key> onTrigger;

    [Space(10)]

    [Foldout("Value Set Events")]
    public UnityEvent<SetEvent<int>> onIntSet;
    [Foldout("Value Set Events")]
    public UnityEvent<SetEvent<float>> onFloatSet;
    [Foldout("Value Set Events")]
    public UnityEvent<SetEvent<bool>> onBoolSet;
    [Foldout("Value Set Events")]
    public UnityEvent<SetEvent<string>> onStringSet;
    

    public bool HasInt(Key key) => ints.ContainsKey(key);
    public bool HasFloat(Key key) => floats.ContainsKey(key);
    public bool HasBool(Key key) => bools.ContainsKey(key);
    public bool HasString(Key key) => strings.ContainsKey(key);
    public bool HasTrigger(Key key) => triggers.Contains(key);
    public bool HasMethod(Key key) => methods.ContainsKey(key);

    #region Setters

    public void Set(Key key, int value)
    {
        if (!ints.TryGetValue(key, out var previousValue) || previousValue.Value != value)
        {
            ints[key].Set(value);
            onIntSet?.Invoke(new() { key = key, value = value, previousValue = previousValue.Value });
        }
    }

    public void Set(Key key, float value)
    {
        if (!floats.TryGetValue(key, out var previousValue) || previousValue.Value != value)
        {
            floats[key].Set(value);
            onFloatSet?.Invoke(new() { key = key, value = value, previousValue = previousValue.Value });
        }
    }

    public void Set(Key key, bool value)
    {
        if (!bools.TryGetValue(key, out var previousValue) || previousValue.Value != value)
        {
            bools[key].Set(value);
            onBoolSet?.Invoke(new() { key = key, value = value, previousValue = previousValue.Value });
        }
    }

    public void Set(Key key,  string value)
    {
        if (!strings.TryGetValue(key, out var previousValue) || previousValue.Value != value)
        {
            strings[key].Set(value);
            onStringSet?.Invoke(new() { key = key, value = value, previousValue = previousValue.Value });
        }
    }

    #endregion

    #region TryGetters

    public bool TryGetInt(Key key, out int value)
    {
        if (ints.TryGetValue(key, out var entry))
        {
            value = entry.Value;
            return true;
        }
        value = default;
        return false;
    }

    public bool TryGetFloat(Key key, out float value)
    {
        if (floats.TryGetValue(key, out var entry))
        {
            value = entry.Value;
            return true;
        }
        value = default;
        return false;
    }

    public bool TryGetBool(Key key, out bool value)
    {
        if (bools.TryGetValue(key, out var entry))
        {
            value = entry.Value;
            return true;
        }
        value = default;
        return false;
    }

    public bool TryGetString(Key key, out string value)
    {
        if (strings.TryGetValue(key, out var entry))
        {
            value = entry.Value;
            return true;
        }
        value = default;
        return false;
    }

    public bool TryGetTrigger(Key key) => triggers.Contains(key);

    #endregion

    #region ValueEntry TryGetters

    public bool TryGetIntEntry(Key key, out ValueEntry<int> entry) => ints.TryGetValue(key, out entry);
    public bool TryGetFloatEntry(Key key, out ValueEntry<float> entry) => floats.TryGetValue(key, out entry);
    public bool TryGetBoolEntry(Key key, out ValueEntry<bool> entry) => bools.TryGetValue(key, out entry);
    public bool TryGetStringEntry(Key key, out ValueEntry<string> entry) => strings.TryGetValue(key, out entry);

    #endregion

    public void SetTrigger(Key key)
    {
        if (!triggers.Contains(key))
        {
            triggers.Add(key);
            onTrigger?.Invoke(key);
        }
    }

    public void ResetTrigger(Key key)
    {
        triggers.Remove(key);
    }

    public void CallMethod(Key key)
    {
        if (methods.TryGetValue(key, out var method))
                method?.Invoke();
    }
}
