using UnityEngine;
using System.Collections;

public class DeviceManager : Singleton<DeviceManager>
{

    private MonoBehaviour main;
    private bool tokenSent = false;
    private bool isInit = false;
    private bool isPause;

    public bool IsPause
    {
        get { return isPause; }
    }
    // Use this for initialization
    public void Init(MonoBehaviour main)
    {
        this.main = main;
        this.isInit = true;
        RegisterForRemoteNotification();
        ClearNotifications();
    }

    public void OnApplicationPause(bool isPause)
    {
        this.isPause = isPause;
        if (isPause) //休眠
        {
            EventManager.PostEvent(ObjectEvent.GAME_DID_ENTER_BACKGROUND, null);
        }
        else //激活
        {
            ClearNotifications();
            EventManager.PostEvent(ObjectEvent.GAME_DID_BECOME_ACTIVE, null);
            //加判断避免异常
            if (Client.network != null)
                Client.network.AwakeFrame = true;
        }
    }

    private void RegisterForRemoteNotification()
    {
#if UNITY_IPHONE
            NotificationServices.RegisterForRemoteNotificationTypes(
                    RemoteNotificationType.Alert | 
                    RemoteNotificationType.Badge | 
                    RemoteNotificationType.Sound
                    );

            this.main.StartCoroutine(WaitNotification());
#endif
    }

    private IEnumerator WaitNotification()
    {
#if UNITY_IPHONE
        while (true)
        {
            byte[] token = NotificationServices.deviceToken;
            if (null != token)
            {
                ServiceInfo.deviceToken = System.BitConverter.ToString(token).Replace("-","");
                break;
            }
            yield return Utility.timeWaitForDownload;
        }
#endif
        yield return true;

    }

    private void ClearNotifications()
    {
#if UNITY_IPHONE
            if (!this.isInit)
                return;

            LocalNotification noti = new LocalNotification();
            noti.applicationIconBadgeNumber = -1;

            NotificationServices.PresentLocalNotificationNow(noti);
            NotificationServices.CancelAllLocalNotifications();
#endif
    }
}
