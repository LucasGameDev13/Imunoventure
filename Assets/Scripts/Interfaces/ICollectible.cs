using UnityEngine;

public interface ICollectible 
{
    public CollectibleType TypeCollectible { get; }
    public void Collect();

    public float GetCollectibleValue();
}
