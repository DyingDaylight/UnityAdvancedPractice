using UnityEngine;

namespace RTS
{
    public readonly struct FormationDestination
    {
        public Vector3 Position { get; }
        public Vector3[] PathCorners { get; }

        public FormationDestination(Vector3 position, Vector3[] pathCorners)
        {
            Position = position;
            PathCorners = pathCorners;
        }
    }
}