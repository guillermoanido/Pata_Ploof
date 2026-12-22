using FallingWizard.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FallingWizard.World
{
    public class WorldStart : MonoBehaviour
    {
        const int FirstWorld = 1;

        [Header("World")]
        [Tooltip("The world this level begins. The run is saved on first arrival so a death can " +
                 "carry on from here. World 1 saves nothing.")]
        [Min(FirstWorld)] public int world = FirstWorld;

        [Header("Look")]
        [Tooltip("A child shown until this world's start is saved.")]
        public GameObject unlitLook;

        [Tooltip("A child shown once this world's start is saved.")]
        public GameObject litLook;

        bool IsSaving => world > FirstWorld && !Cheats.IsActive;

        void Start()
        {
            if (IsSaving)
                Checkpoints.SaveFirstArrival(world, SceneManager.GetActiveScene().name);

            ShowTheRightLook(Checkpoints.HasWorldStart(world));
        }

        void ShowTheRightLook(bool isLit)
        {
            ShowLook(unlitLook, !isLit);
            ShowLook(litLook, isLit);
        }

        static void ShowLook(GameObject look, bool isShown)
        {
            if (look != null)
                look.SetActive(isShown);
        }
    }
}
