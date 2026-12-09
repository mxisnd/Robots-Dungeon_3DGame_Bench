using System.Collections;
using UnityEngine;

public class PickUp : MonoBehaviour
{
    public string coinID;

    public enum PickUpType{
        Heal,Coin
    }
    public PickUpType type;
    public int Value = 25;
    public ParticleSystem collectedVFX;

    private bool isCollected;

    private IEnumerator Start()
    {
        yield return null;

        if (type == PickUpType.Coin && !string.IsNullOrEmpty(coinID) && CoinManager.instance != null)
        {
            if (CoinManager.instance.IsCollected(coinID))
            {
                Destroy(gameObject);
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isCollected)
            return;

        if (other.CompareTag("Player"))
        {
            Character player = other.GetComponent<Character>();

            if (player == null)
                return;

            // Prevents collecting a previously saved coin
            if (type == PickUpType.Coin && !string.IsNullOrEmpty(coinID) && CoinManager.instance != null && CoinManager.instance.IsCollected(coinID))
            {
                Destroy(gameObject);
                return;
            }

            isCollected = true;

            player.PickUpItem(this);

            if (type == PickUpType.Coin && !string.IsNullOrEmpty(coinID) && CoinManager.instance != null)
            {
                CoinManager.instance.CollectCoin(coinID);
            }

            if (collectedVFX != null)
            {
                Instantiate(collectedVFX, transform.position, Quaternion.identity);
            }

            Destroy(gameObject);
        }
    }
}