using UnityEngine;

namespace Neverwas
{
    public enum Target { None, Nell, Will, Joan, Shirts, Tie, Freight, Cover, Tally, Seat, Box, Gate, Water }

    public sealed class FocusPoint : MonoBehaviour
    {
        public Target Id;
    }
}
