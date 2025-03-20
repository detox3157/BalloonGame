using UnityEngine;

namespace GameStates.GameState.Commands.ArrowCollisionEnter
{
    public class ArrowParticleCollisionEnterCommandData
    {
        public ParticleSystem ParticleSystem;
        public GameObject ArrowGameObject;

        public ArrowParticleCollisionEnterCommandData(ParticleSystem particleSystem, GameObject arrowGameObject)
        {
            ParticleSystem = particleSystem;
            ArrowGameObject = arrowGameObject;
        }
    }
}
