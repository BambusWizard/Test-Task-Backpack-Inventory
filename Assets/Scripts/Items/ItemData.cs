using System;
using UnityEngine;

namespace Game.Items
{
    [CreateAssetMenu(fileName = "Item Data", menuName = "ScriptableObjects/Item Data", order = 1)]
    public class ItemData : ScriptableObject
    {
        public string guid;
        public string itemName;
        public Sprite icon;
        [Range(0f, 10f)]
        public float weight;

        // auto-assigned on asset creation; OnValidate backfills any asset that predates this field
        private void Reset() => AssignGuidIfMissing();

        private void OnValidate() => AssignGuidIfMissing();

        private void AssignGuidIfMissing()
        {
            if (string.IsNullOrEmpty(guid))
                guid = Guid.NewGuid().ToString();
        }
    }
}
