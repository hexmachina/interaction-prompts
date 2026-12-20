using TW.CullingGroups;
using UnityEngine.UIElements;

namespace TW.Interaction.Prompts
{
	public struct PromptPairState
	{
		public VisualElement rootUI;
		public VisualElement contentUI;
		public IInteractable interactable;
		public ICullingGroupObject cullingGroupObject;
		public bool isObstructed;
	}
}
