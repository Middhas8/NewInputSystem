using UnityEngine;
using UnityEngine.InputSystem;

public class Jogador : MonoBehaviour {

}

// — GUIA —
// 1. Cria uma variável [SerializeField] float para a velocidade
// 2. Cria uma variável privada para o Rigidbody2D
// 3. Cria uma variável privada float para guardar o movimento horizontal

// Awake: obtém o componente Rigidbody2D do GameObject

// FixedUpdate:
// _rb.linearVelocity = new Vector2(_movimentoHorizontal * velocidade, _rb.linearVelocity.y);

// OnMover(InputAction.CallbackContext context)
// — lê o valor float do context e guarda na variável de movimento horizontal

// OnInteragir(InputAction.CallbackContext context)
// — verifica se context.performed é true e faz Debug.Log("Interagiu!")