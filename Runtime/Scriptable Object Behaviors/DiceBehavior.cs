// Optional: only compiled when the RNGNeeds package (com.starphaselab.rngneeds) is installed.
// NRVS_RNGNEEDS is set by a version define in NRVS.Utilities.Runtime.asmdef.
#if NRVS_RNGNEEDS
using RNGNeeds;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Dice_ New", menuName = "Utilities/Dice")]
public class DiceBehavior : ScriptableObject
{
    [SerializeField]
    ProbabilityList<int> dice;

    public int Roll()
    {
        return dice.PickValue();
    }

    public int GetSides()
    {
        return dice.ItemCount;
    }
}
#endif
