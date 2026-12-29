using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SubLibrary.Monobehaviors;

internal class OnTakeDamageRelay : MonoBehaviour, IOnTakeDamage
{
    [SerializeField] private LiveMixin mixin;
    [SerializeField] private CyclopsExternalDamageManager damageManager;
    private List<IOnTakeDamage> listeners;

    private void OnValidate()
    {
        if (!mixin) TryGetComponent(out mixin);
    }

    private void Start()
    {
        listeners = GetComponentsInChildren<IOnTakeDamage>(true).Where(l =>
        {
            if (l is MonoBehaviour m && m.GetComponent<Creature>() != null)
            {
                return false;
            }
            
            return l != (IOnTakeDamage)this && !mixin.damageReceivers.Contains(l) && !damageManager.damageRecievers.Contains(l);
        }).ToList();
    }

    public void OnTakeDamage(DamageInfo damageInfo)
    {
        bool staleItemFound = false;
        
        foreach (var item in listeners)
        {
            if (item == null)
            {
                staleItemFound = true;
                continue;
            }
            
            item.OnTakeDamage(damageInfo);
        }

        if (staleItemFound)
        {
            listeners.RemoveAll(i => i == null);
        }
    }
}
