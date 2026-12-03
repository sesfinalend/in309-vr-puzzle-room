using UnityEngine;

[DisallowMultipleComponent]
public sealed class GuideDialogueAnimation : MonoBehaviour
{
    [SerializeField] private Animator guideAnimator;
    private static readonly int DialogueOpen = Animator.StringToHash("DialogueOpen");

    private void OnEnable()
    {
        guideAnimator.SetBool(DialogueOpen, true);
    }

    private void OnDisable()
    {
        if (guideAnimator != null && guideAnimator.isActiveAndEnabled)
            guideAnimator.SetBool(DialogueOpen, false);
    }
}
