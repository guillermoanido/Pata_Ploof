using FallingWizard.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FallingWizard.World
{
    public class WorldStart : MonoBehaviour
    {
        const int FirstWorld = 1;

        [Header("World")]
        [Tooltip("The world this level begins, saved on first arrival so a death can carry on " +
                 "from here (World 1 saves nothing).")]
        [Min(FirstWorld)] [SerializeField] int world = FirstWorld;

        [Header("Look")]
        [Tooltip("Child shown until this world's start is saved.")]
        [SerializeField] GameObject unlitLook;

        [Tooltip("Child shown once this world's start is saved.")]
        [SerializeField] GameObject litLook;

        bool IsSaving => world > FirstWorld && !Cheats.IsActive;

        void Start()
        {
            if (IsSaving)
                Checkpoints.SaveFirstArrival(world, SceneManager.GetActiveScene().name);

            ShowTheRightLook(Checkpoints.HasWorldStart(world));
        }

        void ShowTheRightLook(bool isLit)
        {
            Looks.Show(unlitLook, !isLit);
            Looks.Show(litLook, isLit);
        }
    }
}
