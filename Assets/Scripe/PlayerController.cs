using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;



//玩家控制包括移动手指触摸等等
public class PlayerController : MonoBehaviour
{
    public static PlayerController Instance { get; private set; }
    
    private Camera mainCam;
    private Vector3 offset;

    private float maxLeft;
    private float maxRight;
    private float maxDown;
    private float maxUp;

    private void Awake()
    {
        OnEnable();
        Instance = this;
    }
    // Start is called before the first frame update
    void Start()
    {
        mainCam=Camera.main;
        StartCoroutine(SetBoundaries());
    }
    bool IsTouchInCameraView(Vector3 touchPos)
    {
        Vector3 viewportPos = Camera.main.ScreenToViewportPoint(touchPos);
        return viewportPos.x >= 0 && viewportPos.x <= 1 && viewportPos.y >= 0 && viewportPos.y <= 1;
    }
    // Update is called once per frame
    void Update()
    {

        
        if (Touch.activeTouches.Count>0)
        {
            
            Touch myTouch = Touch.activeTouches[0];
            Vector3 touchPos = myTouch.screenPosition;
            // 检查触摸点是否在相机视图范围内
            if (!IsTouchInCameraView(touchPos))
            {
                return;
            }




            touchPos =Camera.main.ScreenToWorldPoint(touchPos);
            if (Touch.activeTouches[0].phase== TouchPhase.Began)
            {
                
                offset =touchPos-transform.position;
            }
            if (Touch.activeTouches[0].phase == TouchPhase.Moved)
            {
                transform.position = new Vector3(touchPos.x-offset.x, touchPos.y-offset.y, 0);
                
            }
            if(Touch.activeTouches[0].phase == TouchPhase.Stationary)
            {
                transform.position = new Vector3(touchPos.x - offset.x, touchPos.y - offset.y, 0);
            }

                    
        }
        transform.position = new Vector3(Mathf.Clamp(transform.position.x, maxLeft, maxRight), Mathf.Clamp(transform.position.y, maxDown, maxUp), 0);
    }
    private void OnEnable()
    {
        EnhancedTouchSupport.Enable();

    }
    private void OnDisable()
    {
        EnhancedTouchSupport.Disable();
    }
    private IEnumerator SetBoundaries()
    {
        yield return new WaitForSeconds(0.4f);
        maxLeft = mainCam.ViewportToWorldPoint(new Vector2(0.15f, 0)).x;
        maxRight = mainCam.ViewportToWorldPoint(new Vector2(0.85f, 0)).x;
        maxDown = mainCam.ViewportToWorldPoint(new Vector2(0, 0.05f)).y;
        maxUp = mainCam.ViewportToWorldPoint(new Vector2(0, 0.9f)).y;

    }
    public float GetMaxDown()
    { return maxDown; }
}
