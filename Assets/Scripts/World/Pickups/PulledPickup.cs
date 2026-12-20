using System.Collections.Generic;
using FallingWizard.Core;
using FallingWizard.Player;
using UnityEngine;

namespace FallingWizard.World
{
    [RequireComponent(typeof(Pickup))]
    public class PulledPickup : MonoBehaviour
    {
        const float SecondsToArrive = 0.35f;

        static readonly List<RaycastHit2D> Walls = new List<RaycastHit2D>();

        Pickup pickup;
        PlayerCharacter wizard;
        Vector3 restingPlace;
        float startedAt;

        void Update()
        {
            if (wizard == null || !wizard.Logic.health.IsAlive)
            {
                PutBack();
                return;
            }

            float progress = Mathf.Clamp01((Time.time - startedAt) / SecondsToArrive);

            Vector3 arrival = wizard.transform.position;
            arrival.z = restingPlace.z;
            transform.position = Vector3.Lerp(restingPlace, arrival, progress * progress);

            if (progress >= 1f)
                pickup.TryCollect(wizard);
        }

        public static bool CanPull(Collider2D thing, Vector2 from)
        {
            var book = thing.GetComponent<Pickup>();

            if (book == null || book.gives != Pickup.Gift.Knowledge ||
                book.GetComponent<PulledPickup>() != null)
                return false;

            return Physics2D.Linecast(from, book.transform.position,
                Layers.MakeSolidOnlyFilter(Layers.GroundMask), Walls) == 0;
        }

        public static bool TryPull(Collider2D thing, Vector2 from, PlayerCharacter puller)
        {
            if (puller == null || !CanPull(thing, from))
                return false;

            thing.gameObject.AddComponent<PulledPickup>().StartPull(puller);
            return true;
        }

        void StartPull(PlayerCharacter puller)
        {
            pickup = GetComponent<Pickup>();
            wizard = puller;
            restingPlace = transform.position;
            startedAt = Time.time;
        }

        void PutBack()
        {
            transform.position = restingPlace;
            Destroy(this);
        }
    }
}
