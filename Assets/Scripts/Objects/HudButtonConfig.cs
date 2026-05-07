using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.Objects
{
    [System.Serializable]
    public class HUDButtonConfig
    {
        public Button prefab;
        public Sprite sprite;
        public Color color = Color.white;
        public System.Action onClick;
    }
}
