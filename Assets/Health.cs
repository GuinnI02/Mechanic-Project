using UnityEngine;
using UnityEngine.Events;

public class Health : MonoBehaviour
{
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private bool quitGameOnDeath = false; // tick this on the ENEMY only

    public UnityEvent<float> onDamaged;
    public UnityEvent onDied;

    public float Current { get; private set; }
    public bool IsDead => Current <= 0f;

    private void Awake()
    {
        Current = maxHealth;
        Debug.Log($"Health ready on {name}, quitGameOnDeath={quitGameOnDeath}", this);
    }

    public void TakeDamage(float amount)
    {
        Debug.Log($"{name} took {amount} damage, health now {Current - amount}", this);

        if (IsDead) return;

        Current = Mathf.Max(0f, Current - amount);
        onDamaged?.Invoke(amount);

        if (IsDead)
        {
            Debug.Log($"{name} died", this);
            onDied?.Invoke();

            if (quitGameOnDeath)
                QuitGame();

            Destroy(gameObject);
        }
    }

    private void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}