using System.Collections;
using UnityEngine.UI;
using UnityEngine;

namespace Menus
{
    /// <summary>
    /// The menu shown at the very beginning of the app. Contains the background pictures, play, tutorial, exit, etc.
    /// </summary>
    public class MainMenu : MonoBehaviour
    {
        private static readonly int swapSlide = Animator.StringToHash("swapSlide");

        [Header("Slide Show")]
        [SerializeField] private Animator slideShowAnimator;
        [SerializeField] private Image slide1;
        [SerializeField] private Image slide2;
        [SerializeField] private float timeBetweenSlides;
        [SerializeField] private Sprite[] slideShowSprites;

        [Header("Attributes")]
        [SerializeField] private Settings settings;

        private int slideShowIndex;
        

        private void Awake()
        {
            settings.Initialize();
        }


        void Start()
        {
            settings.Apply();

            slideShowIndex = 1;
            slide1.sprite = slideShowSprites[0];
            slide2.sprite = slideShowSprites[1];
            StartCoroutine(SlideShowCoroutine());
        }

        //--------------------| SLIDESHOW |--------------------//

        private IEnumerator SlideShowCoroutine()
        {
            while(true)
            {
                yield return new WaitForSeconds(timeBetweenSlides);

                slideShowAnimator.SetTrigger(swapSlide);
            }
            // ReSharper disable once IteratorNeverReturns
        }

        public void SwapSlideImage(int slide)
        {
            // ladies and gentlemen, le modulus de C# (oui parce que en C#, un modulus négatif ça chie donc on doit fair ça)
            slideShowIndex = ((slideShowIndex + 1) % slideShowSprites.Length + slideShowSprites.Length) % slideShowSprites.Length;

            switch (slide)
            {
                case 1:
                    slide1.sprite = slideShowSprites[slideShowIndex];
                    break;
                case 2:
                    slide2.sprite = slideShowSprites[slideShowIndex];
                    break;
            } 
        }
    }
}