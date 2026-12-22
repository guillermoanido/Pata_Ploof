using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace FallingWizard.Player
{
    [RequireComponent(typeof(LineRenderer))]
    public class BookString : MonoBehaviour
    {
        const float FullCircle = Mathf.PI * 2f;

        const float SwayLagPerBook = 0.15f;

        const float StringDepthBehindBooks = 0.01f;

        const int BeatsAfterTheLastPop = 1;

        [Header("Spacing")]
        [Tooltip("Boxes from this object to the first book, and between books.")]
        [SerializeField, Min(0f)] private float spacing = 0.75f;

        [Tooltip("How many books hang at full Spacing; the rest bunch up at Bunched Spacing.")]
        [SerializeField, Min(0)] private int looseBooks = 3;

        [Tooltip("Boxes between the bunched books, after the Loose Books.")]
        [SerializeField, Min(0f)] private float bunchedSpacing = 0.2f;

        [Header("Following")]
        [Tooltip("How quickly each book catches up with the one before it; lower lags and floats more.")]
        [SerializeField, Min(0f)] private float followSpeed = 10f;

        [Tooltip("How far a book may lag, in times its spacing, before it is dragged along.")]
        [SerializeField, Min(1f)] private float mostStretch = 1.5f;

        [Header("Sway")]
        [Tooltip("Height of each book's bob, in boxes; 0 holds them still.")]
        [SerializeField, Min(0f)] private float swayHeight = 0.08f;

        [Tooltip("Bobs per second.")]
        [SerializeField, Min(0f)] private float swaySpeed = 1f;

        [Header("Delivering")]
        [Tooltip("Seconds between books popping off the string at the Level Exit or a Checkpoint.")]
        [SerializeField, Min(0f)] private float secondsBetweenPops = 0.2f;

        [Tooltip("Spawned where each book pops, such as the Book Pop prefab; empty for none.")]
        [SerializeField] private GameObject popEffect;

        [Tooltip("Seconds before each spawned effect is cleared away; keep it longer than the effect lasts.")]
        [SerializeField, Min(0f)] private float secondsToKeepEachPop = 2f;

        readonly List<Book> books = new List<Book>();

        LineRenderer line;

        void Awake()
        {
            line = GetComponent<LineRenderer>();
            ShowTheString();
        }

        void LateUpdate()
        {
            if (books.Count == 0)
                return;

            FollowTheWizard(Time.deltaTime);
            DrawTheString();
        }

        public void Hang(Transform art)
        {
            art.SetParent(null, true);
            books.Add(new Book(art));
            ShowTheString();
        }

        public float Deliver()
        {
            StopAllCoroutines();
            StartCoroutine(PopOneByOne(books.Count));

            return SecondsToPop(books.Count);
        }

        void ShowTheString() => line.enabled = books.Count > 0;

        void FollowTheWizard(float deltaTime)
        {
            Vector2 leader = transform.position;
            float catchUp = Mathf.Clamp01(followSpeed * deltaTime);

            for (int i = 0; i < books.Count; i++)
            {
                float gap = SpacingBefore(i);

                books[i].Follow(leader, gap, gap * mostStretch, catchUp);
                books[i].ShowAt(SwayOf(i));
                leader = books[i].Spot;
            }
        }

        float SpacingBefore(int index) => index < looseBooks ? spacing : bunchedSpacing;

        float SwayOf(int index) =>
            Mathf.Sin((Time.time * swaySpeed - index * SwayLagPerBook) * FullCircle) * swayHeight;

        void DrawTheString()
        {
            line.positionCount = books.Count + 1;
            line.SetPosition(0, BehindTheBooks(transform.position));

            for (int i = 0; i < books.Count; i++)
                line.SetPosition(i + 1, BehindTheBooks(books[i].Art.position));
        }

        static Vector3 BehindTheBooks(Vector3 point) => point + Vector3.forward * StringDepthBehindBooks;

        IEnumerator PopOneByOne(int count)
        {
            var pause = new WaitForSeconds(secondsBetweenPops);

            for (int i = 0; i < count && books.Count > 0; i++)
            {
                yield return pause;
                PopTheFirst();
            }
        }

        void PopTheFirst()
        {
            Transform art = books[0].Art;

            books.RemoveAt(0);
            ShowTheString();

            if (popEffect != null)
                Destroy(Instantiate(popEffect, art.position, Quaternion.identity), secondsToKeepEachPop);

            Destroy(art.gameObject);
        }

        float SecondsToPop(int count) =>
            count > 0 ? (count + BeatsAfterTheLastPop) * secondsBetweenPops : 0f;

        class Book
        {
            public Transform Art { get; }

            public Vector2 Spot { get; private set; }

            public Book(Transform art)
            {
                Art = art;
                Spot = art.position;
            }

            public void Follow(Vector2 leader, float gap, float longest, float catchUp)
            {
                Vector2 caughtUp = Vector2.Lerp(Spot, RestingSpot(leader, gap), catchUp);
                Spot = leader + Vector2.ClampMagnitude(caughtUp - leader, longest);
            }

            public void ShowAt(float rise) =>
                Art.position = new Vector3(Spot.x, Spot.y + rise, Art.position.z);

            Vector2 RestingSpot(Vector2 leader, float gap)
            {
                Vector2 away = Spot - leader;
                return away.magnitude <= gap ? Spot : leader + away.normalized * gap;
            }
        }
    }
}
