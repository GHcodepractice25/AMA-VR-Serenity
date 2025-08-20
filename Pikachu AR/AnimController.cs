using UnityEngine;

public class AnimController : MonoBehaviour
{
[SerializeField] private Animator Pikachu;

private void Walk()
{
Pikachu.SetBool("Walk",true);

Pikachu.SetBool("Jump",false);
Pikachu.SetBool("Dance",false);
}

public void Jump()
{
Pikachu.SetBool("Jump",true);

Pikachu.SetBool("Walk",false);
Pikachu.SetBool("Dance",false);
}

public void Dance()
{
Pikachu.SetBool("Dance",true);

Pikachu.SetBool("Walk",false);
Pikachu.SetBool("Jump",false);
}
}
