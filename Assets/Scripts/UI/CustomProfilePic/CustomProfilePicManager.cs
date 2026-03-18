using AssemblyCSharp;
using UnityEngine;

namespace UI.CustomProfilePic
{
    public class CustomProfilePicManager : MonoBehaviour
    {
        public static CustomProfilePicManager Instance;
   
        public delegate void UpdateAllImages();

        public UpdateAllImages UpdateAllImage;

        [SerializeField] private Sprite[] customSprites;
        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        public Texture GetCurrentCustomImage()
        {
            var currentCustomImage = PlayerPrefs.GetInt(StaticStrings.CustomProfilePic);
            var currentCustomSprite = customSprites[currentCustomImage];

            return currentCustomSprite.texture;
        }
    }
}

