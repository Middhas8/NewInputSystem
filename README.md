# New Input System — Unity
Repositório de apoio à mini aula sobre o **New Input System** da Unity.
Contém o projeto base, o projeto final e um guia de referência abaixo.

---
### O que é um Input Action Asset
 É um ficheiro do tipo `.inputactions`, é nele que definimos praticamente **tudo sobre os controlos do jogo**, para definirmos os controles utilizamos:
 - Action Maps
 - Actions
 - Control Schemes

---

### Action Maps
São um **grupo de ações**, organizados por contexto.

```
PlayerMap
  └── Move
  └── Jump
  └── Interact

UIMap
  └── Navigate
  └── Click
  └── Cancel
```

Você pode deixar um ou múltiplos Maps ativos. Quando o jogador está no menu, ativamos o `UIMap` e desativamos o `PlayerMap`, assim o personagem para de responder, quando o jogador está fora do menu, ativamos o `PlayerMap` é desativamos o `UIMap`, deixando o jogador ativo. .

---

### Actions
São os comandos individuais que o utilizador pode executar, ficam dentro de um Action Map e possuem 3 tipos:

| Tipo | O que retorna | Exemplo |
| --- | --- | --- |
| `Button` | true/false; Booleana | Jump, Interact |
| `Value` | float ou Vector2 | Move (eixo X/Y) |
| `PassThrough` | igual ao Value mas sem filtros | raramente usado |

> **1D Axis Composite** — Quando uma Action é do tipo `Value → Axis`, o valor não vem de uma única tecla mas de um grupo chamado **1D Axis Composite**:
> - A / Seta esquerda → -1
> - D / Seta direita → +1
>
> No gamepad o Left Stick X já retorna um `float` nativamente, sem precisar de Composite.

---

### Control Schemes
São **perfis de dispositivo**. Defines quais periféricos são necessários para cada scheme.

```
Scheme "Teclado_Mouse"  →  requires Keyboard, Mouse
Scheme "Gamepad"        →  requires Gamepad
```

A mesma Action pode ter bindings diferentes por scheme, a Unity deteta automaticamente qual periférico está ativo e usa o binding correto.

---

### Configurando o projeto
**1.ª Etapa — Crie um Input Action Asset com o nome:**
`ControlesJogo`

**2.ª Etapa — Crie os seguintes schemes:**

```
Scheme "Teclado_Mouse"  →  utilizando Keyboard, Mouse
Scheme "Gamepad"        →  utilizando Gamepad
```

**3.ª Etapa — Crie estes Actions/Map:**

```
JogadorMap
  └── Mover (Value → Axis | 1D Axis Composite)
        ├── Keyboard: A/D ou Setas -> Teclado_Mouse
        └── Gamepad: Left Stick X -> Gamepad
  └── Interagir (Button)
        ├── Keyboard: E -> Teclado_Mouse
        └── Gamepad: Button West (X) -> Gamepad
```

**4.ª Etapa — Configurar o Player Input**

O **Player Input** é o intermediário entre o asset e o script — quando uma Action é disparada, ele chama a função correspondente no script.

1. No GameObject do jogador, **Add Component → Player Input**
2. Arrasta o asset `ControlesJogo` para o campo `Actions`
3. Define `Behaviour` como `Invoke Unity Events`
4. Expande `Events → JogadorMap` — mostrara as actions listadas prontas para ligar às funções do script

**5.ª Etapa — Ligar as funções ao Player Input**
1. Clica no evento `Mover` — clica no **+**
2. Arrasta o GameObject do jogador para o campo que aparece
3. No dropdown escolhe `Jogador → OnMover`
4. Repete para `Interagir → OnInteragir`

---

> **Nota:** Esta é a primeira vez que faço algo assim, qualquer feedback é bem-vindo.
