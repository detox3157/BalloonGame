using UnityEngine;

namespace GameStates.GameState.Commands.ArrowCollisionEnter
{
    public class ArrowCollisionEnterCommandData
    {
        public Collision Collision;

        public ArrowCollisionEnterCommandData(Collision collision)
        {
            Collision = collision;
        }
    }
}
