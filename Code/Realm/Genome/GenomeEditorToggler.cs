
using UnityEngine;
using Code.Core;

namespace Code.Realm.Genome
{
    public class GenomeEditorToggler : MonoBehaviour
    {
        private void Update()
        {
            bool cfg = GeneCultivationConfig.EnableGeneEditorDebug;

            if (Input.GetKeyDown(KeyCode.F8))
            {
                cfg = !cfg;
                GeneCultivationConfig.EnableGeneEditorDebug = cfg;
            }

            bool debugActive = GenomeEditorSession.Active && GenomeEditorSession.TargetActor == null;
            if (cfg && !debugActive)
            {
                GenomeEditorSession.ToggleDebug();
            }
            else if (!cfg && debugActive)
            {
                GenomeEditorSession.EndSession();
            }
        }
    }
}
