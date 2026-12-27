using UnityEngine;

[CreateAssetMenu(fileName = "New Int Variable", menuName = "ScriptableObjects/Variables/Int Variable")]
public class SO_IntVariable : SO_Variables<int>
{
    public void Add()
   {
       SetValue(Value + 1);
   }

   public void Add(int amount)
   {
       SetValue(Value + amount);
   }

    public void Subtract()
    {
         SetValue(Value - 1);
    }

    public void Subtract(int amount)
    {
         SetValue(Value - amount);
    }

    public void SetMaxHealth()
    {
        SetValue(100);
    }
}
