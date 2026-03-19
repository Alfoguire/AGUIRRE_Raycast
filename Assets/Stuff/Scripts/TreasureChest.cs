using UnityEngine;

public class TreasureChest : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            GameManager.Instance.ShowWin();
    }
}