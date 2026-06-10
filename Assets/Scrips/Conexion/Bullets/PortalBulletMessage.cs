using Mirror;
using UnityEngine;

// datos que se envian cuando una bala cruza un portal
public struct PortalBulletMessage : NetworkMessage
{
    // direccion en la que sigue la bala
    public Vector2 direction;

    // velocidad que mantiene la bala
    public float speed;

    // indica desde que portal salio
    public bool fromTop;

    // posicion x donde impacto
    public float impactX;

    // jugador que envio el mensaje
    public int senderConnectionId;
}