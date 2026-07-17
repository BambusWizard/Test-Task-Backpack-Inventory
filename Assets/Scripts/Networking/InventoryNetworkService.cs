using System.Collections;
using Game.Items;
using UnityEngine;
using UnityEngine.Networking;

namespace Game.Networking
{
    // Networking is disabled - the request is still built for demo purposes, but never sent
    public class InventoryNetworkService : MonoBehaviour
    {
        private const bool NetworkingEnabled = false;

        public void OnItemAdd(GameObject item) => PrepareRequest(item, true);

        public void OnItemRemove(GameObject item) => PrepareRequest(item, false);

        private void PrepareRequest(GameObject item, bool isAdded)
        {
            var itemData = item.GetComponent<ItemView>().GetItemData();

            var itemActionString = isAdded ? "Added" : "Removed";
            var itemDataString = $"{itemActionString} {itemData.guid} ({itemData.name})";

            StartCoroutine(Request(itemDataString));
        }

        private static IEnumerator Request(string data)
        {
            var form = new WWWForm();
            form.AddField("ItemData", data);

            using (var request = UnityWebRequest.Post(NetworkSecrets.Url, form))
            {
                request.SetRequestHeader("Authorization", $"Bearer {NetworkSecrets.Token}");

                if (!NetworkingEnabled)
                {
                    Debug.Log($"[InventoryNetworkService] Networking disabled - would have sent: {data}");
                    yield break;
                }

                yield return request.SendWebRequest();

                Debug.Log(request.result != UnityWebRequest.Result.Success
                    ? request.error
                    : request.downloadHandler.text);
            }
        }
    }
}
