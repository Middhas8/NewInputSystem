using UnityEngine;
using UnityEngine.InputSystem;

public class FJogador : MonoBehaviour {
    [SerializeField] private float velocidade = 5f;

    private Rigidbody2D _rb;
    private float _movimentoHorizontal;

    private void Awake() {
        _rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate() {
        _rb.linearVelocity = new Vector2(_movimentoHorizontal * velocidade, _rb.linearVelocity.y);
    }

    public void OnMover(InputAction.CallbackContext context) {
        _movimentoHorizontal = context.ReadValue<float>();
    }

    public void OnInteragir(InputAction.CallbackContext context) {
        if (context.performed)
            Debug.Log("Interagiu!");
    }
}