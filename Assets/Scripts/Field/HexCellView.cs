using System;
using UnityEngine;
using XFootyTactics.Core;

namespace XFootyTactics.Field
{
    /// <summary>
    /// Visual representation of a single hex tile.
    /// Handles user interaction events that are consumed by the turn controller.
    /// </summary>
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public class HexCellView : MonoBehaviour
    {
        public event Action<HexCellView> Clicked;

        public HexCoordinate Coordinate { get; private set; }

        public void Initialise(HexCoordinate coordinate, float size, float elevation, Material material)
        {
            Coordinate = coordinate;
            transform.position = coordinate.ToWorld(size, 0f);
            transform.localScale = Vector3.one;

            var meshFilter = GetComponent<MeshFilter>();
            meshFilter.sharedMesh = HexMeshBuilder.Create(size, elevation);

            var renderer = GetComponent<MeshRenderer>();
            renderer.sharedMaterial = material;

            if (!TryGetComponent(out Collider collider))
            {
                var meshCollider = gameObject.AddComponent<MeshCollider>();
                meshCollider.sharedMesh = meshFilter.sharedMesh;
            }
        }

        private void OnMouseDown()
        {
            Clicked?.Invoke(this);
        }
    }
}
