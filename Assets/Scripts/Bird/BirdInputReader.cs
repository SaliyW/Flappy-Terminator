using UnityEngine;

public class BirdInputReader : MonoBehaviour
{
    public bool IsJumpKeyDown()
    {
        KeyCode jump = KeyCode.Space;

        return Input.GetKeyDown(jump);
    }

    public bool IsFireKeyDown()
    {
        KeyCode fire = KeyCode.Keypad0;

        return Input.GetKeyDown(fire);
    }
}