using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CarouselSwipe : MonoBehaviour
{
    public GameObject scrollbar;
    private float scroll_pos = 0f;
    private float[] pos;
    private int itemCount;

    // Swipe
    private Vector2 touchStartPos;
    private bool isSwiping = false;
    public float swipeThreshold = 50f;

    private int currentIndex = 0;
    private float smoothSpeed = 10f;

    void Start()
    {
        itemCount = transform.childCount;
        pos = new float[itemCount];
        float distance = 1f / (itemCount - 1f);
        for (int i = 0; i < itemCount; i++)
            pos[i] = distance * i;

        scroll_pos = scrollbar.GetComponent<Scrollbar>().value;
    }

    void Update()
    {
#if UNITY_EDITOR || UNITY_STANDALONE
        if (Input.GetMouseButtonDown(0))
        {
            isSwiping = true;
            touchStartPos = Input.mousePosition;
        }
        else if (Input.GetMouseButtonUp(0) && isSwiping)
        {
            float deltaX = Input.mousePosition.x - touchStartPos.x;
            HandleSwipe(deltaX);
            isSwiping = false;
        }
#else
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Began)
            {
                isSwiping = true;
                touchStartPos = touch.position;
            }
            else if (touch.phase == TouchPhase.Ended && isSwiping)
            {
                float deltaX = touch.position.x - touchStartPos.x;
                HandleSwipe(deltaX);
                isSwiping = false;
            }
        }
#endif

        // Smooth scroll
        float target = pos[currentIndex];
        scroll_pos = Mathf.Lerp(scrollbar.GetComponent<Scrollbar>().value, target, Time.deltaTime * smoothSpeed);
        scrollbar.GetComponent<Scrollbar>().value = scroll_pos;

        // Optional: Scale selected item
        for (int i = 0; i < itemCount; i++)
        {
            Transform child = transform.GetChild(i);
            float scale = (i == currentIndex) ? 1f : 0.8f;
            child.localScale = Vector2.Lerp(child.localScale, new Vector2(scale, scale), 0.2f);
        }
    }

    void HandleSwipe(float deltaX)
    {
        if (Mathf.Abs(deltaX) > swipeThreshold)
        {
            if (deltaX < 0 && currentIndex < pos.Length - 1)
                currentIndex++;
            else if (deltaX > 0 && currentIndex > 0)
                currentIndex--;
        }
        else
        {
            // Short swipe: go to closest
            float minDist = Mathf.Abs(scroll_pos - pos[0]);
            currentIndex = 0;
            for (int i = 1; i < pos.Length; i++)
            {
                float dist = Mathf.Abs(scroll_pos - pos[i]);
                if (dist < minDist)
                {
                    minDist = dist;
                    currentIndex = i;
                }
            }
        }
    }
}


// using System.Collections;
// using System.Collections.Generic;
// using UnityEngine;
// using UnityEngine.UI;

// public class CarouselSwipe : MonoBehaviour
// {
//      public Color[] colors;
//     public GameObject scrollbar, imageContent;
//     private float scroll_pos = 0;
//     float[] pos;
//     private bool runIt = false;
//     private float time;
//     private Button takeTheBtn;
//     int btnNumber;
//     // Start is called before the first frame update
//     void Start()
//     {

//     }

//     // Update is called once per frame
//     void Update()
//     {
//         pos = new float[transform.childCount];
//         float distance = 1f / (pos.Length - 1f);

//         if (runIt)
//         {
//             GecisiDuzenle(distance, pos, takeTheBtn);
//             time += Time.deltaTime;

//             if (time > 1f)
//             {
//                 time = 0;
//                 runIt = false;
//             }
//         }

//         for (int i = 0; i < pos.Length; i++)
//         {
//             pos[i] = distance * i;
//         }

//         if (Input.GetMouseButton(0))
//         {
//             scroll_pos = scrollbar.GetComponent<Scrollbar>().value;
//         }
//         else
//         {
//             for (int i = 0; i < pos.Length; i++)
//             {
//                 if (scroll_pos < pos[i] + (distance / 2) && scroll_pos > pos[i] - (distance / 2))
//                 {
//                     scrollbar.GetComponent<Scrollbar>().value = Mathf.Lerp(scrollbar.GetComponent<Scrollbar>().value, pos[i], 0.1f);
//                 }
//             }
//         }


//         for (int i = 0; i < pos.Length; i++)
//         {
//             if (scroll_pos < pos[i] + (distance / 2) && scroll_pos > pos[i] - (distance / 2))
//             {
//                 //Debug.LogWarning("Current Selected Level" + i);
//                 transform.GetChild(i).localScale = Vector2.Lerp(transform.GetChild(i).localScale, new Vector2(1f, 1f), 0.1f);
//                 // imageContent.transform.GetChild(i).localScale = Vector2.Lerp(imageContent.transform.GetChild(i).localScale, new Vector2(1.2f, 1.2f), 0.1f);
//                 // imageContent.transform.GetChild(i).GetComponent<Image>().color = colors[1];
//                 // for (int j = 0; j < pos.Length; j++)
//                 // {
//                 //     if (j != i)
//                 //     {
//                 //         imageContent.transform.GetChild(j).GetComponent<Image>().color = colors[0];
//                 //         imageContent.transform.GetChild(j).localScale = Vector2.Lerp(imageContent.transform.GetChild(j).localScale, new Vector2(0.8f, 0.8f), 0.1f);
//                 //         transform.GetChild(j).localScale = Vector2.Lerp(transform.GetChild(j).localScale, new Vector2(0.8f, 0.8f), 0.1f);
//                 //     }
//                 // }
//             }
//         }


//     }

//     private void GecisiDuzenle(float distance, float[] pos, Button btn)
//     {
//         // btnSayi = System.Int32.Parse(btn.transform.name);

//         for (int i = 0; i < pos.Length; i++)
//         {
//             if (scroll_pos < pos[i] + (distance / 2) && scroll_pos > pos[i] - (distance / 2))
//             {
//                 scrollbar.GetComponent<Scrollbar>().value = Mathf.Lerp(scrollbar.GetComponent<Scrollbar>().value, pos[btnNumber], 1f * Time.deltaTime);

//             }
//         }

//         for (int i = 0; i < btn.transform.parent.transform.childCount; i++)
//         {
//             btn.transform.name = ".";
//         }

//     }
//     public void WhichBtnClicked(Button btn)
//     {
//         btn.transform.name = "clicked";
//         for (int i = 0; i < btn.transform.parent.transform.childCount; i++)
//         {
//             if (btn.transform.parent.transform.GetChild(i).transform.name == "clicked")
//             {
//                 btnNumber = i;
//                 takeTheBtn = btn;
//                 time = 0;
//                 scroll_pos = (pos[btnNumber]);
//                 runIt = true;
//             }
//         }

       
//     }
    
// }
