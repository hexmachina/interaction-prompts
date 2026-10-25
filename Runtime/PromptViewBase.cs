using UnityEngine;

namespace TW.Interaction.Prompts
{
	public abstract class PromptViewBase : MonoBehaviour
	{
		[SerializeField] protected bool _canTargetInteractable = false;

		protected EntityId _targetEntityId;
		protected InteractPromptBinder _target;

		public bool CanTargetInteractable
		{
			get => _canTargetInteractable;
			set
			{
				if (value == _canTargetInteractable)
				{
					return;
				}
				if (value && _targetEntityId != EntityId.None)
				{
					SetTarget(EntityId.None);
				}
				_canTargetInteractable = value;
			}
		}

		public InteractPromptBinder Target => _target;


		public abstract void SetObstructed(EntityId id, bool isObstructed);

		public abstract void SetTarget(EntityId id);


	}

}

