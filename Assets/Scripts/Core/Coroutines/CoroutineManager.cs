using System;
using UnityEngine;

namespace TNova.Core.Coroutines
{
    public static class CoroutineManager
    {
        private static SceneCoroutineHandler _sceneActionHandler;

        /// <summary>
        /// Receive the float and start the tween between initial value and final value given the time
        /// </summary>
        /// <param name="initialValue"></param>
        /// <param name="finalValue"></param>
        /// <param name="duration"></param>
        /// <param name="onUpdate"></param>
        /// <param name="onEnd"></param>
        /// <returns></returns>
        public static Coroutine TweenFloat(float initialValue, float finalValue, float duration, Action<float> onUpdate, Action onEnd = null)
        {
            CheckSceneCoroutineHandler();
            return _sceneActionHandler.TweenFloat(initialValue, finalValue, duration, onUpdate, onEnd);
        }

        /// <summary>
        /// Receive the float and start the tween between initial value, middle value and then back given the time
        /// </summary>
        /// <param name="initialValue"></param>
        /// <param name="finalValue"></param>
        /// <param name="duration"></param>
        /// <param name="onUpdate"></param>
        /// <param name="onEnd"></param>
        /// <returns></returns>
        public static Coroutine TweenFloatPingPong(float initialValue, float finalValue, float duration, Action<float> onUpdate, Action onEnd = null)
        {
            CheckSceneCoroutineHandler();
            return _sceneActionHandler.TweenFloatPingPong(initialValue, finalValue, duration, onUpdate, onEnd);
        }

        /// <summary>
        /// Perform a single action x amount of times with y delay between each of them
        /// </summary>
        /// <param name="actionCalls"></param>
        /// <param name="timeBetweenEachAction"></param>
        /// <param name="repeatedAction"></param>
        /// <param name="onEnd"></param>
        /// <returns></returns>
        public static Coroutine InvokeMultipleTimes(int actionCalls, float timeBetweenEachAction, Action repeatedAction, Action onEnd = null)
        {
            CheckSceneCoroutineHandler();
            return _sceneActionHandler.TimedAction(actionCalls, timeBetweenEachAction, repeatedAction, onEnd);
        }

        /// <summary>
        /// Receive a timer and trigger an action when the timer is over
        /// </summary>
        /// <param name="duration"></param>
        /// <param name="onEnd"></param>
        /// <returns></returns>
        public static Coroutine InvokeOnEnd(float duration, Action onEnd)
        {
            CheckSceneCoroutineHandler();
            return _sceneActionHandler.CallbackReceiver(duration, onEnd);
        }

        /// <summary>
        /// Stop a specific tween, also allows it to invoke its "onEnd" action
        /// </summary>
        /// <param name="coroutineToStop"></param>
        /// <param name="invokeOnEndAction"></param>
        public static void StopSceneCoroutine(Coroutine coroutineToStop, bool invokeOnEndAction = false)
        {
            if(coroutineToStop == null)
            {
                return;
            }

            CheckSceneCoroutineHandler();
            _sceneActionHandler.StopSceneCoroutine(coroutineToStop, invokeOnEndAction);
        }

        private static void CheckSceneCoroutineHandler()
        {
            if (_sceneActionHandler == null)
            {
                GameObject coroutineHandlerGameObject = new GameObject();
                coroutineHandlerGameObject.name = "~CoroutineHandler~ SceneCoroutineHandler";
                _sceneActionHandler = coroutineHandlerGameObject.AddComponent<SceneCoroutineHandler>();
            }
        }
    }
}