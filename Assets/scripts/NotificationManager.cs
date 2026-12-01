using UnityEngine;
using System.Collections.Generic;

public class NotificationManager : MonoBehaviour
{
    public static NotificationManager Instance { get; private set; }

    [SerializeField] private GameObject _notificationPrefab;

    private List<NotificationController> _activeNotifications = new();
    private float _notificationGap = 0.5f;


    void Awake()
    {
        Instance = this;
    }

    public void CreateNotification(string message)
    {
        GameObject notificationObject = Instantiate(_notificationPrefab, transform);
        NotificationController notificationController = notificationObject.GetComponent<NotificationController>();
        notificationController.ShowNotification(message);

        _activeNotifications.Add(notificationController);
        notificationController.NotificationClosed += () =>
        {
            _activeNotifications.Remove(notificationController);
        };
        
        UpdateNotificationPositions();
    }

    private void UpdateNotificationPositions()
    {
        float totalHeight = 0f;

        for (int i = _activeNotifications.Count - 1; i >= 0; i--) {
            var notification = _activeNotifications[i];

            RectTransform rectTransform = notification.GetComponent<RectTransform>();
            rectTransform.anchoredPosition = new Vector2(0, totalHeight);
            totalHeight += rectTransform.rect.height + _notificationGap;
        }
    }

}
