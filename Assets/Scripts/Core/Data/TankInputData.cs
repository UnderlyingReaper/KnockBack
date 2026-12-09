namespace Kickback.Core.Data
{
    /// <summary>
    /// Pure input snapshot consumed by tank simulation each physics tick.
    /// Kept free of UnityEngine/MonoBehaviour references for future NGO serialization.
    /// </summary>
    public struct TankInputData
    {
        public float Rotate;
        public bool FirePressed;
        public bool JumpPressed;
    }
}
