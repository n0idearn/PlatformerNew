using UnityEngine;

public class Crate : MonoBehaviour
{
    void OnCollisionEnter2D(Collision2D collision)
    {
        PlayerController player = collision.collider.GetComponent<PlayerController>();

        if (player != null)
        {
            bool hitHead = false;

            foreach (ContactPoint2D contact in collision.contacts)
            {
                if (contact.normal.y > 0.5f)
                {
                    hitHead = true;
                }
            }

            if (hitHead && !player.IsGrounded())
            {
                player.ApplyCrateKnock();
            }
        }

        Destroy(gameObject);
    }
}
