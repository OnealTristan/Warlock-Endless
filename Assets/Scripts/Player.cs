using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public float playerSpeed;
    private Rigidbody2D rb;
    private Vector2 playerDirection;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
		float directionY = Input.GetAxisRaw("Vertical");

        if (Input.GetMouseButton(0)) {
            directionY = 1;
        }

		if (Input.GetMouseButton(1)) {
			directionY = -1;
		}

		playerDirection = new Vector2(0, directionY).normalized;
	}

	private void FixedUpdate() {
		rb.velocity = new Vector2(0, playerDirection.y * playerSpeed);
	}
}
