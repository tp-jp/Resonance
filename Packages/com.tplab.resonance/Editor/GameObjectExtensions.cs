using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UdonSharp;
using UdonSharpEditor;
using UnityEditor;
using UnityEngine;

namespace TpLab.Resonance.Editor
{
    internal static class GameObjectExtensions
    {
        /// <summary>
        /// UdonSharpコンポーネントを追加する。
        /// </summary>
        /// <param name="gameObject">追加するゲームオブジェクト</param>
        /// <param name="type">追加するUdonSharpコンポーネント</param>
        /// <param name="isInitialize">初期化するか否か</param>
        /// <returns>追加したUdonSharpコンポーネント</returns>
        internal static UdonSharpBehaviour AddUdonSharpComponent(this GameObject gameObject, Type type, bool isInitialize = true)
        {
            if (type == typeof(UdonSharpBehaviour))
            {
                throw new ArgumentException("Cannot add components of type 'UdonSharpBehaviour', you can only add subclasses of this type");
            }

            if (!typeof(UdonSharpBehaviour).IsAssignableFrom(type))
            {
                throw new ArgumentException("Type for AddUdonSharpComponent must be a subclass of UdonSharpBehaviour");
            }

            var proxyBehaviour = (UdonSharpBehaviour)gameObject.AddComponent(type);
#if UNITY_EDITOR
            var runBehaviourSetup = typeof(UdonSharpEditorUtility)
                .GetMethods(BindingFlags.Static | BindingFlags.NonPublic)
                .Where(x => x.Name == "RunBehaviourSetup")
                .First(x => x.GetParameters().Length == 1);
            runBehaviourSetup.Invoke(null, new object[] { proxyBehaviour });
#endif
            if (isInitialize && EditorApplication.isPlaying)
            {
                UdonSharpEditorUtility.GetBackingUdonBehaviour(proxyBehaviour).InitializeUdonContent();
            }

            return proxyBehaviour;
        }

        /// <summary>
        /// UdonSharpコンポーネントを追加する。
        /// </summary>
        /// <param name="gameObject">追加するゲームオブジェクト</param>
        /// <param name="isInitialize">初期化するか否か</param>
        /// <typeparam name="T">追加するUdonSharpコンポーネント</typeparam>
        /// <returns>追加したUdonSharpコンポーネント</returns>
        internal static T AddUdonSharpComponent<T>(this GameObject gameObject, bool isInitialize = true)
            where T : UdonSharpBehaviour
        {
            return (T)gameObject.AddUdonSharpComponent(typeof(T), isInitialize);
        }
    }
}