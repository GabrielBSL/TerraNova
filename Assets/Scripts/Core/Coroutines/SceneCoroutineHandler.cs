using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TNova.Core.Coroutines
{
    //Util class for tweens and callbacks
    internal class SceneCoroutineHandler: MonoBehaviour
    {
        //List of "onEnd" actions in case it is required to execute an "onEnd" action when stopping a coroutine
        private Dictionary<Coroutine, Action> onEndActionList = new Dictionary<Coroutine, Action>();

        private void OnDisable()
        {
            StopAllCoroutines();
        }

        //Receive the float and start the tween between initial value and final value given the time
        internal Coroutine TweenFloat(float initialValue, float finalValue, float duration, Action<float> onUpdate, Action onEnd = null)
        {
            Coroutine newCoroutine = StartCoroutine(TweenFloatCoroutine(initialValue, finalValue, duration, onUpdate, onEnd));

            if(onEnd != null)
            {
                onEndActionList[newCoroutine] = onEnd;
            }

            return newCoroutine;
        }

        //Receive the float and start the tween between initial value and middle value given the time
        internal Coroutine TweenFloatPingPong(float initialValue, float middleValue, float duration, Action<float> onUpdate, Action onEnd = null)
        {
            Coroutine newCoroutine = StartCoroutine(TweenFloatPingPongCoroutine(initialValue, middleValue, duration, onUpdate, onEnd));

            if (onEnd != null)
            {
                onEndActionList[newCoroutine] = onEnd;
            }

            return newCoroutine;
        }

        //Perform a single action x amount of times with y delay between each of them
        internal Coroutine TimedAction(int actionCalls, float timeBetweenEachAction, Action repeatedAction, Action onEnd = null)
        {
            Coroutine newCoroutine = StartCoroutine(TimedActionCoroutine(actionCalls, timeBetweenEachAction, repeatedAction, onEnd));

            if (onEnd != null)
            {
                onEndActionList[newCoroutine] = onEnd;
            }

            return newCoroutine;
        }

        //Receive a timer and trigger a callback when timer is over
        internal Coroutine CallbackReceiver(float duration, Action onEnd)
        {
            Coroutine newCoroutine = StartCoroutine(CallbackReceiverIEnumerator(duration, onEnd));
            onEndActionList[newCoroutine] = onEnd;

            return newCoroutine;
        }

        //Stop a specific tween and execute its "onEnd" action
        internal void StopSceneCoroutine(Coroutine coroutineToStop, bool invokeOnEndAction)
        {
            if(invokeOnEndAction)
            {
                InvokeAndClearOnEnd(coroutineToStop);
            }
            StopCoroutine(coroutineToStop);
        }

        private void InvokeAndClearOnEnd(Coroutine coroutine)
        {
            if (onEndActionList.TryGetValue(coroutine, out Action onEnd))
            {
                onEnd?.Invoke();
                onEndActionList.Remove(coroutine);
            }
        }

        //--------------------------------
        //----------- Tweens -------------
        //--------------------------------

        //Run from initial value to final, invoking the passed actions on defined time
        private IEnumerator TweenFloatCoroutine(float initialValue, float finalValue, float duration, Action<float> onUpdate, Action onEnd)
        {
            float diference = finalValue - initialValue;
            float currentValue = initialValue;

            if(duration > 0)
            {
                while ((finalValue - currentValue) * Mathf.Sign(diference) > 0)
                {
                    currentValue += (diference * Time.deltaTime) / duration;
                    onUpdate?.Invoke(currentValue);

                    yield return null;
                }
            }
         
            onUpdate?.Invoke(finalValue);
            onEnd?.Invoke();
        }

        //Run from initial value to middle value, then back to the initial value, invoking the passed actions on defined time
        private IEnumerator TweenFloatPingPongCoroutine(float initialValue, float middleValue, float duration, Action<float> onUpdate, Action onEnd)
        {
            float middleDuration = duration / 2;
            float currentValue = initialValue;

            if (middleDuration > 0)
            {
                float diference = middleValue - initialValue;
                while ((middleValue - currentValue) * Mathf.Sign(diference) > 0)
                {
                    currentValue += (diference * Time.deltaTime) / middleDuration;
                    onUpdate?.Invoke(currentValue);

                    yield return null;
                }

                diference = initialValue - middleValue;
                while ((initialValue - currentValue) * Mathf.Sign(diference) > 0)
                {
                    currentValue += (diference * Time.deltaTime) / middleDuration;
                    onUpdate?.Invoke(currentValue);

                    yield return null;
                }
            }

            onUpdate?.Invoke(initialValue);
            onEnd?.Invoke();
        }

        private IEnumerator TimedActionCoroutine(int actionCalls, float timeBetweenEachAction, Action repeatedAction, Action onEnd)
        {
            int actionCounter = 0;

            while (actionCounter < actionCalls - 1)
            {
                actionCounter++;
                repeatedAction?.Invoke();
                yield return new WaitForSeconds(timeBetweenEachAction);
            }

            repeatedAction?.Invoke();
            onEnd?.Invoke();    
        }

        //Wait for the passed time and call a callback
        private IEnumerator CallbackReceiverIEnumerator(float duration, Action onEnd)
        {
            yield return new WaitForSeconds(duration);

            onEnd?.Invoke();
        }
    }
}