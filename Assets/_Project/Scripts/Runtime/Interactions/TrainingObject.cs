using UnityEngine;

namespace Scentra.PanelesVR.Interactions
{
    public sealed class TrainingObject : MonoBehaviour
    {
        [SerializeField] private string objectId = "training_object";
        [SerializeField] private TrainingObjectCategory category = TrainingObjectCategory.Generic;

        public string ObjectId => objectId;
        public TrainingObjectCategory Category => category;
    }
}
