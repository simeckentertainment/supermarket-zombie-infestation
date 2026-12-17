using UnityEngine;

public static class PhysicsUtility
{
    public static LayerMask DefaultLayerMask = 1 << 0; // bitshift layer 0 ("Default") to a layer mask

    public static bool HasLineOfSight(Vector2 source, Vector2 target, LayerMask blockingLayers)
    {
        var raycastHit = Physics2D.Linecast(source, target, blockingLayers);
        if (raycastHit)
        {
            // if the target is contained within the blocking collider, then we have line of sight on it
            return raycastHit.collider.OverlapPoint(target);
        }

        return true; // if we don't hit anything before the target in blockingLayers, there is no obstruction
    }
}
