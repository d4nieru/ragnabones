using UnityEngine;

public class Item1 : MonoBehaviour, IInteractable
{
    //[SerializeField] private WeaponData weaponData;
    //public void Interact()
    //{
    //    Debug.Log("Pickup : " + weaponData.weaponName);

    //    // On déclenche l’événement global
    //    WeaponEvents.OnWeaponPickedUp?.Invoke(weaponData);

    //    Destroy(gameObject);
    //}
    [SerializeField] private WeaponData weaponData;
    [SerializeField] private WeaponEvent weaponEvent;

    public void Interact()
    {
        weaponEvent.Raise(weaponData);
        Destroy(gameObject, 0f);
    }
}
