FOREST OF CURSES - SCRIPTS UNITY (C#)
Primer nivel: Bosque Encantado

IMPORTANTE:
- Unity ejecuta scripts C#, no Python.
- VS Code se usa para escribir/editar los archivos C#.
- No se crean personajes ni escenarios dibujados por código.
  Los sprites, fondos y animaciones se asignarán desde el Inspector de Unity.

INSTALACIÓN:
1. Crea un proyecto 2D en Unity.
2. Copia la carpeta Scripts dentro de Assets.
3. Espera a que Unity compile los scripts.
4. Crea un objeto vacío llamado GameManager y agrega el componente GameManager.
5. Crea el personaje y agrega Rigidbody2D, Collider2D y Jugador.
6. En Jugador, asigna los objetos vacíos comprobadorSuelo y puntoAtaque.
7. Crea los enemigos con Collider2D y el componente Enemigo.
8. Crea los objetos llave y pociones con Collider2D (Is Trigger activado)
   y el componente ObjetoRecolectable. Elige el tipo en el Inspector.
9. Crea un Canvas con paneles de victoria y derrota, y asígnalos al GameManager.
10. Asigna las referencias públicas desde el Inspector.

CONTROLES:
- A/D o flechas: moverse.
- Shift: correr.
- Espacio: saltar.
- J: atacar.

ESTRUCTURAS INCLUIDAS:
- Matriz 2D: MapaBosque.
- Lista enlazada simple: ListaEnlazadaSimple<T>.
- Lista doblemente enlazada: ListaDoblementeEnlazada<T>.
- Lista circular: ListaCircular<T>.
- List<T>: lista de acciones en GameManager.
- Stack<T>: Pila<T>, historial de acciones.
- Queue<T>: Cola<T>, mensajes.
- Dictionary<K,V>: DiccionarioObjetos.
- Grafo con lista de adyacencia: GrafoBosque.
- Árbol binario de búsqueda: ArbolBinarioBusqueda<T>.

FINAL DEL NIVEL:
Al tocar la llave, GameManager muestra el panel de victoria y pausa el juego.
No se carga ningún nivel siguiente.

NOTA DE CONFIGURACIÓN:
El código de movimiento usa el sistema clásico Input de Unity
(Input.GetAxisRaw / Input.GetKey). Si el proyecto está configurado únicamente
con el nuevo Input System, habilita "Both" o configura el sistema clásico.
