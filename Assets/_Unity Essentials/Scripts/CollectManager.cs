using UnityEngine;

public class CollectManager : MonoBehaviour
{
    public GameObject player;
    public GameObject particles;
    public Transform folderWithMoney;

    // Update is called once per frame
    void Update()
    {
        if (folderWithMoney.childCount == 0)
        {
            Instantiate(particles, player.transform.position, player.transform.rotation);

            Destroy(gameObject);
        }
    }
}
