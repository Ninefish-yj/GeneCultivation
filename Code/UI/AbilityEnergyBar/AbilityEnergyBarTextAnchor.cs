
using UnityEngine;
using UnityEngine.UI;

namespace Code.UI
{
    public sealed class AbilityEnergyBarTextAnchor : MonoBehaviour
    {
        private Text _text;
        private string _expected = string.Empty;

        public void Bind(Text pText)
        {
            _text = pText;
            if (_text != null && _text.text != _expected) _text.text = _expected;
        }

        public void SetExpected(string pText)
        {
            _expected = pText ?? string.Empty;
            if (_text != null && _text.text != _expected) _text.text = _expected;
        }

        private void LateUpdate()
        {
            if (_text != null && _text.text != _expected) _text.text = _expected;
        }
    }
}
