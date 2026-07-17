using UnityEngine;

namespace Game.Items
{
    public class CachedItem
    {
        public GameObject item;
        public ItemView itemView;
        public Rigidbody rigidbody;
        public float timer;

        public CachedItem(GameObject obj)
        {
            item = obj;
            itemView = obj.GetComponent<ItemView>();
            rigidbody = obj.GetComponent<Rigidbody>();

            timer = Time.time;
        }
    }
}
