using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class JumpWithMotion : MonoBehaviour
{
    public Sprite[] sprites;
    public float jumpduration = 1f;
    public float jumpheight = 3f;
    public float speed = 5f;
    IEnumerator Start()
    {
        transform.position = new Vector3(0, -3, 0);
        while (true)
        {
            if (Keyboard.current.upArrowKey.wasPressedThisFrame)
            {
                SpriteRenderer sr = GetComponent<SpriteRenderer>();

                yield return new WaitForSeconds(jumpduration / 10);
                sr.sprite = sprites[1];
                transform.position += new Vector3(0, jumpheight / 1.5f * 0.5f, 0);
                yield return new WaitForSeconds(jumpduration / 10);
                sr.sprite = sprites[2];
                transform.position += new Vector3(0, jumpheight / 1.5f * 0.4f, 0);
                yield return new WaitForSeconds(jumpduration / 10);
                sr.sprite = sprites[3];
                transform.position += new Vector3(0, jumpheight / 1.5f * 0.3f, 0);
                yield return new WaitForSeconds(jumpduration / 10);
                sr.sprite = sprites[4];
                transform.position += new Vector3(0, jumpheight / 1.5f * 0.2f, 0);
                yield return new WaitForSeconds(jumpduration / 10);
                sr.sprite = sprites[5];
                transform.position += new Vector3(0, jumpheight / 1.5f * 0.1f, 0);

                yield return new WaitForSeconds(jumpduration / 10);
                sr.sprite = sprites[4];
                transform.position -= new Vector3(0, jumpheight / 1.5f * 0.1f, 0);
                yield return new WaitForSeconds(jumpduration / 10);
                sr.sprite = sprites[3];
                transform.position -= new Vector3(0, jumpheight / 1.5f * 0.2f, 0);
                yield return new WaitForSeconds(jumpduration / 10);
                sr.sprite = sprites[2];
                transform.position -= new Vector3(0, jumpheight / 1.5f * 0.3f, 0);
                yield return new WaitForSeconds(jumpduration / 10);
                sr.sprite = sprites[1];
                transform.position -= new Vector3(0, jumpheight / 1.5f * 0.4f, 0);
                yield return new WaitForSeconds(jumpduration / 10);
                sr.sprite = sprites[0];
                transform.position -= new Vector3(0, jumpheight / 1.5f * 0.5f, 0);

            }
            yield return null;
        }

    }

    void Update()
    {
        
    SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (Keyboard.current.rightArrowKey.isPressed)
        {
            transform.position += new Vector3(speed* Time.deltaTime, 0, 0);
    sr.flipX = false;
        }
if (Keyboard.current.leftArrowKey.isPressed)
{
    transform.position += new Vector3(-speed * Time.deltaTime, 0, 0);
    sr.flipX = true;
}

    }
}