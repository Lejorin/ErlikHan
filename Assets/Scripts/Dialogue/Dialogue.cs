using System;
using UnityEngine;

namespace Kibir
{
    /// <summary>Bir konuşmanın metni. Assets/Dialogues altındaki dosyalar inspector'dan değiştirilir.</summary>
    [CreateAssetMenu(menuName = "Kibir/Dialogue", fileName = "dialogue")]
    public class Dialogue : ScriptableObject
    {
        [Serializable]
        public class Line
        {
            [Tooltip("Konuşanın adı. Anlatım satırlarında boş bırak.")]
            public string speaker;
            [TextArea(2, 4)]
            public string text;
        }

        public Line[] lines = new Line[0];
    }
}
