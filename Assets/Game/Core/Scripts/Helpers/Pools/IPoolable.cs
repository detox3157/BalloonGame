using System;

namespace Core.Helpers.Pools
{
    public interface IPoolable
    {
        void OnCreated();
        Action Despawn { set; }
        void OnSpawned();
        void OnDespawned();
    }
}