using UnityEngine;

namespace XFootyTactics.Core
{
    /// <summary>
    /// Runtime mesh builder for hex tiles. Keeps the project free from pre-built mesh assets
    /// and supports procedural generation of the pitch.
    /// </summary>
    public static class HexMeshBuilder
    {
        public static Mesh Create(float radius, float elevation)
        {
            var mesh = new Mesh
            {
                name = "HexTile"
            };

            var vertices = new Vector3[7];
            vertices[0] = new Vector3(0f, elevation, 0f);
            for (var i = 0; i < 6; i++)
            {
                var angle = Mathf.Deg2Rad * (60f * i - 30f);
                var x = radius * Mathf.Cos(angle);
                var z = radius * Mathf.Sin(angle);
                vertices[i + 1] = new Vector3(x, elevation, z);
            }

            var triangles = new int[18];
            for (var i = 0; i < 6; i++)
            {
                var triangleIndex = i * 3;
                triangles[triangleIndex] = 0;
                triangles[triangleIndex + 1] = i + 1;
                triangles[triangleIndex + 2] = i == 5 ? 1 : i + 2;
            }

            var uvs = new Vector2[7];
            uvs[0] = new Vector2(0.5f, 0.5f);
            for (var i = 0; i < 6; i++)
            {
                var angle = Mathf.Deg2Rad * (60f * i - 30f);
                var x = 0.5f + 0.5f * Mathf.Cos(angle);
                var y = 0.5f + 0.5f * Mathf.Sin(angle);
                uvs[i + 1] = new Vector2(x, y);
            }

            mesh.vertices = vertices;
            mesh.triangles = triangles;
            mesh.uv = uvs;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
