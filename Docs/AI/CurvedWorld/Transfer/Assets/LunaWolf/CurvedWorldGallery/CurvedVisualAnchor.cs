using AmazingAssets.CurvedWorld;
using UnityEngine;

namespace LunaWolf.CurvedWorldGallery
{
    // Assign a non-bending shader to the visual child. Keep gameplay components on the source.
    [DefaultExecutionOrder(100)]
    public sealed class CurvedVisualAnchor : MonoBehaviour
    {
        [SerializeField] CurvedWorldController bend;
        [SerializeField] Transform source;
        [SerializeField] Transform visual;
        [SerializeField] bool alignRotation = true;

        void LateUpdate()
        {
            if (bend == null || source == null || visual == null || visual == source)
                return;

            Vector3 position = bend.TransformPosition(source.position);
            Quaternion rotation = alignRotation
                ? bend.TransformRotation(source.position, source.forward, source.right)
                : source.rotation;
            visual.SetPositionAndRotation(position, rotation);
        }
    }
}
