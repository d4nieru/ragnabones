using UnityEngine;

[CreateAssetMenu(fileName = "New Float Variable", menuName = "ScriptableObjects/Variables/Float Variable")]
public class SO_FloatVariable : SO_Variables<float>
{
   public void Add()
   {
       SetValue(Value + 1F);
   }

   public void Add(float amount)
   {
       SetValue(Value + amount);
   }

    public void Subtract()
    {
         SetValue(Value - 1F);
    }

    public void Subtract(float amount)
    {
         SetValue(Value - amount);
    }
}
