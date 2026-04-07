using System;
using System.Collections.Generic;
using UnityEngine;

namespace TNova.Core.Coroutines
{
    /// <summary>
    /// It allows it to play coroutines in sequence when it is passed to the CoroutineManager
    /// </summary>
    public class CoroutineChain
    {
        private readonly Queue<Func<Coroutine>> _chain = new();
        internal bool IsPlaying { get; set; }
        internal bool IsFinisehd { get; set; }

        public CoroutineChain AddToChain(Func<Coroutine> step)
        {
            if (IsPlaying || IsFinisehd)
            {
                return null;
            }

            _chain.Enqueue(step);
            return this;
        }

        internal Func<Coroutine> GetNext()
        {
            if (IsFinisehd || _chain.Count == 0)
            {
                return null;
            }
            return _chain.Dequeue();
        }
    }
}
