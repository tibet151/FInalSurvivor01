using System;
using UnityEngine;

public class GoodLExample : MonoBehaviour
{
    public class Animal // คลาสพื้นฐานสำหรับสัตว์
    {
        public virtual void Eat()
        {
            Debug.Log("Animal is eating.");
        }
    }
    public class Bird : Animal
    {
        public virtual void LayEggs()
        {
            Debug.Log("Bird is laying eggs.");
        }
    }

    public interface IFlyable
    {
        void Fly();
    }

    public class Sparrow : Bird, IFlyable
    {
        public void Fly()
        {
            Debug.Log("Sparrows can fly");
        }
    }

    public class Ostrich : Bird
    {
        public void Run()
        {
            Debug.Log("Ostrich can run");
        }
    }

}
