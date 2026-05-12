using UnityEngine;

public class Car : MonoBehaviour
{
    public GameObject GameObject;
    public SpriteRenderer spriteRenderer;
    
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        MoveCar(Vector2.right);
    }

    public void MoveCar(Vector2 direction)
    {
        Vector2 movementAmount = 5f * direction * Time.deltaTime;
        spriteRenderer.transform.Translate(movementAmount.x, movementAmount.y, 0);
    }
    
}
