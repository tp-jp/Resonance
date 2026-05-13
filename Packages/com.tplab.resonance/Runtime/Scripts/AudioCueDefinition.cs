using UnityEngine;
using VRC.SDKBase;

namespace TpLab.Resonance.Scripts
{
    public class AudioCueDefinition : MonoBehaviour, IEditorOnly
    {
        [SerializeField]
        AudioDefinition definition;
        
        public AudioDefinition Definition => definition;
    }
}
