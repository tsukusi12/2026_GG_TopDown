using UnityEngine;

public class Item : MonoBehaviour
{
    public enum ItemType
    {
        Fruit,
        Flower
    }

    public ItemType itemType;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Inventory inventory = other.GetComponent<Inventory>();

            if (itemType == ItemType.Fruit)
            {
                inventory.AddFruit();
            }
            else if (itemType == ItemType.Flower)
            {
                inventory.AddFlower();
            }

            Destroy(gameObject);
        }
    }
}
