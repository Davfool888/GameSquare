using UnityEngine;
using Mirror;

// datos basicos para crear una bala en otro jugador
public struct BulletMessage : NetworkMessage
{
    // posicion donde aparece la bala
    public Vector2 position;

    // direccion en la que se mueve
    public Vector2 direction;
}