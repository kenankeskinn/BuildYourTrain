using System;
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

        public BranchContent Content { get; private set; }

        public void Show(BranchContent content)
        {
            Content = content;

            foreach (ContentView contentView in views)
            {
                contentView.view.SetActive(contentView.content == content);
            }
        }

        public BranchContent Take()
        {
            BranchContent taken = Content;
            Show(BranchContent.None);
            return taken;
        }
    }
}
