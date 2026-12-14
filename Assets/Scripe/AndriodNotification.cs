using System.Collections;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_ANDROID
using Unity.Notifications.Android;
#endif
using System;

public class AndriodNotification : MonoBehaviour
{
    [SerializeField] private int notificationId;
    [SerializeField] private string channelIdExample;
    // Start is called before the first frame update
    void Start()
    {
        
    }
#if UNITY_ANDROID
    public void NotificationExample(DateTime timeToFire)
    {
        AndroidNotificationChannel notificationChannel = new AndroidNotificationChannel()
        {
            Id = channelIdExample,
            Name = "Example Name",
            Description = "This is just an Example",
            Importance = Importance.Default
        };

       AndroidNotificationCenter.RegisterNotificationChannel(notificationChannel);
        AndroidNotification notification = new AndroidNotification()
        {
            Title = "你去哪里了宝宝",
            Text = "点击继续游戏",
            SmallIcon = "default",
            LargeIcon = "default",
            FireTime= timeToFire,
        };
        //AndroidNotificationCenter.SendNotification(notification, channelIdExample);
        AndroidNotificationCenter.SendNotificationWithExplicitID(notification, channelIdExample, notificationId);
    }
    private void OnApplicationFocus(bool focus)
    {
        if(focus==false)
        {
            DateTime whenToFire = DateTime.Now.AddSeconds(10);
            NotificationExample(whenToFire);
        }
        else
        {
            AndroidNotificationCenter.CancelScheduledNotification(notificationId);
        }
    }
#endif
}
