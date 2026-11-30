using System;
using UnityEngine;

namespace KDH.Scripts.UIs
{
    public interface IUIController
    {
        public GameObject TargetUI { get; }
        public event Action OnActiveChange;

        void HandleChangeActive();
    }
}
