using System;
using UnityEngine;
using UnityEngine.Events;

namespace Player
{
    [RequireComponent(typeof(Animator))]
    public class PlayerAnimation : MonoBehaviour
    {
        [NonSerialized] public Animator animator;

        private readonly UnityEvent currentEventCallback = new UnityEvent();
        private readonly UnityEvent endOfAnimationEventCallback = new UnityEvent();

        private void Start() => animator = GetComponent<Animator>();
        public void SetEventCallback(UnityAction callback) => currentEventCallback.AddListener(callback);
        public void SetEndOfAnimationCallback(UnityAction callback) => endOfAnimationEventCallback.AddListener(callback);

        public void TriggerCallback()
        {            
            currentEventCallback.Invoke();
            currentEventCallback.RemoveAllListeners();
        }

        public void TriggerEndOfAnimationCallback()
        {
            endOfAnimationEventCallback.Invoke();
            endOfAnimationEventCallback.RemoveAllListeners();
        }
    }
}
