using UnityEngine;

public class GoodIExample : MonoBehaviour
{
    public interface IPhysicalAttack
    {
        void PhysicalAttck();
        void UseShield();
    }

    public interface IMagicalUser
    {
        void CastSpell(string spellName);
        void CheckMana();
    }
    public interface ISupportUser
    {
        void Heal(int amount);
        void ApplyBuff();
    }
    public class Warrior : IPhysicalAttack
    {
        public void PhysicalAttck()
        {
            Debug.Log("Warrior is Attacking");
        }

        public void UseShield()
        {
            Debug.Log("Warrior uses shield");
        }
    }
    public class Mage : IMagicalUser, ISupportUser
    {
        public void ApplyBuff()
        {
            Debug.Log("Mage apply buff");
        }

        public void CastSpell(string spellName)
        {
            Debug.Log("Mage cast spell");
        }

        public void CheckMana()
        {
            Debug.Log("Mage checks mana");
        }

        public void Heal(int amount)
        {
            Debug.Log("Mage is Healing");
        }
    }
}
