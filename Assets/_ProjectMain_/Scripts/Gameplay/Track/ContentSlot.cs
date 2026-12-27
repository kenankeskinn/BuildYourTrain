using System;
using System.Collections;
using BuildYourTrain.Core;
using UnityEngine;

namespace BuildYourTrain.Gameplay
{
    public class ContentSlot : MonoBehaviour
    {
        [Serializable]
        private struct ContentView
        {
            public BranchContent content;
            public GameObject view;
        }

        [Header("References")]
        [SerializeField] private ContentView[] views;

        [Header("Settings")]
        [SerializeField] private float pullDuration = 0.35f;

        private Coroutine pull;

        public BranchContent Content { get; private set; }

        public void Show(BranchContent content)
        {
            if (pull != null)
            {
                StopCoroutine(pull);
                pull = null;
            }

            Content = content;

            foreach (ContentView contentView in views)
            {
                contentView.view.transform.localPosition = Vector3.zero;
                contentView.view.SetActive(contentView.content == content);
            }
        }

        public BranchContent Take()
        {
            BranchContent taken = Content;
            Show(BranchContent.None);
            return taken;
        }

        public BranchContent PullTo(Transform target)
        {
            BranchContent taken = Content;
            Content = BranchContent.None;

            foreach (ContentView contentView in views)
            {
                if (contentView.content == taken) pull = StartCoroutine(Pull(contentView.view.transform, target));
            }

            return taken;
        }

        private IEnumerator Pull(Transform view, Transform target)
        {
            Vector3 start = view.position;

            for (float time = 0f; time < pullDuration; time += Time.deltaTime)
            {
                view.position = Vector3.Lerp(start, target.position, time / pullDuration);
                yield return null;
            }

            pull = null;
            Show(BranchContent.None);
        }
    }
}
