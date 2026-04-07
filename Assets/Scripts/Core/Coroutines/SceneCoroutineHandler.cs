using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TNova.Core.Coroutines
{
    //Util class for tweens and callbacks
    internal class SceneCoroutineHandler: MonoBehaviour
    {
        //Dictionary of "onEnd" actions in case it is required to execute an "onEnd" action when stopping a coroutine
        private Dictionary<Coroutine, Action> _onEndActionDictionary = new Dictionary<Coroutine, Action>();

        //Dictionary of CoroutineChains and their root coroutine
        private Dictionary<CoroutineChain, Coroutine> _coroutineChainRoots = new Dictionary<CoroutineChain, Coroutine>();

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
                _onEndActionDictionary[newCoroutine] = onEnd;
            }

            return newCoroutine;
        }

        //Receive the float and start the tween between initial value and middle value given the time
        internal Coroutine TweenFloatPingPong(float initialValue, float middleValue, float duration, Action<float> onUpdate, Action onEnd = null)
        {
            Coroutine newCoroutine = StartCoroutine(TweenFloatPingPongCoroutine(initialValue, middleValue, duration, onUpdate, onEnd));

            if (onEnd != null)
            {
                _onEndActionDictionary[newCoroutine] = onEnd;
            }

            return newCoroutine;
        }

        //Perform a single action x amount of times with y delay between each of them
        internal Coroutine RepeatActionXTime(int actionCalls, float timeBetweenEachAction, Action repeatedAction, Action onEnd)
        {
            Coroutine newCoroutine = StartCoroutine(RepeatActionTimesCoroutine(actionCalls, timeBetweenEachAction, repeatedAction, onEnd));

            if (onEnd != null)
            {
                _onEndActionDictionary[newCoroutine] = onEnd;
            }

            return newCoroutine;
        }

        //Perform a single action x amount of times with y delay between each of them
        internal Coroutine RepeatActionForXDuration(float totalDuration, float timeBetweenEachAction, Action repeatedAction, Action onEnd)
        {
            Coroutine newCoroutine = StartCoroutine(RepeatActionForDurationCoroutine(totalDuration, timeBetweenEachAction, repeatedAction, onEnd));

            if (onEnd != null)
            {
                _onEndActionDictionary[newCoroutine] = onEnd;
            }

            return newCoroutine;
        }

        //Receive a timer and trigger a callback when timer is over
        internal Coroutine CallbackReceiver(float duration, Action onEnd)
        {
            Coroutine newCoroutine = StartCoroutine(CallbackReceiverIEnumerator(duration, onEnd));
            _onEndActionDictionary[newCoroutine] = onEnd;

            return newCoroutine;
        }

        //Start playing chain of coroutines
        internal void PlayChain(CoroutineChain chain)
        {
            chain.IsPlaying = true;
            _coroutineChainRoots[chain] = StartCoroutine(PlayCoroutineChain(chain));
        }

        //Start playing chain of coroutines
        internal void StopChain(CoroutineChain chain)
        {
            StopCoroutine(_coroutineChainRoots[chain]);
            _coroutineChainRoots.Remove(chain);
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

        //Invoke the "onEnd" actions of interrupted coroutines
        private void InvokeAndClearOnEnd(Coroutine coroutine)
        {
            if (_onEndActionDictionary.TryGetValue(coroutine, out Action onEnd))
            {
                onEnd?.Invoke();
                _onEndActionDictionary.Remove(coroutine);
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

        //repeat an action a specified amount of times
        private IEnumerator RepeatActionTimesCoroutine(int actionCalls, float timeBetweenEachAction, Action repeatedAction, Action onEnd)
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
        
        //repeat an action a specified amount of times
        private IEnumerator RepeatActionForDurationCoroutine(float totalDuration, float timeBetweenEachAction, Action repeatedAction, Action onEnd)
        {
            float timePassed = 0;
            while (timePassed < totalDuration)
            {
                repeatedAction?.Invoke();
                yield return new WaitForSeconds(timeBetweenEachAction);
                timePassed += timeBetweenEachAction;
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

        //Plays a chain of coroutines in sequence on of another
        private IEnumerator PlayCoroutineChain(CoroutineChain chain)
        {
            Func<Coroutine> nextCoroutine = chain.GetNext();

            if(nextCoroutine == null)
            {
                yield break;
            }

            yield return nextCoroutine.Invoke();
            yield return StartCoroutine(PlayCoroutineChain(chain));
        }
    }
}