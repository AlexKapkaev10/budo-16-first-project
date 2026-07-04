using System;
using UnityEngine;

namespace Project.Code
{
    public class CollectionExample : MonoBehaviour
    {
        [SerializeField] private int[] _numbers;

        private void Awake()
        {
            foreach (var VARIABLE in _numbers)
            {
                Debug.Log(VARIABLE);
            }
        }
    }
}